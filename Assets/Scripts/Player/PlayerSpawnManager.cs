
using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
	private void Start()
	{
		string spawnPointId = SceneTransitionData.GetSpawnPoint();

		if (string.IsNullOrEmpty(spawnPointId))
		{
			return;
		}

		PlayerSpawnPoint[] spawnPoints =
			FindObjectsByType<PlayerSpawnPoint>(
				FindObjectsSortMode.None
			);

		foreach (PlayerSpawnPoint spawnPoint in spawnPoints)
		{
			if (spawnPoint.SpawnPointId != spawnPointId)
			{
				continue;
			}

			GameObject player = GameObject.FindGameObjectWithTag("Player");

			if (player != null)
			{
				CharacterController controller =
					player.GetComponent<CharacterController>();

				if (controller != null)
				{
					controller.enabled = false;
				}

				player.transform.SetPositionAndRotation(
					spawnPoint.transform.position,
					spawnPoint.transform.rotation
				);

				if (controller != null)
				{
					controller.enabled = true;
				}
			}

			break;
		}

		SceneTransitionData.Clear();
	}
}
