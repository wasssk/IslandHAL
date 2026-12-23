
using System.Collections.Generic;
using UnityEngine;

public class FurnitureUpgradeManager : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private EconomyManager economyManager;
	[SerializeField] private MaterialInventoryManager materialInventory;

	[Header("Upgrade Database")]
	[SerializeField] private FurnitureUpgradeData[] upgradeDatabase;

	public FurnitureUpgradeData[] UpgradeDatabase => upgradeDatabase;

	[Header("Save Settings")]
	[SerializeField] private FurnitureData[] upgradeFurnitureDatabase;

	// 家具ごとのアップグレードレベル
	private Dictionary<FurnitureData, int> furnitureLevels =
		new Dictionary<FurnitureData, int>();

	public int GetLevel(FurnitureData furniture)
	{
		if (furniture == null)
			return 1;

		if (furnitureLevels.TryGetValue(furniture, out int level))
			return level;

		return 1;
	}

	public bool CanUpgrade(FurnitureUpgradeData upgradeData)
	{
		if (upgradeData == null ||
			upgradeData.targetFurniture == null)
			return false;

		// 現在のレベルを確認
		if (GetLevel(upgradeData.targetFurniture) != upgradeData.fromLevel)
			return false;

		// レベル設定を確認
		if (upgradeData.toLevel <= upgradeData.fromLevel)
			return false;

		// お金を確認
		if (!economyManager.HasEnoughMoney(upgradeData.moneyCost))
			return false;

		// 素材を確認
		foreach (MaterialRequirement requirement
				 in upgradeData.materialRequirements)
		{
			if (requirement.material == null ||
				requirement.amount <= 0)
				return false;

			if (!materialInventory.HasMaterial(
				requirement.material,
				requirement.amount))
				return false;
		}

		return true;
	}

	public bool Upgrade(FurnitureUpgradeData upgradeData)
	{
		if (!CanUpgrade(upgradeData))
		{
			Debug.Log("アップグレードできません。お金や素材を確認してください。");
			return false;
		}

		// お金を消費
		if (!economyManager.TrySpend(upgradeData.moneyCost))
			return false;

		// 素材を消費
		foreach (MaterialRequirement requirement
				 in upgradeData.materialRequirements)
		{
			if (!materialInventory.TryConsumeMaterial(
				requirement.material,
				requirement.amount))
			{
				Debug.LogError("素材の消費に失敗しました。");
				return false;
			}
		}

		// レベルを更新
		furnitureLevels[upgradeData.targetFurniture] =
			upgradeData.toLevel;

		ApplyUpgradeVisuals();

		Debug.Log(
			upgradeData.upgradeName +
			" がレベル " +
			upgradeData.toLevel +
			" になりました！"
		);

		return true;
	}

	public List<FurnitureUpgradeSaveData> GetSaveData()
	{
		List<FurnitureUpgradeSaveData> saveData =
			new List<FurnitureUpgradeSaveData>();

		foreach (var pair in furnitureLevels)
		{
			if (pair.Key == null)
				continue;

			saveData.Add(new FurnitureUpgradeSaveData
			{
				furnitureId = pair.Key.saveId,
				level = pair.Value
			});
		}

		return saveData;
	}

	public void LoadSaveData(List<FurnitureUpgradeSaveData> saveData)
	{
		furnitureLevels.Clear();

		if (saveData == null)
			return;

		foreach (FurnitureUpgradeSaveData data in saveData)
		{
			if (data == null)
				continue;

			FurnitureData furniture =
				System.Array.Find(
					upgradeFurnitureDatabase,
					item => item != null && item.saveId == data.furnitureId
				);

			if (furniture != null)
			{
				furnitureLevels[furniture] = data.level;
			}
		}
	}

	public void ApplyUpgradeVisuals()
	{
		FurnitureItem[] furnitureItems =
			FindObjectsByType<FurnitureItem>(FindObjectsSortMode.None);

		foreach (FurnitureItem item in furnitureItems)
		{
			if (item.Data == null)
				continue;

			int level = GetLevel(item.Data);

			item.ApplyUpgradeVisual(level);
		}
	}


	public FurnitureUpgradeData GetNextUpgrade(FurnitureData furniture)
	{
		if (furniture == null || upgradeDatabase == null)
			return null;

		int currentLevel = GetLevel(furniture);

		foreach (FurnitureUpgradeData data in upgradeDatabase)
		{
			if (data == null)
				continue;

			if (data.targetFurniture == furniture &&
				data.fromLevel == currentLevel)
			{
				return data;
			}
		}

		return null;
	}

}
