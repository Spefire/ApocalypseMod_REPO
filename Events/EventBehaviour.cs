using HarmonyLib;
using System.Reflection;
using UnityEngine;

internal enum EventPhase
{
    Calm,
    Warning,
    Active
}

internal abstract class EventBehaviour : MonoBehaviour
{
    private static readonly FieldInfo ExtractionDone = AccessTools.Field(typeof(RoundDirector), "allExtractionPointsCompleted");

    protected System.Random Rng;
    protected EventPhase Phase;

    private float timer;
    private bool announced;

    protected abstract EventType Type { get; }

    protected virtual bool Phased { get { return true; } }

    protected bool IsHost { get { return SemiFunc.IsMasterClientOrSingleplayer(); } }

    public void Begin(int seed)
    {
        Rng = new System.Random(seed);
        Phase = Phased ? EventPhase.Calm : EventPhase.Active;
        timer = Plugin.DebugAllow ? EventInfo.DebugCalm : EventInfo.FirstCalm;
    }

    protected virtual void OnWarning() { }
    protected virtual void OnActiveStart() { }
    protected virtual void Restore() { }
    protected virtual void Tick(EventPhase phase) { }

    protected static void Tint(Color ambient, Color fog)
    {
        if (EnvironmentDirector.Instance == null)
            return;

        EnvironmentDirector.Instance.OverrideAmbientColor(ambient);
        EnvironmentDirector.Instance.OverrideFogColor(fog);
    }

    private static bool LevelRunning()
    {
        return GameDirector.instance != null && GameDirector.instance.currentState == GameDirector.gameState.Main;
    }

    private static bool LevelDone()
    {
        return RoundDirector.instance != null && ExtractionDone != null && (bool)ExtractionDone.GetValue(RoundDirector.instance);
    }

    private void Update()
    {
        if (!Plugin.EnableMod.Value || !LevelRunning())
            return;

        if (LevelDone())
        {
            Destroy(this);
            return;
        }

        if (!announced)
        {
            announced = true;
            SemiFunc.UIBigMessage(EventInfo.Name(Type), "{!}", 25f, EventInfo.Color(Type), EventInfo.Color(Type));

            if (!Phased)
                OnActiveStart();
        }

        if (!Phased)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
            Advance();
    }

    private void LateUpdate()
    {
        if (Phase != EventPhase.Calm && announced && Plugin.EnableMod.Value && LevelRunning())
            Tick(Phase);
    }

    private void Advance()
    {
        switch (Phase)
        {
            case EventPhase.Calm:
                Phase = EventPhase.Warning;
                timer = EventInfo.WarningTime;
                SemiFunc.UIFocusText(EventInfo.Warning(Type), EventInfo.Color(Type), EventInfo.Color(Type), EventInfo.WarningTime + 1f);
                OnWarning();
                break;

            case EventPhase.Warning:
                Phase = EventPhase.Active;
                timer = Plugin.DebugAllow ? EventInfo.DebugActive : EventInfo.ActiveTime;
                OnActiveStart();
                break;

            default:
                Phase = EventPhase.Calm;
                timer = Plugin.DebugAllow ? EventInfo.DebugCalm : EventInfo.NextCalm;
                Restore();
                break;
        }
    }

    private void OnDestroy()
    {
        if (Phase != EventPhase.Calm)
            Restore();
    }
}
