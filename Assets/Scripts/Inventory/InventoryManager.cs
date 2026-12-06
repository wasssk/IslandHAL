
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InitialInventoryItem
{
	public FurnitureData furniture;
	[Min(0)] public int amount = 1;
}

public class InventoryManager : MonoBehaviour
{
	[Header("Initial Inventory")]
	[SerializeField]
	private List<InitialInventoryItem> initialItems = new();

	private readonly Dictionary<FurnitureData, int> inventory = new();

	public event Action OnInventoryChanged;

	private void Awake()
	{
		InitializeInventory();
	}

	private void InitializeInventory()
	{
		inventory.Clear();

		foreach (InitialInventoryItem item in initialItems)
		{
			if (item.furniture == null)
				continue;

			AddItem(item.furniture, item.amount, false);
		}

		OnInventoryChanged?.Invoke();
	}

	public int GetCount(FurnitureData furniture)
	{
		if (furniture == null)
			return 0;

		return inventory.TryGetValue(furniture, out int count)
			? count
			: 0;
	}

	public bool HasItem(FurnitureData furniture, int amount = 1)
	{
		return furniture != null &&
			   amount > 0 &&
			   GetCount(furniture) >= amount;
	}

	public bool TryConsume(FurnitureData furniture, int amount = 1)
	{
		if (!HasItem(furniture, amount))
			return false;

		inventory[furniture] -= amount;

		OnInventoryChanged?.Invoke();

		return true;
	}

	public void AddItem(
		FurnitureData furniture,
		int amount = 1,
		bool notify = true)
	{
		if (furniture == null || amount <= 0)
			return;

		int currentCount = GetCount(furniture);

		inventory[furniture] = currentCount + amount;

		if (notify)
			OnInventoryChanged?.Invoke();
	}
	public void SetCount(FurnitureData furniture, int amount)
	{
		if (furniture == null)
			return;

		inventory[furniture] = Mathf.Max(0, amount);

		OnInventoryChanged?.Invoke();
	}
}
