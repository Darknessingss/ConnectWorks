using UnityEngine;

public class InventoryInitializer : MonoBehaviour
{
    [SerializeField] private int _inventoryCapacity = 16;
    [SerializeField] private InventoryWindow _inventoryView;
    [SerializeField] private HotbarController hotbar;
    [SerializeField] private PlayerEquipment equipment;
    private InventoryModel inventory;

    private void Start()
    {
        inventory = new InventoryModel(_inventoryCapacity);
        _inventoryView.Initialize(inventory);
        hotbar.Bind(inventory, equipment);
        equipment.Bind(inventory);
        _inventoryView.UseItem = equipment.UseItem;
    }

    public bool AddItem(InventoryItemDefinition item)
    {
        return inventory.TryAdd(item, 1, out _);
    }
}
