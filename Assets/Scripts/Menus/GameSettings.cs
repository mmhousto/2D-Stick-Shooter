using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Everything in the options, except for the controls (see Controls). Kept on this machine between games.
public static class GameSettings
{
    public class Setting
    {
        private readonly string key;
        private readonly int standard, max;
        private int value;

        public Setting(string key, int standard, int max)
        {
            this.key = key;
            this.standard = standard;
            this.max = max;
            value = standard;
        }

        public bool IsOn => value != 0;

        public int Value
        {
            get => value;
            set
            {
                int allowed = Mathf.Clamp(value, 0, max);
                if (allowed == this.value) return;
                this.value = allowed;
                PlayerPrefs.SetInt(key, allowed);
                Apply();
            }
        }

        // The file can hold anything, a wrong number must not break the game
        public void Load() => value = Mathf.Clamp(PlayerPrefs.GetInt(key, standard), 0, max);

        public void Reset()
        {
            PlayerPrefs.DeleteKey(key);
            value = standard;
        }
    }

    // Percent
    public static readonly Setting Master = new Setting("Volume.Master", 100, 100);
    public static readonly Setting Music = new Setting("Volume.Music", 100, 100);
    public static readonly Setting Sfx = new Setting("Volume.Sfx", 100, 100);
    // Parts of the sound effects, on top of how loud those are
    public static readonly Setting Weapons = new Setting("Volume.Weapons", 100, 100);
    public static readonly Setting Footsteps = new Setting("Volume.Footsteps", 100, 100);
    public static readonly Setting Zombies = new Setting("Volume.Zombies", 100, 100);
    public static readonly Setting Voice = new Setting("Volume.Voice", 100, 100);

    public static readonly Setting AutoJoinVoice = new Setting("Voice.AutoJoin", 1, 1);
    public static readonly Setting TalkByTapping = new Setting("Voice.TalkByTapping", 0, 1);

    // Places in the lists below
    public static readonly Setting Sharpness = new Setting("Quality.Sharpness", 2, 2);
    public static readonly Setting SmoothEdges = new Setting("Quality.SmoothEdges", 0, 2);
    public static readonly Setting VSync = new Setting("Quality.VSync", 1, 1);
    public static readonly Setting FrameLimit = new Setting("Quality.FrameLimit", 2, 4);

    // Places in the lists in StickRules. Only for controllers.
    public static readonly Setting AimAssist = new Setting("Stick.AimAssist", 2, 3);
    public static readonly Setting LeftDeadZone = new Setting("Stick.LeftDeadZone", 0, 3);
    public static readonly Setting RightDeadZone = new Setting("Stick.RightDeadZone", 0, 3);
    // What the controller shows, Xbox or PlayStation
    public static readonly Setting ButtonIcons = new Setting("Stick.ButtonIcons", 0, 2);

    public static readonly Setting TextSize = new Setting("Access.TextSize", 0, 2);
    public static readonly Setting MessageTime = new Setting("Access.MessageTime", 0, 2);
    public static readonly Setting EnemyMarkings = new Setting("Access.EnemyMarkings", 0, 1);
    public static readonly Setting ReduceFlashes = new Setting("Access.ReduceFlashes", 0, 1);
    // Off, half of it, all of it
    public static readonly Setting ScreenShake = new Setting("Access.ScreenShake", 2, 2);
    public static readonly Setting HitPauses = new Setting("Access.HitPauses", 1, 1);
    public static readonly Setting DamageNumbers = new Setting("Access.DamageNumbers", 1, 1);
    public static readonly Setting FireByTapping = new Setting("Access.FireByTapping", 0, 1);
    public static readonly Setting StopByTapping = new Setting("Access.StopByTapping", 0, 1);
    public static readonly Setting GameSpeed = new Setting("Access.GameSpeed", 0, 3);

    public static readonly Setting[] AudioPage = { Master, Music, Sfx, Weapons, Footsteps, Zombies, Voice, AutoJoinVoice, TalkByTapping };
    public static readonly Setting[] ControllerPage = { AimAssist, LeftDeadZone, RightDeadZone, ButtonIcons };
    public static readonly Setting[] QualityPage = { Sharpness, SmoothEdges, VSync, FrameLimit };
    public static readonly Setting[] AccessibilityPage = { TextSize, MessageTime, EnemyMarkings, ReduceFlashes, ScreenShake, HitPauses, DamageNumbers, FireByTapping, StopByTapping, GameSpeed };

    // -1 is no limit
    public static readonly int[] FRAME_LIMITS = { 30, 60, 120, 240, -1 };
    private static readonly float[] SHARPNESS = { 0.5f, 0.75f, 1f };
    private static readonly int[] EDGE_SAMPLES = { 1, 2, 4 };
    private static readonly float[] SCALES = { 1f, 1.25f, 1.5f };
    private static readonly float[] MESSAGE_TIMES = { 1f, 1.5f, 2f };
    private static readonly float[] SPEEDS = { 1f, 0.9f, 0.8f, 0.7f };

    public static float TextScale => SCALES[TextSize.Value];
    public static float MessageTimeScale => MESSAGE_TIMES[MessageTime.Value];
    public static float GameSpeedScale => SPEEDS[GameSpeed.Value];

    public static event Action Changed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Load()
    {
        foreach (Setting[] page in new[] { ControllerPage, AudioPage, QualityPage, AccessibilityPage })
            foreach (Setting setting in page) setting.Load();
        KeepProjectSettings();
        Apply();
    }

    public static void Reset(Setting[] page)
    {
        foreach (Setting setting in page) setting.Reset();
        Apply();
    }

    private static void Apply()
    {
        AudioListener.volume = Loudness(Master);

        QualitySettings.vSyncCount = VSync.Value;
        // Only counts without V-Sync
        Application.targetFrameRate = FRAME_LIMITS[FrameLimit.Value];
        if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline)
        {
            pipeline.renderScale = SHARPNESS[Sharpness.Value];
            pipeline.msaaSampleCount = EDGE_SAMPLES[SmoothEdges.Value];
        }

        GameTime.Refresh();
        Changed?.Invoke();
    }

    // Ears do not hear in percent: this way half on the slider also sounds like half
    public static float Loudness(Setting volume) => volume.Value * volume.Value / 10000f;

    // Of an effect. Part is one of the three above, or null for all others.
    public static float EffectLoudness(Setting part) => Loudness(Sfx) * (part != null ? Loudness(part) : 1f);

    // In the editor these would stay in the project after playing, and end up in a commit
    private static void KeepProjectSettings()
    {
#if UNITY_EDITOR
        int vSync = QualitySettings.vSyncCount;
        UniversalRenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        float scale = pipeline != null ? pipeline.renderScale : 1f;
        int samples = pipeline != null ? pipeline.msaaSampleCount : 1;

        void PutBack()
        {
            Application.quitting -= PutBack;
            QualitySettings.vSyncCount = vSync;
            if (pipeline == null) return;
            pipeline.renderScale = scale;
            pipeline.msaaSampleCount = samples;
        }
        Application.quitting += PutBack;
#endif
    }
}
