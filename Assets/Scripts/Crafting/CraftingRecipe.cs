using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
	fileName = "NewCraftingRecipe",
	menuName = "Game/Crafting Recipe"
)]
public class CraftingRecipe : ScriptableObject
{
	[Header("Recipe Settings")]
	public string recipeName;
	public FurnitureData resultFurniture;

	[Header("Material Requirements")]
	public List<MaterialRequirement> requirements;
}

[System.Serializable]
public class MaterialRequirement
{
	public MaterialData material;
	public int amount;
}