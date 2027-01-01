using UnityEngine;

public class FurnitureInteractable : MonoBehaviour
{
	[Header("インタラクション設定")]
	[SerializeField] private string interactionMessage = "E：調べる";

	[Header("実行する処理")]
	[SerializeField] private InteractionAction interactionAction;

	public string InteractionMessage => interactionMessage;

	public void Interact()
	{
		if (interactionAction == null)
		{
			Debug.LogWarning(
				$"{gameObject.name} にInteractionActionが設定されていません。"
			);
			return;
		}

		interactionAction.Execute();
	}
}