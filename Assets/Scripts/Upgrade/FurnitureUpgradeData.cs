
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
	fileName = "NewFurnitureUpgrade",
	menuName = "Game/Furniture Upgrade"
)]
public class FurnitureUpgradeData : ScriptableObject
{
	[Header("Upgrade Settings")]
	public string upgradeName;
	public FurnitureData targetFurniture;

	[Header("Level Settings")]
	public int fromLevel = 1;
	public int toLevel = 2;

	[Header("Cost Settings")]
	public int moneyCost;

	public List<MaterialRequirement> materialRequirements;
}
