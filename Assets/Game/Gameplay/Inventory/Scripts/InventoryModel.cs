using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryModel : IInventory
{
    private readonly List<InventorySlot> _slots;

    public int Capacity => _slots.Count;
    public IReadOnlyList<IInventorySlot> Slots => _slots;
    public event Action OnChanged;

    public InventoryModel(int capacity)
    {
        _slots = new List<InventorySlot>(capacity);
        for (int i = 0; i < capacity; i++)
            _slots.Add(new InventorySlot(i));
    }

    private bool IsValidIndex(int index) => index >= 0 && index < _slots.Count;

    public bool TryAdd(IInventoryItemDefinition item, int amount, out int remaining)
    {
        remaining = amount;

        if (item == null || amount <= 0) return false;

        int stackSlots = item.IsStackable ? Capacity : 0;
        for (int i = 0; i < stackSlots && remaining > 0; i++)
        {
            var slot = _slots[i];
            if (slot.Item?.ID != item.ID || slot.Amount == item.MaxStackSize) continue;
            int add = Mathf.Min(item.MaxStackSize - slot.Amount, remaining);
            slot.Set(item, slot.Amount + add);
            remaining -= add;
        }

        int start = item.HealAmount == 0 && !PlayerEquipment.IsHandItem(item.ID) && Capacity > 5 ? 5 : 0;
        for (int i = 0; i < Capacity && remaining > 0; i++)
        {
            var slot = _slots[(start + i) % Capacity];
            if (!slot.IsEmpty) continue;
            int add = Mathf.Min(item.MaxStackSize, remaining);
            slot.Set(item, add);
            remaining -= add;
        }

        if (remaining != amount)
            OnChanged?.Invoke();

        return remaining == 0;
    }

    public bool TryRemoveAt(int slotIndex, int amount)
    {
        if (!IsValidIndex(slotIndex) || amount <= 0) return false;

        var slot = _slots[slotIndex];
        if (slot.Amount < amount) return false;

        int leftover = slot.Amount - amount;
        if (leftover == 0)
            slot.Clear();
        else
            slot.Set(slot.Item, leftover);

        OnChanged?.Invoke();
        return true;
    }

    public bool TryMoveOrSwap(int fromIndex, int toIndex)
    {
        if (!IsValidIndex(fromIndex) || !IsValidIndex(toIndex) || fromIndex == toIndex) return false;

        var from = _slots[fromIndex];
        var to = _slots[toIndex];
        if (from.IsEmpty) 
            return false;

        if (to.Item?.ID == from.Item.ID && to.Amount < to.Item.MaxStackSize)
        {
            int space = to.Item.MaxStackSize - to.Amount;
            int transfer = Mathf.Min(space, from.Amount);
            to.Set(to.Item, to.Amount + transfer);

            int fromLeft = from.Amount - transfer;
            if (fromLeft == 0)
                from.Clear();
            else
                from.Set(from.Item, fromLeft);
        }
        else
        {
            var tempItem = to.Item;
            int tempAmount = to.Amount;
            to.Set(from.Item, from.Amount);
            from.Set(tempItem, tempAmount);
        }

        OnChanged?.Invoke();
        return true;
    }
}
