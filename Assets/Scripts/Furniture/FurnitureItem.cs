
using UnityEngine;

public class FurnitureItem : MonoBehaviour
{
    public FurnitureData Data { get; private set; }

    public void Initialize(FurnitureData data)
    {
        Data = data;
    }
}
