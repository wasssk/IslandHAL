
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class AreaTransition : MonoBehaviour
{
	[Header("移動先")]
	[SerializeField] private string targetSceneName;
	[SerializeField] private string targetSpawnPointId;

	[Header("操作設定")]
	[SerializeField] private string interactionMessage = "E：移動する";

	[Header("解放条件")]
	[SerializeField] private string requiredUnlockId;

	private bool playerInRange;
	private bool isTransitioning;

	private void Update()
	{
		if (!playerInRange || isTransitioning)
			return;

		GameProgressManager progressManager = GameProgressManager.Instance;

		if (progressManager == null)
			return;

		// 解放されていない場合は移動できない
		if (!progressManager.IsUnlocked(requiredUnlockId))
			return;
		Debug.Log("check");

		if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
		{
			Transition();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}

		playerInRange = true;
		Debug.Log(interactionMessage);
	}

	private void OnTriggerExit(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}

		playerInRange = false;
	}

	private void Transition()
	{
		if (string.IsNullOrEmpty(targetSceneName))
		{
			Debug.LogWarning("移動先のシーンが設定されていません。");
			return;
		}

		isTransitioning = true;

		SceneTransitionData.SetSpawnPoint(targetSpawnPointId);

		SceneManager.LoadScene(targetSceneName);
	}
}
