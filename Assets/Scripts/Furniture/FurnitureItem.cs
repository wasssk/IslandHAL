
using UnityEngine;

public class FurnitureItem : MonoBehaviour
{
    public FurnitureData Data { get; private set; }

	public BoxCollider PlacementCollider { get; private set; }

	[Header("Upgrade Visuals")]
	[SerializeField] private GameObject[] upgradeVisuals;

	public void ApplyUpgradeVisual(int level)
	{
		if (upgradeVisuals == null || upgradeVisuals.Length == 0)
			return;

		// レベル1はインデックス0
		int index = Mathf.Clamp(level - 1, 0, upgradeVisuals.Length - 1);

		for (int i = 0; i < upgradeVisuals.Length; i++)
		{
			if (upgradeVisuals[i] != null)
			{
				upgradeVisuals[i].SetActive(i == index);
			}
		}
	}
	private void Awake()
	{
		PlacementCollider = GetComponent<BoxCollider>();
	}

    public void Initialize(FurnitureData data)
    {
        Data = data;
    }
}
