
using UnityEngine;

[CreateAssetMenu(
    fileName = "FurnitureData",
    menuName = "IslandHAL/Furniture Data"
)]
public class FurnitureData : ScriptableObject
{
    public string furnitureName;
    public GameObject prefab;
	public Sprite icon;
}
