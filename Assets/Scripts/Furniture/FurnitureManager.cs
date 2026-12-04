
using UnityEngine;
using UnityEngine.InputSystem;

public class FurnitureManager : MonoBehaviour
{
    [SerializeField] private PlacementSystem placementSystem;
    [SerializeField] private FurnitureData testFurniture;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            placementSystem.BeginPlacement(testFurniture);
        }
    }
}
