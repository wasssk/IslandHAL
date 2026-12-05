
using UnityEngine;

public class FurnitureItem : MonoBehaviour
{
    public FurnitureData Data { get; private set; }

	public BoxCollider PlacementCollider { get; private set; }

	private void Awake()
	{
		PlacementCollider = GetComponent<BoxCollider>();
	}

    public void Initialize(FurnitureData data)
    {
        Data = data;
    }
}
