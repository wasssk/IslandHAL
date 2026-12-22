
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

	[Header("Upgrade Data")]
	[SerializeField] private List<FurnitureUpgradeData> upgradeDataList = new();

	private readonly List<GameObject> upgradeButtons = new();

	private void Start()
	{
		if (upgradePanel != null)
			upgradePanel.SetActive(false);

		RefreshUpgradeList();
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
		foreach (GameObject button in upgradeButtons)
		{
			if (button != null)
				Destroy(button);
		}

		upgradeButtons.Clear();

		foreach (FurnitureUpgradeData data in upgradeDataList)
		{
			if (data == null)
				continue;

			GameObject buttonObject = Instantiate(
				upgradeButtonPrefab,
				upgradeContent
			);

			upgradeButtons.Add(buttonObject);

			SetupUpgradeButton(buttonObject, data);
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
	}

	private void UpdateRequirementsText(
		TMP_Text text,
		FurnitureUpgradeData data)
	{
		string result = "";

		result += "お金：" + data.moneyCost + "\n";

		foreach (MaterialRequirement requirement
				 in data.materialRequirements)
		{
			int currentCount =
				materialInventory.GetCount(requirement.material);

			result += requirement.material.materialName
				+ "："
				+ requirement.amount
				+ "個（所持："
				+ currentCount
				+ "個）\n";
		}

		text.text = result;
	}
}
