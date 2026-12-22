
using UnityEngine;
using UnityEngine.InputSystem;

public class FurnitureUpgradeTest : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private FurnitureUpgradeManager upgradeManager;

	[Header("Test Data")]
	[SerializeField] private FurnitureUpgradeData testUpgradeData;

	private void Update()
	{
		if (Keyboard.current == null)
			return;

		if (Keyboard.current.uKey.wasPressedThisFrame)
		{
			TryUpgrade();
		}
	}

	private void TryUpgrade()
	{
		if (upgradeManager == null || testUpgradeData == null)
		{
			Debug.LogWarning(
				"FurnitureUpgradeManagerまたはUpgradeDataが設定されていません。"
			);
			return;
		}

		upgradeManager.Upgrade(testUpgradeData);
	}
}
