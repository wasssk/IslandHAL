
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FurnitureUpgradeUI : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private FurnitureUpgradeManager upgradeManager;
	[SerializeField] private EconomyManager economyManager;
	[SerializeField] private MaterialInventoryManager materialInventory;

	[Header("UI References")]
	[SerializeField] private GameObject upgradePanel;
	[SerializeField] private Transform upgradeContent;
	[SerializeField] private GameObject upgradeButtonPrefab;


	private readonly List<GameObject> upgradeButtons = new();

	private void Start()
	{
		if (upgradePanel != null)
			upgradePanel.SetActive(false);

		economyManager.OnMoneyChanged += HandleMoneyChanged;
		materialInventory.OnMaterialInventoryChanged += RefreshUpgradeList;


		RefreshUpgradeList();
	}


	private void OnDestroy()
	{
		if (economyManager != null)
			economyManager.OnMoneyChanged -= HandleMoneyChanged;

		if (materialInventory != null)
			materialInventory.OnMaterialInventoryChanged -= RefreshUpgradeList;
	}

	public void OpenUpgrade()
	{
		upgradePanel.SetActive(true);
		RefreshUpgradeList();
	}

	public void CloseUpgrade()
	{
		upgradePanel.SetActive(false);
	}


	public void RefreshUpgradeList()
	{
		if (upgradeManager == null ||
			upgradeManager.UpgradeDatabase == null)
		{
			Debug.LogWarning("UpgradeManagerまたはUpgradeDatabaseが設定されていません。");
			return;
		}

		foreach (GameObject button in upgradeButtons)
		{
			Destroy(button);
		}

		upgradeButtons.Clear();

		HashSet<FurnitureData> registeredFurniture =
			new HashSet<FurnitureData>();

		foreach (FurnitureUpgradeData data in upgradeManager.UpgradeDatabase)
		{
			if (data == null || data.targetFurniture == null)
				continue;

			FurnitureData furniture = data.targetFurniture;

			// 同じ家具は一度だけ表示する
			if (!registeredFurniture.Add(furniture))
				continue;

			FurnitureUpgradeData nextUpgrade =
				upgradeManager.GetNextUpgrade(furniture);

			if (nextUpgrade == null)
				continue;

			GameObject buttonObject =
				Instantiate(upgradeButtonPrefab, upgradeContent);

			upgradeButtons.Add(buttonObject);

			SetupUpgradeButton(buttonObject, nextUpgrade);
		}
	}


	private void SetupUpgradeButton(
		GameObject buttonObject,
		FurnitureUpgradeData data)
	{
		Transform iconTransform =
			buttonObject.transform.Find("FurnitureIcon");

		Transform nameTransform =
			buttonObject.transform.Find("FurnitureName");

		Transform levelTransform =
			buttonObject.transform.Find("LevelText");

		Transform requirementsTransform =
			buttonObject.transform.Find("RequirementsText");

		Transform actionTransform =
			buttonObject.transform.Find("UpgradeActionButton");

		Image iconImage = iconTransform.GetComponent<Image>();
		TMP_Text nameText = nameTransform.GetComponent<TMP_Text>();
		TMP_Text levelText = levelTransform.GetComponent<TMP_Text>();
		TMP_Text requirementsText =
			requirementsTransform.GetComponent<TMP_Text>();

		Button actionButton =
			actionTransform.GetComponent<Button>();

		FurnitureData furniture = data.targetFurniture;

		iconImage.sprite = furniture.icon;
		iconImage.preserveAspect = true;

		nameText.text = furniture.furnitureName;

		int currentLevel = upgradeManager.GetLevel(furniture);

		levelText.text =
			"Lv." + currentLevel + " → Lv." + data.toLevel;

		UpdateRequirementsText(requirementsText, data);

		actionButton.onClick.RemoveAllListeners();

		actionButton.onClick.AddListener(() =>
		{
			if (upgradeManager.Upgrade(data))
			{
				RefreshUpgradeList();
			}
		});

		actionButton.interactable =
			upgradeManager.CanUpgrade(data);

		TMP_Text buttonText =
			actionButton.GetComponentInChildren<TMP_Text>();

		if (buttonText != null)
		{
			buttonText.text = GetUpgradeButtonStatus(data);
		}

		if (actionButton.targetGraphic is UnityEngine.UI.Image buttonImage)
		{
			bool canUpgrade = upgradeManager.CanUpgrade(data);

			buttonImage.color = canUpgrade
				? new Color(0.25f, 0.65f, 0.35f)
				: new Color(0.45f, 0.45f, 0.45f);
		}
	}



	private void UpdateRequirementsText(
		TMP_Text requirementsText,
		FurnitureUpgradeData data)
	{
		System.Text.StringBuilder builder =
			new System.Text.StringBuilder();

		// 所持金
		int currentMoney = economyManager.CurrentMoney;
		bool enoughMoney = currentMoney >= data.moneyCost;

		string moneyColor = enoughMoney ? "#66DD88" : "#FF6666";

		builder.AppendLine(
			$"<color={moneyColor}>お金：{data.moneyCost}（所持：{currentMoney}）</color>");

		// 必要素材
		if (data.materialRequirements != null)
		{
			foreach (MaterialRequirement requirement
					 in data.materialRequirements)
			{
				if (requirement.material == null)
					continue;

				int currentAmount =
					materialInventory.GetCount(requirement.material);

				bool enough =
					currentAmount >= requirement.amount;

				string color = enough ? "#66DD88" : "#FF6666";

				builder.AppendLine(
					$"<color={color}>{requirement.material.materialName}：" +
					$"{requirement.amount}（所持：{currentAmount}）</color>");
			}
		}

		requirementsText.text = builder.ToString();
	}


	private void HandleMoneyChanged(int currentMoney)
	{
		RefreshUpgradeList();
	}


	private string GetUpgradeButtonStatus(FurnitureUpgradeData data)
	{
		if (data == null)
			return "アップグレード不可";

		bool enoughMoney =
			economyManager != null &&
			economyManager.HasEnoughMoney(data.moneyCost);

		bool enoughMaterials = true;

		if (materialInventory == null)
			enoughMaterials = false;
		else if (data.materialRequirements != null)
		{
			foreach (MaterialRequirement requirement
					 in data.materialRequirements)
			{
				if (requirement.material == null ||
					!materialInventory.HasMaterial(
						requirement.material,
						requirement.amount))
				{
					enoughMaterials = false;
					break;
				}
			}
		}

		if (enoughMoney && enoughMaterials)
			return "アップグレード";

		if (!enoughMoney && !enoughMaterials)
			return "資源不足";

		if (!enoughMoney)
			return "お金不足";

		return "素材不足";
	}


}
