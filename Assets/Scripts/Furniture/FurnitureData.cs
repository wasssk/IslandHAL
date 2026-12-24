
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


	[Header("Shop Settings")]
	[Min(0)]
	public int price = 100;

	[Header("Save Settings")]
	public string saveId;

	[Header("充実度")]
	public ProgressItemData progressItemData;

}
