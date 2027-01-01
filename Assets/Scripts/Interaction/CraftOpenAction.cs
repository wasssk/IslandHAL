
using UnityEngine;

public class CraftOpenAction : InteractionAction
{
	public override void Execute()
	{
		if (CraftingUI.Instance == null)
		{
			Debug.LogError("CraftingUI がシーンに存在しません。");
			return;
		}

		CraftingUI.Instance.OpenCrafting();
	}
}
