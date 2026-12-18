using AdvancedNoHUD.Configuration;
using System;
using System.Collections;
using UnityEngine;
using Zenject;

namespace AdvancedNoHUD
{
    /// <summary>
    /// Monobehaviours (scripts) are added to GameObjects.
    /// For a full list of Messages a Monobehaviour can receive from the game, see https://docs.unity3d.com/ScriptReference/MonoBehaviour.html.
    /// </summary>
    public class AdvancedNoHUDController : MonoBehaviour
    {
        private GameObject _combo;
        private GameObject _score;
        private GameObject _rank;
        private GameObject _multiplier;
        private GameObject _progress;
        private GameObject _health;
        private IGamePause _gamePause;
        private IAudioTimeSource _audioTimeSource;
        private float _startTime = 0f;
        private WaitWhile _waitWhile;
        private static readonly int s_hiddenHudLayer = 23;
        private static readonly int s_normalHudLayer = 5;
        private bool _found = false;

        //private readonly Camera LIVCam;
        private GameObject _hud;

        [Inject]
        public void Constractor(IGamePause gamePause, IAudioTimeSource audio)
        {
            this._gamePause = gamePause;
            this._audioTimeSource = audio;
            this._startTime = audio.songTime;
        }

        public void Awake()
        {
            this._waitWhile = new WaitWhile(() => this._audioTimeSource.songTime <= this._startTime);
            this._gamePause.didPauseEvent += this.GamePause_didPauseEvent;
            this._gamePause.didResumeEvent += this.GamePause_didResumeEvent;
        }

        public IEnumerator Start()
        {
            yield return this._waitWhile;
#if DEBUG
            Plugin.Log.Info("AudioTimeSyncController.StartSong()");
#endif
            do {
                if (this.FindHUD()) {
                    this._found = true;
                    this.FindHUDElements();
                }
            } while (!this.PutThings(WhereHUD.HMD));
#if DEBUG
            Plugin.Log.Info("Finished Setup");
#endif
        }

        public void OnDestroy()
        {
            this._gamePause.didPauseEvent -= this.GamePause_didPauseEvent;
            this._gamePause.didResumeEvent -= this.GamePause_didResumeEvent;
        }

        private void GamePause_didPauseEvent()
        {
#if DEBUG
            Plugin.Log.Info("AudioTimeSyncController.Pause()");
#endif
            if (this._found) {
                this.PutThings(WhereHUD.Pause);
            }
        }
        private void GamePause_didResumeEvent()
        {
#if DEBUG
            Plugin.Log.Info("AudioTimeSyncController.Resume()");
#endif
            if (this._found) {
                this.PutThings(WhereHUD.HMD);
            }
        }

        public bool AssignObject(ref GameObject assign, string name)
        {
            try {
                assign = GameObject.Find(name);
                if (assign) {
                    Plugin.Log.Info($"Found {name}");
                }
                else {
                    Plugin.Log.Warn($"{name} could not be found!)");
                }
                return assign;
            }
            catch (Exception e) {
                Plugin.Log.Error(e);
                return false;
            }
        }

        public void VerboseActive(ref GameObject objec, bool status, string name = "")
        {
            try {
                if (objec) {
                    objec.SetActive(status);
                }
            }
            catch (NullReferenceException) {
                Plugin.Log.Error($"NullReferenceException when setting status of {name}");
            }
            catch (Exception e) {
                Plugin.Log.Error(e);
            }
        }

        public void FindHUDElements()
        {
            if (this._hud == null) {
                _ = this.FindHUD();
            }
            //i know this is jank but in case some idiot has counters+ installs and breaks shit
            _ = this.AssignObject(ref this._combo, "ComboPanel");
            _ = this.AssignObject(ref this._score, "ScoreText");
            if (this.AssignObject(ref this._rank, "ImmediateRankText")) {
                GameObject.Find("RelativeScoreText").gameObject.transform.SetParent(this._rank.transform);
            }

            _ = this.AssignObject(ref this._multiplier, "MultiplierCanvas");
            _ = this.AssignObject(ref this._progress, "SongProgressCanvas");
            _ = this.AssignObject(ref this._health, "EnergyPanel");
        }

