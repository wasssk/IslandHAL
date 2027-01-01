
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StorageUI : MonoBehaviour
{
	public static StorageUI Instance { get; private set; }

	[Header("UI References")]
	[SerializeField] private GameObject storagePanel;
	[SerializeField] private Transform itemContent;
	[SerializeField] private GameObject storageItemPrefab;

	public StorageContainer CurrentContainer { get; private set; }

	private readonly List<GameObject> itemObjects = new();

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;

		if (storagePanel != null)
			storagePanel.SetActive(false);
	}

	public void Open(StorageContainer container)
	{
		if (container == null)
			return;

		CurrentContainer = container;

		if (storagePanel != null)
			storagePanel.SetActive(true);

		RefreshItemList();
	}

	public void Close()
	{
		if (storagePanel != null)
			storagePanel.SetActive(false);

		CurrentContainer = null;
	}

	private void RefreshItemList()
	{
		ClearItemList();

		if (CurrentContainer == null ||
			StorageManager.Instance == null ||
			itemContent == null ||
			storageItemPrefab == null)
			return;

		StorageManager manager = StorageManager.Instance;

		foreach (FurnitureData furniture in manager.FurnitureDatabase)
		{
			if (furniture == null)
				continue;

			CreateFurnitureItem(furniture);
		}

		foreach (MaterialData material in manager.MaterialDatabase)
		{
			if (material == null)
				continue;

			CreateMaterialItem(material);
		}
	}

	private void ClearItemList()
	{
		foreach (GameObject item in itemObjects)
		{
			if (item != null)
				Destroy(item);
		}

		itemObjects.Clear();
	}

	private void CreateFurnitureItem(FurnitureData furniture)
	{
		GameObject item = Instantiate(
			storageItemPrefab,
			itemContent
		);

		itemObjects.Add(item);

		Transform itemTransform = item.transform;

		TMP_Text nameText =
			itemTransform.Find("ItemName").GetComponent<TMP_Text>();

		TMP_Text inventoryText =
			itemTransform.Find("InventoryCount").GetComponent<TMP_Text>();

		TMP_Text storageText =
			itemTransform.Find("StorageCount").GetComponent<TMP_Text>();

		Image iconImage =
			itemTransform.Find("ItemIcon").GetComponent<Image>();

		Button depositButton =
			itemTransform.Find("DepositButton").GetComponent<Button>();

		Button withdrawButton =
			itemTransform.Find("WithdrawButton").GetComponent<Button>();

		nameText.text = furniture.furnitureName;
		iconImage.sprite = furniture.icon;
		iconImage.preserveAspect = true;

		depositButton.onClick.RemoveAllListeners();
		withdrawButton.onClick.RemoveAllListeners();

		depositButton.onClick.AddListener(() =>
		{
			StorageManager.Instance.DepositFurniture(
				CurrentContainer,
				furniture,
				1
			);

			RefreshItemList();
		});

		withdrawButton.onClick.AddListener(() =>
		{
			StorageManager.Instance.WithdrawFurniture(
				CurrentContainer,
				furniture,
				1
			);

			RefreshItemList();
		});

		UpdateFurnitureCount(
			furniture,
			inventoryText,
			storageText
		);
	}

	private void CreateMaterialItem(MaterialData material)
	{
		GameObject item = Instantiate(
			storageItemPrefab,
			itemContent
		);

		itemObjects.Add(item);

		Transform itemTransform = item.transform;

		TMP_Text nameText =
			itemTransform.Find("ItemName").GetComponent<TMP_Text>();

		TMP_Text inventoryText =
			itemTransform.Find("InventoryCount").GetComponent<TMP_Text>();

		TMP_Text storageText =
			itemTransform.Find("StorageCount").GetComponent<TMP_Text>();

		Image iconImage =
			itemTransform.Find("ItemIcon").GetComponent<Image>();

		Button depositButton =
			itemTransform.Find("DepositButton").GetComponent<Button>();

		Button withdrawButton =
			itemTransform.Find("WithdrawButton").GetComponent<Button>();

		nameText.text = material.materialName;
		iconImage.sprite = material.icon;
		iconImage.preserveAspect = true;

		depositButton.onClick.RemoveAllListeners();
		withdrawButton.onClick.RemoveAllListeners();

		depositButton.onClick.AddListener(() =>
		{
			StorageManager.Instance.DepositMaterial(
				CurrentContainer,
				material,
				1
			);

			RefreshItemList();
		});

		withdrawButton.onClick.AddListener(() =>
		{
			StorageManager.Instance.WithdrawMaterial(
				CurrentContainer,
				material,
				1
			);

			RefreshItemList();
		});

		UpdateMaterialCount(
			material,
			inventoryText,
			storageText
		);
	}

	private void UpdateFurnitureCount(
		FurnitureData furniture,
		TMP_Text inventoryText,
		TMP_Text storageText)
	{
		StorageManager manager = StorageManager.Instance;

		inventoryText.text =
			"所持：" + manager.GetInventoryFurnitureCount(furniture);

		storageText.text =
			"収納：" + manager.GetFurnitureCount(
				CurrentContainer,
				furniture
			);
	}

	private void UpdateMaterialCount(
		MaterialData material,
		TMP_Text inventoryText,
		TMP_Text storageText)
	{
		StorageManager manager = StorageManager.Instance;

		inventoryText.text =
			"所持：" + manager.GetInventoryMaterialCount(material);

		storageText.text =
			"収納：" + manager.GetMaterialCount(
				CurrentContainer,
				material
			);
	}
}
