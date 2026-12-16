using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public sealed class EnemyWaveClip : PlayableAsset, ITimelineClipAsset, IPropertyPreview
{
    [Serializable]
    public class Flight
    {
        public ExposedReference<Transform> ship;
        [Min(0.01f)] public float scale = 1;
        [Min(1)] public int hits = 2;
        [Min(0)] public int points = 10;
        [Tooltip("Positions are local to the player rig. Positive Z is ahead of the ship.")]
        public Vector3 entry = new Vector3(-80, 60, 130);
        public Vector3 formation = new Vector3(0, 0, 80);
        [Tooltip("Travel through the formation point in units per half clip.")]
        public Vector3 drift = new Vector3(12, 0, -25);
        public Vector3 exit = new Vector3(70, 10, -30);

        public void Sample(Transform ship, float u)
        {
            // Both cubics meet with the same velocity and zero acceleration at u = 0.
            Vector3 bend = u < 0 ? formation - entry - drift : exit - formation - drift;
            Vector3 position = formation + drift * u + bend * (u * u * u);
            Vector3 tangent = drift + bend * (3 * u * u);
            float bank = Mathf.Clamp(-tangent.x * 0.35f, -38, 38);
            Quaternion heading = Quaternion.LookRotation(new Vector3(tangent.x, tangent.y, Mathf.Min(-25, tangent.z)));
            ship.localScale = Vector3.one * scale;
            ship.SetLocalPositionAndRotation(position, heading * Quaternion.Euler(0, 0, bank));
        }
    }

    [SerializeField] ExposedReference<GameObject> waveGroup;
    [SerializeField] Flight[] ships = { new Flight() };
    public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var resolver = graph.GetResolver();
        var group = waveGroup.Resolve(resolver);
        if (!group) return Playable.Null;

        var wave = ScriptPlayable<WaveBehaviour>.Create(graph);
        var behaviour = wave.GetBehaviour();
        behaviour.gameObject = group;
        behaviour.flights = ships;
        behaviour.instances = new Transform[ships.Length];
        for (int i = 0; i < ships.Length; i++)
        {
            var flight = ships[i];
            var ship = flight.ship.Resolve(resolver);
            if (!ship || !ship.IsChildOf(group.transform))
            {
                Debug.LogWarning($"Check ship {i + 1} in wave {group.name}.", group);
                continue;
            }

            behaviour.instances[i] = ship;
            if (Application.isPlaying)
                ship.GetComponentInChildren<Enemy>(true)?.Configure(flight.hits, flight.points);
        }
        return wave;
    }

    // Let the Timeline editor restore the scene when preview ends.
    public void GatherProperties(PlayableDirector director, IPropertyCollector driver)
    {
        var group = waveGroup.Resolve(director);
        if (!group) return;
        driver.AddFromName(group, "m_IsActive");
        foreach (var flight in ships)
        {
            var ship = flight.ship.Resolve(director);
            if (ship && ship.IsChildOf(group.transform))
                driver.AddFromComponent(ship.gameObject, ship);
        }
    }

    sealed class WaveBehaviour : ActivationControlPlayable
    {
        public Flight[] flights;
        public Transform[] instances;

        public override void PrepareFrame(Playable playable, FrameData info)
        {
            if (info.effectiveWeight <= 0 || playable.GetDuration() <= 0) return;
            float u = 2 * Mathf.Clamp01((float)(playable.GetTime() / playable.GetDuration())) - 1;
            for (int i = 0; i < instances.Length; i++)
                if (instances[i]) flights[i].Sample(instances[i], u);
        }
    }
}
