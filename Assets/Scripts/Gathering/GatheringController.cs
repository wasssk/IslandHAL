
using UnityEngine;
using UnityEngine.InputSystem;

public class GatheringController : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private MaterialInventoryManager inventoryManager;

	[Header("UI References")]
	[SerializeField] private GameObject gatheringPrompt;

	[Header("Gathering Settings")]
	[SerializeField] private float gatherDistance = 2.5f;

	private GatheringPoint currentTarget;

	private void Update()
	{
		FindGatheringTarget();

		if (Keyboard.current != null &&
			Keyboard.current.eKey.wasPressedThisFrame)
		{
			TryGather();
		}
	}

	private void FindGatheringTarget()
	{
		currentTarget = null;

		GatheringPoint[] points =
			FindObjectsByType<GatheringPoint>(
				FindObjectsSortMode.None
			);

		float closestDistance = gatherDistance;

		foreach (GatheringPoint point in points)
		{
			if (point == null || !point.CanGather)
				continue;

			float distance = Vector3.Distance(
				transform.position,
				point.transform.position
			);

			if (distance < closestDistance)
			{
				closestDistance = distance;
				currentTarget = point;
			}
		}

		if (gatheringPrompt != null)
		{
			gatheringPrompt.SetActive(currentTarget != null);
		}
	}

	private void TryGather()
	{
		if (currentTarget == null)
		{
			Debug.Log("採集できる対象がありません。");
			return;
		}

		currentTarget.Gather(inventoryManager);
	}
}
