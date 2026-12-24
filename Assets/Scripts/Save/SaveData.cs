using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
	public int money;

	public List<FurnitureCountSaveData> inventory =
		new List<FurnitureCountSaveData>();

	public List<PlacedFurnitureSaveData> placedFurniture =
		new List<PlacedFurnitureSaveData>();

	public List<MaterialCountSaveData> materials =
		new List<MaterialCountSaveData>();

	public List<FurnitureUpgradeSaveData> furnitureUpgrades
= new List<FurnitureUpgradeSaveData>();


	[Header("ゲーム進行")]
	public int currentProgress;
	public int currentUnlockIndex;

}

[Serializable]
public class FurnitureCountSaveData
{
	public string furnitureId;
	public int amount;
}

[Serializable]
public class PlacedFurnitureSaveData
{
	public string furnitureId;
	public Vector3 position;
	public Quaternion rotation;
}


[System.Serializable]
public class FurnitureUpgradeSaveData
{
	public string furnitureId;
	public int level;
}
