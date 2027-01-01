
using System;
using UnityEngine;

public class StorageContainer : MonoBehaviour
{
	[SerializeField]
	private string storageId;

	public string StorageId => storageId;

	private void Awake()
	{
		EnsureStorageId();
	}

	private void EnsureStorageId()
	{
		if (string.IsNullOrEmpty(storageId))
		{
			storageId = Guid.NewGuid().ToString();
		}
	}

	public void SetStorageId(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			Debug.LogError("Storage ID is invalid.");
			return;
		}

		storageId = id;
	}
}
