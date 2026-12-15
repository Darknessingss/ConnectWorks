using System;


namespace StrangeGame.Shop
{
    public sealed class ShopPurchaseService
    {
        private readonly ShopCatalog _catalog;
        private readonly IPurchaseGateway _purchaseGateway;

        public ShopPurchaseService(ShopCatalog catalog, IPurchaseGateway purchaseGateway)
        {
            _catalog = catalog;
            _purchaseGateway = purchaseGateway;
        }

        public PurchaseResult TryPurchase(ShopItemDefinition item)
        {
            return _purchaseGateway.TryPurchase(item);
        }
    }
}