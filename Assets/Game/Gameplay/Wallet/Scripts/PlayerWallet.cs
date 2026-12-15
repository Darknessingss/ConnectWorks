using System.Collections.Generic;
using Сurrency;
using UnityEngine;

[DefaultExecutionOrder(-300)]
public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private GoldNotification reward;
    private Dictionary<CurrencyType, CurrencyBalance> _currencyHolders;

    private void OnEnable()
    {
        if (_currencyHolders == null) InitCurrencyHolders();
        WalletService.Init(this);
    }

    private void InitCurrencyHolders()
    {
        const int resetVersion = 2;
        if (PlayerPrefs.GetInt("ArenaGoldReset") < resetVersion)
        {
            PlayerPrefs.SetInt("Gold", 0);
            PlayerPrefs.SetInt("ArenaGoldReset", resetVersion);
            PlayerPrefs.Save();
        }

        _currencyHolders = new Dictionary<CurrencyType, CurrencyBalance>();
        
        _currencyHolders.Add(
            CurrencyType.Gold, 
            new CurrencyBalance(PlayerPrefs.GetInt("Gold",0))
            );
        
        _currencyHolders.Add(
            CurrencyType.Diamond, 
            new CurrencyBalance(PlayerPrefs.GetInt("Diamond",0))
            );
    }

    public void ApplyCurrencyView(CurrencyBalanceView currency)
    {
        _currencyHolders[currency.Type].OnChange -= currency.ChangeValue;
        _currencyHolders[currency.Type].OnChange += currency.ChangeValue;
        currency.ChangeValue(_currencyHolders[currency.Type].Value);
    }

    public void AddCurrency(CurrencyType type, int amount, bool notify = true)
    {
        _currencyHolders[type].AddValue(amount);
        if (notify && reward != null && type == CurrencyType.Gold && amount > 0)
            reward.Show(amount);
    }

    public bool TrySpendCurrency(CurrencyType type, int amount)
    {
        return _currencyHolders[type].TrySpend(amount);
    }

    private void OnDisable()
    {
        PlayerPrefs.SetInt("Gold", _currencyHolders[CurrencyType.Gold].Value);
        PlayerPrefs.SetInt("Diamond", _currencyHolders[CurrencyType.Diamond].Value);
        PlayerPrefs.Save();
    }

}
