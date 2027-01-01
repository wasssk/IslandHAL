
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
}
