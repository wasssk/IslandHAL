
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class FurnitureCatalogUI : MonoBehaviour
{
	[System.Serializable]
	private class FurnitureButtonEntry
	{
		public FurnitureData data;
		public Button button;
		public TMP_Text countText;
	}

	[Header("References")]
	[SerializeField] private Transform content;
	[SerializeField] private Button furnitureButtonPrefab;
	[SerializeField] private PlacementSystem placementSystem;
	[SerializeField] private InventoryManager inventoryManager;

	[Header("Furniture List")]
	[SerializeField] private List<FurnitureData> furnitureList = new();

	private readonly List<FurnitureButtonEntry> entries = new();

	private void Start()
	{
		if (inventoryManager == null ||
			placementSystem == null ||
			content == null ||
			furnitureButtonPrefab == null)
		{
			Debug.LogError("FurnitureCatalogUI references are missing.");
			return;
		}

		CreateButtons();

		inventoryManager.OnInventoryChanged += RefreshInventoryUI;

		RefreshInventoryUI();
	}

	private void OnDestroy()
	{
		if (inventoryManager != null)
			inventoryManager.OnInventoryChanged -= RefreshInventoryUI;
	}

	private void CreateButtons()
	{
		foreach (FurnitureData data in furnitureList)
		{
			if (data == null)
				continue;

			Button button = Instantiate(
				furnitureButtonPrefab,
				content
			);

			TMP_Text[] texts =
				button.GetComponentsInChildren<TMP_Text>(true);

			TMP_Text label = null;
			TMP_Text countText = null;

			foreach (TMP_Text text in texts)
			{
				if (text.name == "Label")
					label = text;

				if (text.name == "Count")
					countText = text;
			}

			if (label != null)
				label.text = data.furnitureName;

			Transform iconTransform =
				button.transform.Find("Icon");

			if (iconTransform != null)
			{
				Image icon =
					iconTransform.GetComponent<Image>();

				if (icon != null)
				{
					icon.sprite = data.icon;
					icon.enabled = data.icon != null;
				}
			}

			FurnitureData selectedData = data;

			button.onClick.AddListener(() =>
			{
				SelectFurniture(selectedData);
			});

			entries.Add(new FurnitureButtonEntry
			{
				data = data,
				button = button,
				countText = countText
			});
		}
	}

	private void SelectFurniture(FurnitureData data)
	{
		if (!inventoryManager.HasItem(data))
			return;

		placementSystem.BeginPlacement(data);
	}

	private void RefreshInventoryUI()
	{
		foreach (FurnitureButtonEntry entry in entries)
		{
			int count = inventoryManager.GetCount(entry.data);

			entry.button.interactable = count > 0;

			if (entry.countText != null)
				entry.countText.text = "× " + count;
		}
	}
}
