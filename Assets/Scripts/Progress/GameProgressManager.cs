
using System;
using UnityEngine;

public class GameProgressManager : MonoBehaviour
{
	public static GameProgressManager Instance { get; private set; }

	[Header("充実度データ")]
	[SerializeField]
	private ProgressItemData[] progressItemDatabase;

	[Header("現在の充実度")]
	[SerializeField]
	private int currentProgress;


	[Header("解放データ")]
	[SerializeField]
	private ProgressUnlockData[] unlockDatabase;

	[SerializeField]
	private int currentUnlockIndex;

	public event Action<ProgressUnlockData> OnUnlock;




	public int CurrentProgress => currentProgress;

	public event Action<int> OnProgressChanged;



	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
		DontDestroyOnLoad(gameObject);
	}


	/// <summary>
	/// progressIdに対応するアイテムのポイントを加算する
	/// </summary>
	public void AddProgress(string progressId)
	{
		if (string.IsNullOrEmpty(progressId))
		{
			Debug.LogWarning("Progress IDが指定されていません。");
			return;
		}

		ProgressItemData itemData = Array.Find(
			progressItemDatabase,
			item => item != null && item.progressId == progressId
		);

		if (itemData == null)
		{
			Debug.LogWarning(
				$"ProgressItemDataが見つかりません: {progressId}"
			);
			return;
		}

		AddProgress(itemData);
	}

	/// <summary>
	/// 指定されたアイテムのポイントを加算する
	/// </summary>

	public void AddProgress(ProgressItemData itemData)
	{
		if (itemData == null)
		{
			Debug.LogWarning("ProgressItemDataが指定されていません。");
			return;
		}

		if (itemData.progressPoint <= 0)
		{
			return;
		}

		currentProgress += itemData.progressPoint;

		Debug.Log(
			$"{itemData.itemName} のポイントを加算しました。" +
			$" +{itemData.progressPoint} / 現在の充実度: {currentProgress}"
		);

		// 解放条件を確認
		CheckUnlocks();

		OnProgressChanged?.Invoke(currentProgress);
	}



	private void CheckUnlocks()
	{
		while (unlockDatabase != null &&
			   currentUnlockIndex < unlockDatabase.Length)
		{
			ProgressUnlockData unlockData =
				unlockDatabase[currentUnlockIndex];

			if (unlockData == null)
			{
				Debug.LogWarning("解放データが設定されていません。");
				break;
			}

			if (unlockData.requiredProgress <= 0)
			{
				Debug.LogWarning(
					$"{unlockData.unlockName} の必要ポイントが不正です。"
				);
				break;
			}

			// 必要ポイントに達していなければ終了
			if (currentProgress < unlockData.requiredProgress)
			{
				break;
			}

			// 必要ポイントを消費して超過分を繰り越す
			currentProgress -= unlockData.requiredProgress;

			Debug.Log(
				$"新しい要素が解放されました: {unlockData.unlockName}"
			);

			OnUnlock?.Invoke(unlockData);

			currentUnlockIndex++;
		}
	}


	public int GetCurrentUnlockIndex()
	{
		return currentUnlockIndex;
	}

	public void LoadProgressData(int progress, int unlockIndex)
	{
		currentProgress = Mathf.Max(0, progress);

		currentUnlockIndex = Mathf.Clamp(
			unlockIndex,
			0,
			unlockDatabase != null ? unlockDatabase.Length : 0
		);

		OnProgressChanged?.Invoke(currentProgress);

		Debug.Log(
			$"ゲーム進行をロードしました。" +
			$" 充実度: {currentProgress}, " +
			$"次の解放番号: {currentUnlockIndex}"
		);
	}

	public bool IsUnlocked(string unlockId)
	{
		if (string.IsNullOrEmpty(unlockId))
			return false;

		if (unlockDatabase == null)
			return false;

		// currentUnlockIndexより前の項目は解放済み
		for (int i = 0; i < currentUnlockIndex; i++)
		{
			if (i >= unlockDatabase.Length)
				break;

			ProgressUnlockData unlockData = unlockDatabase[i];

			if (unlockData != null && unlockData.unlockId == unlockId)
			{
				return true;
			}
		}

		return false;
	}

}
