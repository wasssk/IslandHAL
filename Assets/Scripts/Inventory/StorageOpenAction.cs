
using UnityEngine;

public class StorageOpenAction : InteractionAction
{
	private StorageContainer storageContainer;

	private void Awake()
	{
		storageContainer = GetComponent<StorageContainer>();
	}

	public override void Execute()
	{
		if (storageContainer == null)
		{
			Debug.LogError("StorageContainer が見つかりません。");
			return;
		}

		if (StorageUI.Instance == null)
		{
			Debug.LogError("StorageUI がシーンに存在しません。");
			return;
		}

		StorageUI.Instance.Open(storageContainer);
	}
}
