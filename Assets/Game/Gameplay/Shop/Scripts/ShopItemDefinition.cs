using UnityEngine;

namespace StrangeGame.Shop
{
    [CreateAssetMenu(fileName = "ShopItem", menuName = "Strange Game/Shop/Item")]
    public sealed class ShopItemDefinition : ScriptableObject
    {
        [SerializeField] private InventoryItemDefinition product;
        [SerializeField, TextArea] private string _description;
        [SerializeField, Min(0)] private int _price;

        public InventoryItemDefinition Product => product;
        public string Id => product.ID;
        public string DisplayName => product.DisplayName;
        public Sprite Icon => product.Icon;
        public string Description => _description;
        public string ResourceId => "gold";
        public int Price => _price;
    }
}
