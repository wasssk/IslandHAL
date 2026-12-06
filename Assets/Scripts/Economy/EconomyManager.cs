
using System;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
	[Header("Initial Money")]
	[SerializeField, Min(0)]
	private int initialMoney = 1000;

	private int currentMoney;

	public int CurrentMoney => currentMoney;

	public event Action<int> OnMoneyChanged;

	private void Awake()
	{
		currentMoney = initialMoney;
		OnMoneyChanged?.Invoke(currentMoney);
	}

	public bool HasEnoughMoney(int amount)
	{
		return amount >= 0 && currentMoney >= amount;
	}

	public bool TrySpend(int amount)
	{
		if (amount < 0 || !HasEnoughMoney(amount))
		{
			return false;
		}

		currentMoney -= amount;
		OnMoneyChanged?.Invoke(currentMoney);

		return true;
	}

	public void AddMoney(int amount)
	{
		if (amount <= 0)
			return;

		currentMoney += amount;
		OnMoneyChanged?.Invoke(currentMoney);
	}

	public void SetMoney(int amount)
	{
		currentMoney = Mathf.Max(0, amount);
		OnMoneyChanged?.Invoke(currentMoney);
	}
}
