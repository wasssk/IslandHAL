
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionController : MonoBehaviour
{
	[Header("インタラクション設定")]
	[SerializeField] private float interactionRange = 2.5f;
	[SerializeField] private LayerMask interactableLayer;

	private FurnitureInteractable currentTarget;

	private void Update()
	{
		FindNearestTarget();

		if (Keyboard.current != null &&
			Keyboard.current.eKey.wasPressedThisFrame)
		{
			Interact();
		}
	}

	private void FindNearestTarget()
	{
		currentTarget = null;

		Collider[] colliders = Physics.OverlapSphere(
			transform.position,
			interactionRange,
			interactableLayer
		);

		float nearestDistance = float.MaxValue;

		foreach (Collider col in colliders)
		{
			FurnitureInteractable interactable =
				col.GetComponentInParent<FurnitureInteractable>();

			if (interactable == null)
			{
				continue;
			}

			Vector3 closestPoint =
				col.ClosestPoint(transform.position);

			float distance = Vector3.Distance(
				transform.position,
				closestPoint
			);

			if (distance < nearestDistance)
			{
				nearestDistance = distance;
				currentTarget = interactable;
			}
		}
	}

	private void Interact()
	{
		if (currentTarget == null)
		{
			return;
		}

		currentTarget.Interact();
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(transform.position, interactionRange);
	}
}
