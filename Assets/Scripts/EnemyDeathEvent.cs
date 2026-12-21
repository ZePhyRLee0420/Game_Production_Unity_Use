using UnityEngine;
using System;

public static class EnemyDeathEvent
{
    public static event Action<Vector3, int, int> OnEnemyDeath;

    public static void NotifyDeath(
        Vector3 position,
        int damage,
        int chainGeneration)
    {
        OnEnemyDeath?.Invoke(
            position,
            damage,
            chainGeneration
        );
    }
}
