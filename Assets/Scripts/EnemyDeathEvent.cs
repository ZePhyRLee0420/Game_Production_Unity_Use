using UnityEngine;
using System;

public static class EnemyDeathEvent
{
    public static event Action<Vector3> OnEnemyDeath;

    public static void NotifyDeath(Vector3 position)
    {
        OnEnemyDeath?.Invoke(position);
    }
}