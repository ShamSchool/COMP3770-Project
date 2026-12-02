using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>Tracks the player before firing a laser from each placed turret tile.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Tilemap))]
public class PlacedTurretLasers : MonoBehaviour
{
    [SerializeField] private Vector3Int[] turretCells;
    [SerializeField, Min(0.1f)] private float range = 7f;
    [SerializeField, Min(0.1f)] private float warningTime = 1.5f;
    [SerializeField, Min(0.1f)] private float fireTime = 0.4f;
    [SerializeField, Min(0.1f)] private float cooldownTime = 2f;
    [SerializeField] private LayerMask blockingLayers = 1 << 3;

    private enum Phase { Waiting, Warning, Firing, Cooldown }

    private sealed class Turret
    {
        public Vector2 Origin;
        public LineRenderer Beam;
        public Phase Phase;
        public float TimeRemaining;
        public Vector2 Direction;
    }

    private Turret[] turrets;
    private Material beamMaterial;
    private PlayerRespawn player;
    private ContactFilter2D wallFilter;
    private readonly ContactFilter2D playerFilter = new ContactFilter2D { useTriggers = false };
    private readonly RaycastHit2D[] wallHits = new RaycastHit2D[1];
    private readonly List<RaycastHit2D> playerHits = new List<RaycastHit2D>();

    private void Start()
    {
        var tilemap = GetComponent<Tilemap>();
        wallFilter = new ContactFilter2D { useTriggers = false };
        wallFilter.SetLayerMask(blockingLayers);

        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null) beamMaterial = new Material(shader);

        turrets = new Turret[turretCells.Length];
        for (int i = 0; i < turretCells.Length; i++)
        {
            var cell = turretCells[i];
            // Replace the baked beam tile while keeping the turret and its collider.
            tilemap.SetTile(cell + Vector3Int.left, null);

            var beamObject = new GameObject("Turret beam " + (i + 1));
            beamObject.transform.SetParent(transform, false);
            var beam = beamObject.AddComponent<LineRenderer>();
            beam.useWorldSpace = true;
            beam.positionCount = 2;
            beam.sortingOrder = 10;
            beam.enabled = false;
            if (beamMaterial != null) beam.sharedMaterial = beamMaterial;

            turrets[i] = new Turret
            {
                Origin = tilemap.GetCellCenterWorld(cell) + Vector3.left * 0.45f,
                Beam = beam
            };
        }
    }

    private void FixedUpdate()
    {
        if (turrets == null) return;
        if (player == null) player = FindFirstObjectByType<PlayerRespawn>();

        foreach (var turret in turrets)
        {
            UpdateTurret(turret);
        }
    }

    private void UpdateTurret(Turret turret)
    {
        if (turret.Phase == Phase.Cooldown)
        {
            turret.TimeRemaining -= Time.fixedDeltaTime;
            if (turret.TimeRemaining <= 0f) turret.Phase = Phase.Waiting;
            return;
        }

        if (turret.Phase != Phase.Firing)
        {
            if (player == null || !player.isActiveAndEnabled)
            {
                CancelWarning(turret);
                return;
            }

            Collider2D playerCollider = player.GetComponentInChildren<Collider2D>();
            Vector2 target = playerCollider != null ? (Vector2)playerCollider.bounds.center : (Vector2)player.transform.position;
            Vector2 offset = target - turret.Origin;
            // The artwork faces left, so acquire targets on that side only.
            if (offset.x >= 0f || offset.sqrMagnitude > range * range || offset.sqrMagnitude < 0.0001f)
            {
                CancelWarning(turret);
                return;
            }

            Vector2 direction = offset.normalized;
            float targetDistance = offset.magnitude;
            if (Physics2D.Raycast(turret.Origin, direction, wallFilter, wallHits, targetDistance) > 0)
            {
                CancelWarning(turret);
                return;
            }

            turret.Direction = direction;
            if (turret.Phase == Phase.Waiting)
            {
                turret.Phase = Phase.Warning;
                turret.TimeRemaining = Mathf.Max(0.1f, warningTime);
            }
            else
            {
                turret.TimeRemaining -= Time.fixedDeltaTime;
                if (turret.TimeRemaining <= 0f)
                {
                    turret.Phase = Phase.Firing;
                    turret.TimeRemaining = Mathf.Max(0.1f, fireTime);
                }
            }
        }
        else
        {
            turret.TimeRemaining -= Time.fixedDeltaTime;
            if (turret.TimeRemaining <= 0f)
            {
                turret.Phase = Phase.Cooldown;
                turret.TimeRemaining = Mathf.Max(0.1f, cooldownTime);
                turret.Beam.enabled = false;
                return;
            }
        }

        float distance = Physics2D.Raycast(turret.Origin, turret.Direction, wallFilter, wallHits, range) > 0
            ? wallHits[0].distance : range;
        bool firing = turret.Phase == Phase.Firing;
        var beam = turret.Beam;
        beam.enabled = true;
        beam.SetPosition(0, turret.Origin);
        beam.SetPosition(1, turret.Origin + turret.Direction * distance);
        beam.startWidth = beam.endWidth = firing ? 0.12f : 0.04f;
        beam.startColor = beam.endColor = firing ? Color.red : new Color(1f, 0.75f, 0.1f, 0.8f);

        if (firing && DetectPlayer(turret.Origin, turret.Direction, distance)) player.RequestRespawn();
    }

    private static void CancelWarning(Turret turret)
    {
        turret.Phase = Phase.Waiting;
        turret.Beam.enabled = false;
    }

    private bool DetectPlayer(Vector2 origin, Vector2 direction, float distance)
    {
        if (player == null || !player.isActiveAndEnabled || distance <= 0f) return false;
        int hitCount = Physics2D.Raycast(origin, direction, playerFilter, playerHits, distance);
        for (int i = 0; i < hitCount; i++)
        {
            if (playerHits[i].collider.GetComponentInParent<PlayerRespawn>() == player) return true;
        }
        return false;
    }

    private void OnDisable()
    {
        if (turrets == null) return;
        foreach (var turret in turrets)
        {
            turret.Phase = Phase.Waiting;
            turret.Beam.enabled = false;
        }
    }

    private void OnDestroy()
    {
        if (beamMaterial != null) Destroy(beamMaterial);
    }
}
