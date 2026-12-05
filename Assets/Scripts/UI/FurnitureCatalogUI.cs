
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class FurnitureCatalogUI : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private Transform content;
	[SerializeField] private Button furnitureButtonPrefab;
	[SerializeField] private PlacementSystem placementSystem;

	[Header("Furniture List")]
	[SerializeField]
	private List<FurnitureData> furnitureList =
		new List<FurnitureData>();

	private void Start()
	{
		CreateButtons();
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

			TMP_Text label =
				button.GetComponentInChildren<TMP_Text>();

			if (label != null)
				label.text = data.furnitureName;

			Image icon =
				button.transform.Find("Icon")?.GetComponent<Image>();

			if (icon != null)
			{
				icon.sprite = data.icon;
				icon.enabled = data.icon != null;
			}

			button.onClick.AddListener(() =>
			{
				SelectFurniture(data);
			});
		}
	}

	private void SelectFurniture(FurnitureData data)
	{
		if (placementSystem == null)
			return;

		placementSystem.BeginPlacement(data);
	}
}
