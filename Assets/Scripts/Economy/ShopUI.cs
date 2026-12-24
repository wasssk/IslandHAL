
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUI : MonoBehaviour
{
	[System.Serializable]
	private class ShopItem
	{
		public FurnitureData data;
		public Button buyButton;
		public TMP_Text priceText;
	}

	[Header("References")]
	[SerializeField] private Transform content;
	[SerializeField] private Button shopItemPrefab;
	[SerializeField] private TMP_Text moneyText;

	[SerializeField] private EconomyManager economyManager;
	[SerializeField] private InventoryManager inventoryManager;


	[Header("進行度管理")]
	[SerializeField]
	private GameProgressManager gameProgressManager;


	[Header("Shop Items")]
	[SerializeField] private List<FurnitureData> furnitureList = new();

	private readonly List<ShopItem> shopItems = new();

	private void Start()
	{
		if (content == null ||
			shopItemPrefab == null ||
			moneyText == null ||
			economyManager == null ||
			inventoryManager == null)
		{
			Debug.LogError("ShopUI references are missing.");
			return;
		}

		CreateShopItems();

		economyManager.OnMoneyChanged += RefreshUI;
		RefreshUI(economyManager.CurrentMoney);
	}

	private void OnDestroy()
	{
		if (economyManager != null)
			economyManager.OnMoneyChanged -= RefreshUI;
	}

	private void CreateShopItems()
	{
		foreach (FurnitureData data in furnitureList)
		{
			if (data == null)
				continue;

			Button button = Instantiate(shopItemPrefab, content);

			TMP_Text[] texts =
				button.GetComponentsInChildren<TMP_Text>(true);

			TMP_Text label = null;
			TMP_Text price = null;

			foreach (TMP_Text text in texts)
			{
				if (text.name == "Label")
					label = text;

				if (text.name == "Price")
					price = text;
			}

			if (label != null)
				label.text = data.furnitureName;

			if (price != null)
				price.text = data.price.ToString();

			Transform iconTransform = button.transform.Find("Icon");

			if (iconTransform != null)
			{
				Image icon = iconTransform.GetComponent<Image>();

				if (icon != null)
				{
					icon.sprite = data.icon;
					icon.enabled = data.icon != null;
				}
			}

			FurnitureData selectedData = data;

			button.onClick.AddListener(() =>
			{
				BuyFurniture(selectedData);
			});

			shopItems.Add(new ShopItem
			{
				data = data,
				buyButton = button,
				priceText = price
			});
		}
	}

	private void BuyFurniture(FurnitureData data)
	{
		if (data == null)
			return;

		if (!economyManager.TrySpend(data.price))
		{
			Debug.Log("Not enough money!");
			return;
		}

		inventoryManager.AddItem(data, 1);

		if (data.progressItemData != null)
		{
			gameProgressManager.AddProgress(data.progressItemData);
		}


		Debug.Log(data.furnitureName + " purchased!");
	}

	private void RefreshUI(int money)
	{
		moneyText.text = "Money: " + money;

		foreach (ShopItem item in shopItems)
		{
			item.buyButton.interactable =
				money >= item.data.price;
		}
	}
}
