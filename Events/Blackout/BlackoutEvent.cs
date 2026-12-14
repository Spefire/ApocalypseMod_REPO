using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

internal class BlackoutEvent : EventBehaviour
{
    private const float WarningFlickerSpeed = 40f;
    private const float WarningDimmed = 0.15f;

    private static readonly Color Dark = new Color(0.01f, 0.01f, 0.015f);

    private class LightState
    {
        public Light Light;
        public Behaviour Halo;
        public float Original;
    }

    private class EmissionState
    {
        public PropLightEmission Emission;
        public Material Material;
    }

    private readonly List<LightState> lights = new List<LightState>();
    private readonly List<EmissionState> emissions = new List<EmissionState>();

    protected override EventType Type { get { return EventType.Blackout; } }

    protected override void OnWarning()
    {
        Snapshot();
    }

    protected override void Tick(EventPhase phase)
    {
        bool active = phase == EventPhase.Active;
        float factor = active ? 0f : (Mathf.Sin(Time.time * WarningFlickerSpeed) > 0.3f ? 1f : WarningDimmed);

        foreach (LightState state in lights)
        {
            if (state.Light == null)
                continue;

            state.Light.intensity = state.Original * factor;

            if (state.Halo != null)
                state.Halo.enabled = factor > 0.5f;
        }

        if (!active)
            return;

        foreach (EmissionState state in emissions)
        {
            if (state.Material != null)
                state.Material.SetColor("_EmissionColor", Color.black);
        }

        if (EnvironmentDirector.Instance != null)
        {
            EnvironmentDirector.Instance.OverrideAmbientColor(Dark);
            EnvironmentDirector.Instance.OverrideFogColor(Dark);
        }
    }

    protected override void Restore()
    {
        foreach (LightState state in lights)
        {
            if (state.Light == null)
                continue;

            if (state.Light.gameObject.activeInHierarchy)
                state.Light.intensity = state.Original;

            if (state.Halo != null)
                state.Halo.enabled = true;
        }

        foreach (EmissionState state in emissions)
        {
            if (state.Material == null || state.Emission == null)
                continue;

            if (!Traverse.Create(state.Emission).Field("turnedOff").GetValue<bool>())
                state.Material.SetColor("_EmissionColor", Traverse.Create(state.Emission).Field("originalEmission").GetValue<Color>());
        }

        lights.Clear();
        emissions.Clear();
    }

    private void Snapshot()
    {
        lights.Clear();
        emissions.Clear();

        if (LightManager.instance == null)
            return;

        List<PropLight> propLights = Traverse.Create(LightManager.instance).Field("propLights").GetValue<List<PropLight>>();

        if (propLights == null)
            return;

        foreach (PropLight propLight in propLights)
        {
            if (propLight == null || !propLight.levelLight)
                continue;

            Light light = propLight.GetComponent<Light>();

            if (light == null)
                continue;

            lights.Add(new LightState
            {
                Light = light,
                Halo = propLight.GetComponent("Halo") as Behaviour,
                Original = Traverse.Create(propLight).Field("originalIntensity").GetValue<float>()
            });
        }

        List<PropLightEmission> propEmissions = Traverse.Create(LightManager.instance).Field("propEmissions").GetValue<List<PropLightEmission>>();

        if (propEmissions == null)
            return;

        foreach (PropLightEmission emission in propEmissions)
        {
            if (emission == null || !emission.levelLight)
                continue;

            Material material = Traverse.Create(emission).Field("material").GetValue<Material>();

            if (material != null)
                emissions.Add(new EmissionState { Emission = emission, Material = material });
        }
    }
}
