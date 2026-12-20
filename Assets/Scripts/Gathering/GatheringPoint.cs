using System.Collections;
using UnityEngine;

public class GatheringPoint : MonoBehaviour
{
	[Header("Gathering Settings")]
	[SerializeField] private MaterialData material;
	[SerializeField] private int amountPerGather = 3;
	[SerializeField] private int remainingGatherCount = 3;

	[Header("Respawn Settings")]
	[SerializeField] private float respawnTime = 60f;

	private int maxGatherCount;
	private bool isRespawning;

	private Renderer[] renderers;
	private Collider[] colliders;

	public MaterialData Material => material;
	public int AmountPerGather => amountPerGather;
	public bool CanGather => remainingGatherCount > 0 && !isRespawning;

	private void Awake()
	{
		maxGatherCount = remainingGatherCount;

		renderers = GetComponentsInChildren<Renderer>(true);
		colliders = GetComponentsInChildren<Collider>(true);
	}

	public void Gather(MaterialInventoryManager inventory)
	{
		if (!CanGather || inventory == null || material == null)
			return;

		inventory.AddMaterial(material, amountPerGather);

		remainingGatherCount--;

		Debug.Log(material.materialName + "を" + amountPerGather + "個採集しました。");

		if (remainingGatherCount <= 0)
		{
			StartCoroutine(RespawnRoutine());
		}
	}

	private IEnumerator RespawnRoutine()
	{
		isRespawning = true;

		// 見た目と当たり判定を一時的に無効化
		foreach (Renderer r in renderers)
		{
			r.enabled = false;
		}

		foreach (Collider c in colliders)
		{
			c.enabled = false;
		}

		Debug.Log(material.materialName + "の採集対象が消えました。");

		// 指定時間待機
		yield return new WaitForSeconds(respawnTime);

		// 採集回数を初期値に戻す
		remainingGatherCount = maxGatherCount;

		// 見た目と当たり判定を復元
		foreach (Renderer r in renderers)
		{
			r.enabled = true;
		}

		foreach (Collider c in colliders)
		{
			c.enabled = true;
		}

		isRespawning = false;

		Debug.Log(material.materialName + "の採集対象が復活しました！");
	}
}