
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlacementSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Material ghostMaterial;
	[SerializeField] private FurnitureEditSystem editSystem;
	[SerializeField] private InventoryManager inventoryManager;

	[Header("Layers")]
    [SerializeField] private LayerMask surfaceMask;
    [SerializeField] private LayerMask furnitureMask;

    [Header("Placement")]
    [SerializeField] private float gridSize = 0.5f;
    [SerializeField] private float rayDistance = 100f;


	public bool IsPlacing => ghostObject != null;

	private int lastPlacementFrame = -1;
	public bool WasPlacementConfirmedThisFrame =>
		lastPlacementFrame == Time.frameCount;

	private GameObject ghostObject;
    private FurnitureData currentData;
    private BoxCollider ghostCollider;
    private Renderer[] ghostRenderers;

    private bool canPlace;
    private bool hasSurface;
    private float currentRotation;

    private readonly Color validColor =
        new Color(0.2f, 1f, 0.3f, 0.5f);

    private readonly Color invalidColor =
        new Color(1f, 0.2f, 0.2f, 0.5f);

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
        if (ghostObject == null)
            return;

        HandleInput();

		if (ghostObject == null)
			return;
		UpdatePreview();
    }

    public void BeginPlacement(FurnitureData data)
    {
		if (editSystem != null && editSystem.IsEditing)
			return;

		if (data == null || data.prefab == null)
        {
            Debug.LogWarning("Furniture data or prefab is missing.");
            return;
        }

        CancelPlacement();

        currentData = data;
        currentRotation = 0f;

        ghostObject = Instantiate(data.prefab);
        ghostObject.name = data.furnitureName + "_Preview";

        ghostCollider = ghostObject.GetComponent<BoxCollider>();

        if (ghostCollider == null)
        {
            Debug.LogError(
                "Furniture prefab needs a BoxCollider on its root."
            );

            Destroy(ghostObject);
            ghostObject = null;
            currentData = null;
            return;
        }

        // Preview must not block placement checks.
        Collider[] colliders =
            ghostObject.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
            col.enabled = false;

        ghostRenderers =
            ghostObject.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in ghostRenderers)
        {
            renderer.sharedMaterial = ghostMaterial;
        }

        ghostObject.SetActive(true);
    }

    private void HandleInput()
    {
        if (Keyboard.current == null ||
            Mouse.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CancelPlacement();
            return;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            currentRotation += 90f;
            ghostObject.transform.rotation =
                Quaternion.Euler(0f, currentRotation, 0f);
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
		{
			if (EventSystem.current != null &&
				EventSystem.current.IsPointerOverGameObject())
				return;

			if (canPlace)
                ConfirmPlacement();
        }
    }

    private void UpdatePreview()
    {
        if (targetCamera == null)
            return;

        Ray ray = targetCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        hasSurface = Physics.Raycast(
            ray,
            out RaycastHit hit,
            rayDistance,
            surfaceMask
        );

        if (!hasSurface)
        {
            canPlace = false;
            UpdateGhostColor();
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

        UpdateGhostColor();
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

        // A small margin avoids treating touching surfaces as overlap.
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

    private void UpdateGhostColor()
    {
        Color color = canPlace
            ? validColor
            : invalidColor;

        foreach (Renderer renderer in ghostRenderers)
        {
            renderer.GetPropertyBlock(propertyBlock);

            propertyBlock.SetColor(BaseColorId, color);
            propertyBlock.SetColor(ColorId, color);

            renderer.SetPropertyBlock(propertyBlock);
        }
    }

    private void ConfirmPlacement()
	{
		if (inventoryManager == null)
		{
			Debug.LogError("InventoryManager is not assigned.");
			return;
		}

		if (!inventoryManager.TryConsume(currentData))
		{
			Debug.Log("Not enough furniture in inventory.");
			CancelPlacement();
			return;
		}

		GameObject placedObject = Instantiate(
            currentData.prefab,
            ghostObject.transform.position,
            ghostObject.transform.rotation
        );

		lastPlacementFrame = Time.frameCount;



		FurnitureItem item =
            placedObject.GetComponent<FurnitureItem>();

        if (item == null)
            item = placedObject.AddComponent<FurnitureItem>();

        item.Initialize(currentData);

        SetLayerRecursively(
            placedObject,
            LayerMask.NameToLayer("Furniture")
        );


		if (inventoryManager.GetCount(currentData) <= 0)
		{
			CancelPlacement();
		}
	}

    private void SetLayerRecursively(
        GameObject obj,
        int layer
    )
    {
        obj.layer = layer;

        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, layer);
    }

    public void CancelPlacement()
    {
        if (ghostObject != null)
            Destroy(ghostObject);

        ghostObject = null;
        ghostCollider = null;
        ghostRenderers = null;
        currentData = null;
        canPlace = false;
    }
}
