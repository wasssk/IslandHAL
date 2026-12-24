
using UnityEngine;

[CreateAssetMenu(
	fileName = "ProgressUnlock",
	menuName = "Game/Progress Unlock Data"
)]
public class ProgressUnlockData : ScriptableObject
{
	[Header("基本情報")]
	public string unlockId;
	public string unlockName;

	[TextArea]
	public string description;

	[Header("解放条件")]
	[Min(1)]
	public int requiredProgress = 50;
}
