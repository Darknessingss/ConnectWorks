using System;
using System.Collections.Generic;

public interface IInventory
{
    int Capacity { get; }
    IReadOnlyList<IInventorySlot> Slots { get; }
    event Action OnChanged;

    bool TryAdd(IInventoryItemDefinition item, int amount, out int remaining);
    bool TryRemoveAt(int slotIndex, int amount);
    bool TryMoveOrSwap(int fromIndex, int toIndex);
}
