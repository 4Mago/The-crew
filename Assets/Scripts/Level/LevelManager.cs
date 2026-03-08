using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] Door[] doors;

    // [YOUR_PUZZLE_LOGIC] — Wire events here for custom puzzle chains.
    // Example: PressurePlate → Door open is handled via GameEvents.OnPressurePlateActivated
    // which Door subscribes to automatically. For more complex puzzles, add
    // references and custom event routing here.

    void OnEnable()
    {
        GameEvents.OnPressurePlateActivated += OnPlateActivated;
    }

    void OnDisable()
    {
        GameEvents.OnPressurePlateActivated -= OnPlateActivated;
    }

    void OnPlateActivated()
    {
        Debug.Log("[LevelManager] Pressure plate activated! Door(s) opening.");
    }
}