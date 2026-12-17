using UnityEngine;

public class EquipmentPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private InventoryItemDefinition item;
    [SerializeField] private InventoryInitializer inventory;

    public void Interact()
    {
        if (!inventory.AddItem(item)) 
            return;
        gameObject.SetActive(false);
    }
}
