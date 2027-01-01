
using System.Collections.Generic;
using UnityEngine;

public class StorageManager : MonoBehaviour
{
	public static StorageManager Instance { get; private set; }

	[Header("Inventory References")]
	[SerializeField]
	private InventoryManager inventoryManager;

	[SerializeField]
	private MaterialInventoryManager materialInventoryManager;

	[Header("Item Database")]
	[SerializeField]
	private List<FurnitureData> furnitureDatabase = new();

	[SerializeField]
	private List<MaterialData> materialDatabase = new();

	public IReadOnlyList<FurnitureData> FurnitureDatabase
	=> furnitureDatabase;

	public IReadOnlyList<MaterialData> MaterialDatabase
		=> materialDatabase;


	private class StorageInventory
	{
		public Dictionary<FurnitureData, int> furniture = new();
		public Dictionary<MaterialData, int> materials = new();
	}

	private readonly Dictionary<string, StorageInventory> storages = new();

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
	}

	private StorageInventory GetStorage(StorageContainer container)
	{
		if (container == null || string.IsNullOrEmpty(container.StorageId))
			return null;

		string id = container.StorageId;

		if (!storages.TryGetValue(id, out StorageInventory storage))
		{
			storage = new StorageInventory();
			storages.Add(id, storage);
		}

		return storage;
	}

	// -------------------------
	// Furniture
	// -------------------------

	public int GetFurnitureCount(
		StorageContainer container,
		FurnitureData furniture)
	{
		if (furniture == null)
			return 0;

		StorageInventory storage = GetStorage(container);

		if (storage == null)
			return 0;

		return storage.furniture.TryGetValue(furniture, out int count)
			? count
			: 0;
	}

	public bool DepositFurniture(
		StorageContainer container,
		FurnitureData furniture,
		int amount = 1)
	{
		if (inventoryManager == null ||
			furniture == null ||
			amount <= 0 ||
			container == null)
			return false;

		if (!inventoryManager.TryConsume(furniture, amount))
			return false;

		StorageInventory storage = GetStorage(container);

		if (storage == null)
		{
			inventoryManager.AddItem(furniture, amount);
			return false;
		}

		int current = GetFurnitureCount(container, furniture);
		storage.furniture[furniture] = current + amount;

		return true;
	}

	public bool WithdrawFurniture(
		StorageContainer container,
		FurnitureData furniture,
		int amount = 1)
	{
		if (inventoryManager == null ||
			furniture == null ||
			amount <= 0)
			return false;

		StorageInventory storage = GetStorage(container);

		if (storage == null ||
			GetFurnitureCount(container, furniture) < amount)
			return false;

		storage.furniture[furniture] -= amount;

		inventoryManager.AddItem(furniture, amount);

		return true;
	}

	// -------------------------
	// Materials
	// -------------------------

	public int GetMaterialCount(
		StorageContainer container,
		MaterialData material)
	{
		if (material == null)
			return 0;

		StorageInventory storage = GetStorage(container);

		if (storage == null)
			return 0;

		return storage.materials.TryGetValue(material, out int count)
			? count
			: 0;
	}

	public bool DepositMaterial(
		StorageContainer container,
		MaterialData material,
		int amount = 1)
	{
		if (materialInventoryManager == null ||
			material == null ||
			amount <= 0 ||
			container == null)
			return false;

		if (!materialInventoryManager.TryConsumeMaterial(material, amount))
			return false;

		StorageInventory storage = GetStorage(container);

		if (storage == null)
		{
			materialInventoryManager.AddMaterial(material, amount);
			return false;
		}

		int current = GetMaterialCount(container, material);
		storage.materials[material] = current + amount;

		return true;
	}

	public bool WithdrawMaterial(
		StorageContainer container,
		MaterialData material,
		int amount = 1)
	{
		if (materialInventoryManager == null ||
			material == null ||
			amount <= 0)
			return false;

		StorageInventory storage = GetStorage(container);

		if (storage == null ||
			GetMaterialCount(container, material) < amount)
			return false;

		storage.materials[material] -= amount;

		materialInventoryManager.AddMaterial(material, amount);

		return true;
	}

	public int GetInventoryFurnitureCount(FurnitureData furniture)
	{
		if (inventoryManager == null || furniture == null)
			return 0;

		return inventoryManager.GetCount(furniture);
	}

	public int GetInventoryMaterialCount(MaterialData material)
	{
		if (materialInventoryManager == null || material == null)
			return 0;

		return materialInventoryManager.GetCount(material);
	}


	// -------------------------
	// Save / Load
	// -------------------------

	public List<StorageContainerSaveData> GetSaveData()
	{
		List<StorageContainerSaveData> saveList = new();

		foreach (var pair in storages)
		{
			StorageContainerSaveData savedStorage =
				new StorageContainerSaveData();

			savedStorage.storageId = pair.Key;

			// Save furniture
			foreach (var furniturePair in pair.Value.furniture)
			{
				FurnitureData furniture = furniturePair.Key;

				if (furniture == null ||
					string.IsNullOrWhiteSpace(furniture.saveId))
					continue;

				savedStorage.furniture.Add(
					new FurnitureCountSaveData
					{
						furnitureId = furniture.saveId,
						amount = furniturePair.Value
					}
				);
			}

			// Save materials
			foreach (var materialPair in pair.Value.materials)
			{
				MaterialData material = materialPair.Key;

				if (material == null ||
					string.IsNullOrWhiteSpace(material.materialId))
					continue;

				savedStorage.materials.Add(
					new MaterialCountSaveData
					{
						materialId = material.materialId,
						amount = materialPair.Value
					}
				);
			}

			saveList.Add(savedStorage);
		}

		return saveList;
	}

	public void LoadSaveData(
		List<StorageContainerSaveData> saveList)
	{
		storages.Clear();

		if (saveList == null)
			return;

		foreach (StorageContainerSaveData savedStorage in saveList)
		{
			if (savedStorage == null ||
				string.IsNullOrWhiteSpace(savedStorage.storageId))
				continue;

			StorageInventory storage = new StorageInventory();

			// Load furniture
			if (savedStorage.furniture != null)
			{
				foreach (FurnitureCountSaveData savedFurniture
						 in savedStorage.furniture)
				{
					if (savedFurniture == null ||
						string.IsNullOrWhiteSpace(savedFurniture.furnitureId) ||
						savedFurniture.amount <= 0)
						continue;

					FurnitureData furniture = furnitureDatabase.Find(
						data => data != null &&
								data.saveId == savedFurniture.furnitureId
					);

					if (furniture == null)
					{
						Debug.LogWarning(
							"Storage furniture not found: " +
							savedFurniture.furnitureId
						);
						continue;
					}

					storage.furniture[furniture] =
						savedFurniture.amount;
				}
			}

			// Load materials
			if (savedStorage.materials != null)
			{
				foreach (MaterialCountSaveData savedMaterial
						 in savedStorage.materials)
				{
					if (savedMaterial == null ||
						string.IsNullOrWhiteSpace(savedMaterial.materialId) ||
						savedMaterial.amount <= 0)
						continue;

					MaterialData material = materialDatabase.Find(
						data => data != null &&
								data.materialId == savedMaterial.materialId
					);

					if (material == null)
					{
						Debug.LogWarning(
							"Storage material not found: " +
							savedMaterial.materialId
						);
						continue;
					}

					storage.materials[material] =
						savedMaterial.amount;
				}
			}

			storages[savedStorage.storageId] = storage;
		}
	}

}
