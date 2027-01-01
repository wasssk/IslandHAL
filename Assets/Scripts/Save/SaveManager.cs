
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Purchasing;

public class SaveManager : MonoBehaviour
{
	public static SaveManager Instance { get; private set; }

	[Header("References")]
	[SerializeField] private EconomyManager economyManager;
	[SerializeField] private InventoryManager inventoryManager;
	[SerializeField] private MaterialInventoryManager materialInventoryManager;
	[SerializeField] private FurnitureUpgradeManager furnitureUpgradeManager;

	[Header("ゲーム進行")]
	[SerializeField]
	private GameProgressManager gameProgressManager;


	[Header("Furniture Database")]
	[SerializeField]
	private List<FurnitureData> furnitureDatabase = new();
	[SerializeField]
	private List<MaterialData> materialDatabase = new();

	private string SavePath =>
		Path.Combine(Application.persistentDataPath, "saveData.json");

	private void Start()
	{
		LoadGame();
	}

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
	}

	// -------------------------
	// Save
	// -------------------------

	public void SaveGame()
	{
		if (economyManager == null || inventoryManager == null)
		{
			Debug.LogError("SaveManager references are missing.");
			return;
		}

		SaveData saveData = new SaveData();

		// Save money
		saveData.money = economyManager.CurrentMoney;

		// Save inventory
		foreach (FurnitureData data in furnitureDatabase)
		{
			if (data == null || string.IsNullOrWhiteSpace(data.saveId))
				continue;

			saveData.inventory.Add(new FurnitureCountSaveData
			{
				furnitureId = data.saveId,
				amount = inventoryManager.GetCount(data)
			});
		}
		
		// Save Material
		foreach (MaterialData data in materialDatabase)
		{
			if (data == null ||
				string.IsNullOrWhiteSpace(data.materialId))
				continue;

			saveData.materials.Add(new MaterialCountSaveData
			{
				materialId = data.materialId,
				amount = materialInventoryManager.GetCount(data)
			});
		}

		// Save FurnitureUpgrade
		saveData.furnitureUpgrades =
			furnitureUpgradeManager.GetSaveData();

		// Save Progress

		saveData.currentProgress =
			gameProgressManager.CurrentProgress;

		saveData.currentUnlockIndex =
			gameProgressManager.GetCurrentUnlockIndex();


		// Save placed furniture
		FurnitureItem[] furnitureItems =
			FindObjectsByType<FurnitureItem>(FindObjectsSortMode.None);

		foreach (FurnitureItem item in furnitureItems)
		{
			if (item == null || item.Data == null)
				continue;

			if (string.IsNullOrWhiteSpace(item.Data.saveId))
				continue;

			StorageContainer storageContainer =
				item.GetComponent<StorageContainer>();

			string storageId = storageContainer != null
				? storageContainer.StorageId : null;

			saveData.placedFurniture.Add(
				new PlacedFurnitureSaveData
				{
					furnitureId = item.Data.saveId,
					position = item.transform.position,
					rotation = item.transform.rotation,
					storageId = storageId
				}
			);
		}

		// Save storage contents
		if (StorageManager.Instance != null)
		{
			saveData.storageContainers =
				StorageManager.Instance.GetSaveData();
		}


		string json = JsonUtility.ToJson(saveData, true);

		try
		{
			File.WriteAllText(SavePath, json);
			Debug.Log("Game saved: " + SavePath);
		}
		catch (System.Exception e)
		{
			Debug.LogError("Save failed: " + e.Message);
		}
	}

	// -------------------------
	// Load
	// -------------------------

	public void LoadGame()
	{
		if (economyManager == null || inventoryManager == null)
		{
			Debug.LogError("SaveManager references are missing.");
			return;
		}

		if (!File.Exists(SavePath))
		{
			Debug.Log("Save file not found. Starting new game.");
			return;
		}

		try
		{
			string json = File.ReadAllText(SavePath);
			SaveData saveData = JsonUtility.FromJson<SaveData>(json);

			if (saveData == null)
			{
				Debug.LogError("Save data is invalid.");
				return;
			}
			if (saveData.materials == null)
			{
				saveData.materials =
					new List<MaterialCountSaveData>();
			}
			if (saveData.storageContainers == null)
			{
				saveData.storageContainers =
					new List<StorageContainerSaveData>();
			}

			if (saveData.placedFurniture == null)
			{
				saveData.placedFurniture =
					new List<PlacedFurnitureSaveData>();
			}

			if (saveData.inventory == null)
			{
				saveData.inventory =
					new List<FurnitureCountSaveData>();
			}

			// Restore money
			economyManager.SetMoney(300+saveData.money);

			// Restore inventory
			foreach (FurnitureData data in furnitureDatabase)
			{
				if (data == null)
					continue;

				FurnitureCountSaveData savedItem =
					saveData.inventory.Find(
						x => x.furnitureId == data.saveId
					);

				int amount = savedItem != null
					? savedItem.amount
					: 0;

				inventoryManager.SetCount(data, amount);
			}

			// Restore material
			foreach (MaterialData data in materialDatabase)
			{
				if (data == null)
					continue;

				MaterialCountSaveData savedMaterial =
					saveData.materials.Find(
						x => x.materialId == data.materialId
					);

				int amount = savedMaterial != null
					? savedMaterial.amount
					: 0;

				materialInventoryManager.SetCount(data, amount);
			}

			// restore furnitureUpgrade
			if (furnitureUpgradeManager != null)
			{
				furnitureUpgradeManager.LoadSaveData(
					saveData.furnitureUpgrades
				);
			}

			// restore progress

			gameProgressManager.LoadProgressData(
				saveData.currentProgress,
				saveData.currentUnlockIndex
			);


			// Remove currently placed furniture
			FurnitureItem[] existingFurniture =
				FindObjectsByType<FurnitureItem>(
					FindObjectsSortMode.None
				);

			foreach (FurnitureItem item in existingFurniture)
			{
				if (item != null)
					Destroy(item.gameObject);
			}

			// Restore placed furniture
			foreach (PlacedFurnitureSaveData savedFurniture
					 in saveData.placedFurniture)
			{
				FurnitureData data =
					FindFurnitureData(savedFurniture.furnitureId);

				if (data == null || data.prefab == null)
				{
					Debug.LogWarning(
						"Furniture not found: " +
						savedFurniture.furnitureId
					);
					continue;
				}

				GameObject obj = Instantiate(
					data.prefab,
					savedFurniture.position,
					savedFurniture.rotation
				);


				StorageContainer storageContainer =
					obj.GetComponent<StorageContainer>();

				if (storageContainer != null &&
					!string.IsNullOrEmpty(savedFurniture.storageId))
				{
					storageContainer.SetStorageId(
						savedFurniture.storageId
					);
				}


				FurnitureItem item =
					obj.GetComponent<FurnitureItem>();

				if (item == null)
					item = obj.AddComponent<FurnitureItem>();

				item.Initialize(data);

				SetLayerRecursively(
					obj,
					LayerMask.NameToLayer("Furniture")
				);
			}


			if (StorageManager.Instance != null)
			{
				StorageManager.Instance.LoadSaveData(
					saveData.storageContainers
				);
			}


			// 配置後にレベルアップ適用
			if (furnitureUpgradeManager != null)
			{
				furnitureUpgradeManager.ApplyUpgradeVisuals();
			}

			Debug.Log("Game loaded successfully.");
		}
		catch (System.Exception e)
		{
			Debug.LogError("Load failed: " + e.Message);
		}
	}

	// -------------------------
	// Utilities
	// -------------------------

	private FurnitureData FindFurnitureData(string id)
	{
		return furnitureDatabase.Find(
			data => data != null && data.saveId == id
		);
	}

	private void SetLayerRecursively(GameObject obj, int layer)
	{
		if (layer < 0)
			return;

		obj.layer = layer;

		foreach (Transform child in obj.transform)
		{
			SetLayerRecursively(child.gameObject, layer);
		}
	}
}
