
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FurnitureEditSystem : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private Camera targetCamera;
	[SerializeField] private Material ghostMaterial;
	[SerializeField] private PlacementSystem placementSystem;
	[SerializeField] private InventoryManager inventoryManager;

	[Header("Layers")]
	[SerializeField] private LayerMask furnitureMask;
	[SerializeField] private LayerMask surfaceMask;

	[Header("Settings")]
	[SerializeField] private float gridSize = 0.5f;
	[SerializeField] private float rayDistance = 100f;


	public bool IsEditing => selectedFurniture != null;

	private FurnitureItem selectedFurniture;
	private GameObject ghostObject;
	private BoxCollider ghostCollider;
	private Renderer[] ghostRenderers;

	private Vector3 originalPosition;
	private Quaternion originalRotation;

	private float currentRotation;
	private bool canPlace;

	private MaterialPropertyBlock propertyBlock;

	private static readonly int BaseColorId =
		Shader.PropertyToID("_BaseColor");

	private static readonly int ColorId =
		Shader.PropertyToID("_Color");

	private void Awake()
	{
		if (targetCamera == null)
			targetCamera = Camera.main;

		propertyBlock = new MaterialPropertyBlock();
	}

	private void Update()
	{
		if (placementSystem != null &&
			(placementSystem.IsPlacing || placementSystem.WasPlacementConfirmedThisFrame))
			return;

		if (Mouse.current == null ||
			Keyboard.current == null)
			return;

		if (selectedFurniture == null)
		{
			HandleSelection();
		}
		else
		{
			HandleEditing();
		}
	}

	private void HandleSelection()
	{
		if (EventSystem.current != null &&
			EventSystem.current.IsPointerOverGameObject())
			return;

		if (!Mouse.current.leftButton.wasPressedThisFrame)
			return;


		Ray ray = targetCamera.ScreenPointToRay(
			Mouse.current.position.ReadValue()
		);

		if (!Physics.Raycast(
			ray,
			out RaycastHit hit,
			rayDistance,
			furnitureMask))
			return;

		FurnitureItem item =
			hit.collider.GetComponentInParent<FurnitureItem>();

		if (item != null)
			BeginEditing(item);
	}

	private void BeginEditing(FurnitureItem item)
	{
		selectedFurniture = item;

		originalPosition = item.transform.position;
		originalRotation = item.transform.rotation;

		currentRotation = item.transform.eulerAngles.y;

		ghostObject = Instantiate(item.gameObject);

		ghostObject.name = "Furniture_EditPreview";

		// Disable all colliders on the preview.
		foreach (Collider col in
			ghostObject.GetComponentsInChildren<Collider>())
		{
			col.enabled = false;
		}

		ghostCollider =
			ghostObject.GetComponent<BoxCollider>();

		ghostRenderers =
			ghostObject.GetComponentsInChildren<Renderer>();

		foreach (Renderer renderer in ghostRenderers)
			renderer.sharedMaterial = ghostMaterial;

		selectedFurniture.gameObject.SetActive(false);
	}

	private void HandleEditing()
	{
		if (Keyboard.current.escapeKey.wasPressedThisFrame)
		{
			CancelEditing();
			return;
		}

		if (Keyboard.current.deleteKey.wasPressedThisFrame)
		{
			if (inventoryManager != null &&	selectedFurniture.Data != null)
			{
				inventoryManager.AddItem(
					selectedFurniture.Data,
					1
				);
			}
			Destroy(selectedFurniture.gameObject);
			ClearEditing();
			return;
		}

		if (Keyboard.current.rKey.wasPressedThisFrame)
			currentRotation += 90f;

		UpdatePreview();

		if (EventSystem.current != null &&
			EventSystem.current.IsPointerOverGameObject())
			return;

		if (Mouse.current.leftButton.wasPressedThisFrame &&
			canPlace)
		{

			ConfirmEditing();
		}
	}

	private void UpdatePreview()
	{
		Ray ray = targetCamera.ScreenPointToRay(
			Mouse.current.position.ReadValue()
		);

		bool hitSurface = Physics.Raycast(
			ray,
			out RaycastHit hit,
			rayDistance,
			surfaceMask
		);

		if (!hitSurface)
		{
			canPlace = false;
			UpdatePreviewColor();
			return;
		}

		Vector3 position = hit.point;

		if (gridSize > 0f)
		{
			position.x =
				Mathf.Round(position.x / gridSize) * gridSize;

			position.z =
				Mathf.Round(position.z / gridSize) * gridSize;
		}

		ghostObject.transform.position = position;

		ghostObject.transform.rotation =
			Quaternion.Euler(0f, currentRotation, 0f);

		canPlace = IsPlacementValid();

		UpdatePreviewColor();
	}

	private bool IsPlacementValid()
	{
		Vector3 center =
			ghostCollider.transform.TransformPoint(
				ghostCollider.center
			);

		Vector3 scale =
			ghostCollider.transform.lossyScale;

		Vector3 halfExtents = Vector3.Scale(
			ghostCollider.size * 0.5f,
			new Vector3(
				Mathf.Abs(scale.x),
				Mathf.Abs(scale.y),
				Mathf.Abs(scale.z)
			)
		);

		halfExtents -= Vector3.one * 0.02f;

		Collider[] overlaps = Physics.OverlapBox(
			center,
			halfExtents,
			ghostObject.transform.rotation,
			furnitureMask,
			QueryTriggerInteraction.Ignore
		);

		return overlaps.Length == 0;
	}

	private void UpdatePreviewColor()
	{
		Color color = canPlace
			? new Color(0.2f, 1f, 0.3f, 0.5f)
			: new Color(1f, 0.2f, 0.2f, 0.5f);

		foreach (Renderer renderer in ghostRenderers)
		{
			renderer.GetPropertyBlock(propertyBlock);

			propertyBlock.SetColor(BaseColorId, color);
			propertyBlock.SetColor(ColorId, color);

			renderer.SetPropertyBlock(propertyBlock);
		}
	}

	private void ConfirmEditing()
	{
		selectedFurniture.transform.position =
			ghostObject.transform.position;

		selectedFurniture.transform.rotation =
			ghostObject.transform.rotation;

		selectedFurniture.gameObject.SetActive(true);

		ClearEditing();
	}

	private void CancelEditing()
	{
		selectedFurniture.transform.position =
			originalPosition;

		selectedFurniture.transform.rotation =
			originalRotation;

		selectedFurniture.gameObject.SetActive(true);

		ClearEditing();
	}

	private void ClearEditing()
	{
		if (ghostObject != null)
			Destroy(ghostObject);

		ghostObject = null;
		ghostCollider = null;
		ghostRenderers = null;
		selectedFurniture = null;
		canPlace = false;
	}
}
