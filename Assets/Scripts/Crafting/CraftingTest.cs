
using UnityEngine;
using UnityEngine.InputSystem;

public class CraftingTest : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private CraftingManager craftingManager;

	[Header("Test Recipe")]
	[SerializeField] private CraftingRecipe testRecipe;

	private void Update()
	{
		if (Keyboard.current == null)
			return;

		if (Keyboard.current.cKey.wasPressedThisFrame)
		{
			TryCraft();
		}
	}

	private void TryCraft()
	{
		if (craftingManager == null || testRecipe == null)
		{
			Debug.LogWarning("CraftingManagerまたはRecipeが設定されていません。");
			return;
		}

		craftingManager.Craft(testRecipe);
	}
}
