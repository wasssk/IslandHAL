
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingUI : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private CraftingManager craftingManager;
	[SerializeField] private MaterialInventoryManager materialInventory;
	[SerializeField] private InventoryManager furnitureInventory;
	[SerializeField] private PlayerController playerController;

	[Header("UI References")]
	[SerializeField] private GameObject craftingPanel;
	[SerializeField] private Transform recipeContent;
	[SerializeField] private GameObject recipeButtonPrefab;

	[Header("Recipes")]
	[SerializeField] private List<CraftingRecipe> recipes = new List<CraftingRecipe>();

	private readonly List<GameObject> recipeButtons = new List<GameObject>();

	public static CraftingUI Instance { get; private set; }

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
	}


	private void Start()
	{
		if (craftingPanel != null)
			craftingPanel.SetActive(false);

		materialInventory.OnMaterialInventoryChanged += RefreshRecipeList;

		RefreshRecipeList();
	}
	private void OnDestroy()
	{
		if (materialInventory != null)
		{
			materialInventory.OnMaterialInventoryChanged -= RefreshRecipeList;
		}
		if (Instance == this)
		{
			Instance = null;
		}
	}


	public void OpenCrafting()
	{
		craftingPanel.SetActive(true);
		if (playerController != null)
			playerController.CanMove = false;
		RefreshRecipeList();
	}

	public void CloseCrafting()
	{
		craftingPanel.SetActive(false);

		if (playerController != null)
			playerController.CanMove = true;
	}

	public void RefreshRecipeList()
	{
		foreach (GameObject button in recipeButtons)
		{
			Destroy(button);
		}

		recipeButtons.Clear();

		foreach (CraftingRecipe recipe in recipes)
		{
			if (recipe == null)
				continue;

			GameObject buttonObject = Instantiate(
				recipeButtonPrefab,
				recipeContent
			);

			recipeButtons.Add(buttonObject);

			SetupRecipeButton(buttonObject, recipe);
		}
	}

	private void SetupRecipeButton(
		GameObject buttonObject,
		CraftingRecipe recipe)
	{
		Transform furnitureName =
			buttonObject.transform.Find("FurnitureName");

		Transform requirementsText =
			buttonObject.transform.Find("RequirementsText");

		Transform craftButtonTransform =
			buttonObject.transform.Find("CraftButton");

		TMP_Text nameText =
			furnitureName.GetComponent<TMP_Text>();

		Transform furnitureIcon =
buttonObject.transform.Find("FurnitureIcon");

		Image iconImage =
			furnitureIcon.GetComponent<Image>();

		iconImage.sprite = recipe.resultFurniture.icon;
		iconImage.preserveAspect = true;

		TMP_Text requirementText =
			requirementsText.GetComponent<TMP_Text>();

		Button craftButton =
			craftButtonTransform.GetComponent<Button>();

		nameText.text = recipe.resultFurniture.furnitureName;

		UpdateRequirementsText(requirementText, recipe);

		craftButton.onClick.RemoveAllListeners();

		craftButton.onClick.AddListener(() =>
		{
			if (craftingManager.Craft(recipe))
			{
				RefreshRecipeList();
			}
		});

		craftButton.interactable =
			craftingManager.CanCraft(recipe);
	}

	private void UpdateRequirementsText(
		TMP_Text text,
		CraftingRecipe recipe)
	{
		string result = "";

		foreach (MaterialRequirement requirement in recipe.requirements)
		{
			int currentCount =
				materialInventory.GetCount(requirement.material);

			result += requirement.material.materialName
				+ " "
				+ requirement.amount
				+ "個（所持："
				+ currentCount
				+ "個）\n";
		}

		text.text = result;
	}
}
