using UnityEngine;

public class BedSaveAction : InteractionAction
{
	public override void Execute()
	{
		if (SaveManager.Instance == null)
		{
			Debug.LogError("SaveManagerが見つかりません。");
			return;
		}

		SaveManager.Instance.SaveGame();

		Debug.Log("Bed save interaction executed.");
	}
}