using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<float, float> OnHealthChanged;
    public static event Action OnCollectiblePicked;
    public static event Action<GameObject> OnEnemyDied;
    public static event Action OnLevelWin;
    public static event Action<int> OnComboChanged;
    public static event Action OnPressurePlateActivated;

    public static void HealthChanged(float current, float max) => OnHealthChanged?.Invoke(current, max);
    public static void CollectiblePicked() => OnCollectiblePicked?.Invoke();
    public static void EnemyDied(GameObject enemy) => OnEnemyDied?.Invoke(enemy);
    public static void LevelWin() => OnLevelWin?.Invoke();
    public static void ComboChanged(int combo) => OnComboChanged?.Invoke(combo);
    public static void PressurePlateActivated() => OnPressurePlateActivated?.Invoke();
}