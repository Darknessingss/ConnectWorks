using UnityEngine;

public interface IInventoryItemDefinition
{
    string ID { get; }
    string DisplayName { get; }
    Sprite Icon { get; }
    int HealAmount { get; }
    int MaxStackSize { get; }
    bool IsStackable { get; }
}
