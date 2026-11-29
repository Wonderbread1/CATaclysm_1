
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class TorchSafeZone : MonoBehaviour
{
    public static readonly List<TorchSafeZone> ActiveZones =
        new List<TorchSafeZone>();

    private CircleCollider2D zoneCollider;

    private void Awake()
    {
        zoneCollider = GetComponent<CircleCollider2D>();
        zoneCollider.isTrigger = true;
    }

    private void OnEnable()
    {
        if (!ActiveZones.Contains(this))
            ActiveZones.Add(this);
    }

    private void OnDisable()
    {
        ActiveZones.Remove(this);
    }

    public Vector2 Center
    {
        get
        {
            return transform.TransformPoint(zoneCollider.offset);
        }
    }

    public float Radius
    {
        get
        {
            Vector3 scale = transform.lossyScale;
            return zoneCollider.radius *
                Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        }
    }

    public bool Contains(Vector2 position)
    {
        return Vector2.Distance(position, Center) <= Radius;
    }

    public static bool IsProtected(Vector2 position)
    {
        foreach (TorchSafeZone zone in ActiveZones)
        {
            if (zone != null && zone.Contains(position))
                return true;
        }

        return false;
    }
}
