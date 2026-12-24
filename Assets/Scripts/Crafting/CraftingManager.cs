
using UnityEngine;

public class CraftingManager : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private MaterialInventoryManager materialInventory;
	[SerializeField] private InventoryManager furnitureInventory;

	[Header("進行度管理")]
	[SerializeField]
	private GameProgressManager gameProgressManager;


	public bool CanCraft(CraftingRecipe recipe)
	{
		if (recipe == null)
			return false;

		if (recipe.resultFurniture == null)
			return false;

		if (recipe.requirements == null || recipe.requirements.Count == 0)
			return false;

		foreach (MaterialRequirement requirement in recipe.requirements)
		{
			if (requirement.material == null || requirement.amount <= 0)
				return false;

			if (!materialInventory.HasMaterial(
				requirement.material,
				requirement.amount))
			{
				return false;
			}
		}

		return true;
	}

	public bool Craft(CraftingRecipe recipe)
	{
		if (!CanCraft(recipe))
		{
			Debug.Log("素材が不足しているか、レシピが不正です。");
			return false;
		}

		// 必要素材を消費
		foreach (MaterialRequirement requirement in recipe.requirements)
		{
			bool consumed = materialInventory.TryConsumeMaterial(
				requirement.material,
				requirement.amount
			);

			if (!consumed)
			{
				Debug.LogError("素材の消費に失敗しました。");
				return false;
			}
		}

		// 完成した家具をインベントリに追加
		furnitureInventory.AddItem(recipe.resultFurniture, 1);

		// 充実度を加算
		if (recipe.resultFurniture != null &&
			recipe.resultFurniture.progressItemData != null &&
			gameProgressManager != null)
		{
			gameProgressManager.AddProgress(
				recipe.resultFurniture.progressItemData
			);
		}

		Debug.Log(recipe.recipeName + "をクラフトしました！");

		return true;
	}
}
