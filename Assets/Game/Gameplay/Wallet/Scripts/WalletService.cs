using Сurrency;

public static class WalletService
{
    private static PlayerWallet _walletManager;

    public static void Init(PlayerWallet walletManager)
    {
        _walletManager = walletManager;
    }
    
    public static void AddCurrency(CurrencyType type, int amount)
    {
        _walletManager.AddCurrency(type, amount);
    }

    public static bool TrySpendCurrency(CurrencyType type, int amount)
    {
        return _walletManager.TrySpendCurrency(type, amount);
    }

    public static void ApplyCurrencyView(CurrencyBalanceView currency)
    {
        _walletManager.ApplyCurrencyView(currency);
    }
}
