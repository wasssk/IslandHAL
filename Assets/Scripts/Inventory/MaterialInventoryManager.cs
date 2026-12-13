
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InitialMaterialItem
{
	public MaterialData material;

	[Min(0)]
	public int amount = 0;
}

public class MaterialInventoryManager : MonoBehaviour
{
	[Header("Initial Materials")]
	[SerializeField]
	private List<InitialMaterialItem> initialItems = new();

	private readonly Dictionary<MaterialData, int> inventory = new();

	public event Action OnMaterialInventoryChanged;

	private void Awake()
	{
		InitializeInventory();
	}

	private void InitializeInventory()
	{
		inventory.Clear();

		foreach (InitialMaterialItem item in initialItems)
		{
			if (item.material == null)
				continue;

			AddMaterial(item.material, item.amount, false);
		}

		OnMaterialInventoryChanged?.Invoke();
	}

	public int GetCount(MaterialData material)
	{
		if (material == null)
			return 0;

		return inventory.TryGetValue(material, out int count)
			? count
			: 0;
	}

	public bool HasMaterial(MaterialData material, int amount = 1)
	{
		return material != null &&
			   amount > 0 &&
			   GetCount(material) >= amount;
	}

	public bool TryConsumeMaterial(
		MaterialData material,
		int amount = 1)
	{
		if (!HasMaterial(material, amount))
			return false;

		inventory[material] -= amount;

		OnMaterialInventoryChanged?.Invoke();

		return true;
	}

	public void AddMaterial(
		MaterialData material,
		int amount = 1,
		bool notify = true)
	{
		if (material == null || amount <= 0)
			return;

		int currentCount = GetCount(material);

		inventory[material] = currentCount + amount;

		if (notify)
			OnMaterialInventoryChanged?.Invoke();
	}

	public void SetCount(MaterialData material, int amount)
	{
		if (material == null)
			return;

		inventory[material] = Mathf.Max(0, amount);

		OnMaterialInventoryChanged?.Invoke();
	}
}
