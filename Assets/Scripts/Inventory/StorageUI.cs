
using UnityEngine;

public class StorageUI : MonoBehaviour
{
	public static StorageUI Instance { get; private set; }

	[SerializeField]
	private GameObject storagePanel;

	public StorageContainer CurrentContainer { get; private set; }

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;

		if (storagePanel != null)
			storagePanel.SetActive(false);
	}

	public void Open(StorageContainer container)
	{
		if (container == null)
			return;

		CurrentContainer = container;

		if (storagePanel != null)
			storagePanel.SetActive(true);
	}

	public void Close()
	{
		if (storagePanel != null)
			storagePanel.SetActive(false);

		CurrentContainer = null;
	}
}