        public bool PutThings(WhereHUD wh)
        {
            LocationPreset tempPreset;
            switch (wh) {
                case WhereHUD.HMD:
                    tempPreset = PluginConfig.Instance.HMD;
                    break;
                case WhereHUD.Pause:
                    tempPreset = PluginConfig.Instance.Pause;
                    break;
                default:
                    return false;
            }
            try {
                this.VerboseActive(ref this._combo, tempPreset.Elements.Combo, "Combo");
                this.VerboseActive(ref this._score, tempPreset.Elements.Score, "Score");
                this.VerboseActive(ref this._rank, tempPreset.Elements.Rank, "Rank");
                this.VerboseActive(ref this._multiplier, tempPreset.Elements.Multiplier, "Multiplier");
                this.VerboseActive(ref this._progress, tempPreset.Elements.Progress, "Progress");
                this.VerboseActive(ref this._health, tempPreset.Elements.EnargyBar, "Health");
            }
            catch (Exception e) {
                Plugin.Log.Error(e);
                return false;
            }
            return true;
        }
        public void HideInLiv()
        {
            var elements = PluginConfig.Instance.LIV.Elements;

            this._combo.layer = !elements.Combo ? 23 : 5;

            this._score.layer = !elements.Score ? 23 : 5;

            this._rank.layer = !elements.Rank ? 23 : 5;

            this._multiplier.layer = !elements.Multiplier ? 23 : 5;

            this._progress.layer = !elements.Progress ? 23 : 5;

            this._health.layer = !elements.EnargyBar ? 23 : 5;

        }
        public void FindLivCamera()
        {
            int hudToggle(int flag, bool show = true)
            {
                return show ? flag | (1 << s_hiddenHudLayer) : flag & ~(1 << s_hiddenHudLayer);
            }

            foreach (var cam in Resources.FindObjectsOfTypeAll<Camera>()) {
                if (cam.name == "MainCamera") {
                    cam.cullingMask = hudToggle(cam.cullingMask, false);

                    if (cam.name != "MainCamera") {
                        continue;
                    }

                    var x = cam.GetComponent("LIV");

                    if (x != null) {
                        x.GetType().GetProperty("spectatorLayerMask")?.SetValue(x, s_hiddenHudLayer);
                    }
                }
                else {
                    cam.cullingMask = hudToggle(cam.cullingMask, (cam.cullingMask & (1 << s_normalHudLayer)) != 0);
                }
            }
        }

        /// <summary>
        /// Finds the HUD
        /// </summary>
        /// <returns>true if found, false if not</returns>
        public bool FindHUD()
        {
            this._hud = GameObject.Find("BasicGameHUD");
            if (this._hud == null) {
                this._hud = GameObject.Find("NarrowGameHUD");
            }

            if (this._hud == null) {
                this._hud = GameObject.Find("FlyingGameHUD");
            }
            if (this._hud == null) {
                // 末尾が "HUD" のGameObjectのみ取得
                var hudObjects = GameObject.FindObjectsOfType<GameObject>();
                var hudCandidates = Array.FindAll(hudObjects, go => go.name.EndsWith("HUD", StringComparison.Ordinal));
                Plugin.Log.Notice("HUD was not found!");
                if (hudCandidates.Length > 0) {
                    Plugin.Log.Notice($"Found {hudCandidates.Length} GameObjects ending with 'HUD':");
                    foreach (var go in hudCandidates) {
                        Plugin.Log.Notice($"- {go.name}");
                        // 子に "EnergyPanel" があるかチェック
                        var energyPanel = go.transform.Find("EnergyPanel");
                        if (energyPanel != null) {
                            this._hud = go;
                            Plugin.Log.Notice($"Assigned {go.name} to _hud because it contains EnergyPanel.");
                            break;
                        }
                    }
                }
            }
            if (this._hud == null) {
                Plugin.Log.Notice("HUD was not found!");
            }
            else {
                Plugin.Log.Info($"HUD name is: \"{this._hud.name}\"");
            }
            return this._hud != null;
        }
    }
}
