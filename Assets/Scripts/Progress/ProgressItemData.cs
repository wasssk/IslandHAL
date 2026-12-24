
using UnityEngine;

[CreateAssetMenu(
	fileName = "ProgressItem",
	menuName = "Game/Progress Item Data"
)]
public class ProgressItemData : ScriptableObject
{
	[Header("基本情報")]
	public string itemName;
	public string progressId;

	[Header("充実度")]
	[Min(0)]
	public int progressPoint = 1;
}
