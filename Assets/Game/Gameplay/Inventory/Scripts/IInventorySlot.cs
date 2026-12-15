public interface IInventorySlot
{
    int Index { get; }
    IInventoryItemDefinition Item { get; }
    int Amount { get; }
    bool IsEmpty { get; }
}
