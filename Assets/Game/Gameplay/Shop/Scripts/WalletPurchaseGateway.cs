using UnityEngine;
using Сurrency;

namespace StrangeGame.Shop
{
    public class WalletPurchaseGateway : MonoBehaviour, IPurchaseGateway
    {
        [SerializeField] private InventoryInitializer inventory;
        [SerializeField] private PlayerWallet wallet;

        public PurchaseResult TryPurchase(ShopItemDefinition item)
        {
            if (!wallet.TrySpendCurrency(CurrencyType.Gold, item.Price))
                return PurchaseResult.NotEnoughResources;

            if (inventory.AddItem(item.Product))
                return PurchaseResult.Success;

            wallet.AddCurrency(CurrencyType.Gold, item.Price, false);
            return PurchaseResult.InventoryFull;
        }
    }
}
