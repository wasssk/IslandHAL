
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MaterialCatalogUI : MonoBehaviour
{
	[System.Serializable]
	private class MaterialEntry
	{
		public MaterialData data;
		public TMP_Text countText;
	}

	[Header("References")]
	[SerializeField] private Transform content;
	[SerializeField] private GameObject materialSlotPrefab;
	[SerializeField] private MaterialInventoryManager inventoryManager;

	[Header("Material List")]
	[SerializeField]
	private List<MaterialData> materialList = new();

	private readonly List<MaterialEntry> entries = new();

	private void Start()
	{
		if (content == null ||
			materialSlotPrefab == null ||
			inventoryManager == null)
		{
			Debug.LogError("MaterialCatalogUI references are missing.");
			return;
		}

		CreateSlots();

		inventoryManager.OnMaterialInventoryChanged += RefreshUI;

		RefreshUI();
	}

	private void OnDestroy()
	{
		if (inventoryManager != null)
		{
			inventoryManager.OnMaterialInventoryChanged -= RefreshUI;
		}
	}

	private void CreateSlots()
	{
		foreach (MaterialData data in materialList)
		{
			if (data == null)
				continue;

			GameObject slot = Instantiate(
				materialSlotPrefab,
				content
			);

			TMP_Text[] texts =
				slot.GetComponentsInChildren<TMP_Text>(true);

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
				label.text = data.materialName;

			Transform iconTransform = slot.transform.Find("Icon");

			if (iconTransform != null)
			{
				Image icon = iconTransform.GetComponent<Image>();

				if (icon != null)
				{
					icon.sprite = data.icon;
					icon.enabled = data.icon != null;
				}
			}

			entries.Add(new MaterialEntry
			{
				data = data,
				countText = countText
			});
		}
	}

	private void RefreshUI()
	{
		foreach (MaterialEntry entry in entries)
		{
			int count = inventoryManager.GetCount(entry.data);

			if (entry.countText != null)
				entry.countText.text = "× " + count;
		}
	}
}
