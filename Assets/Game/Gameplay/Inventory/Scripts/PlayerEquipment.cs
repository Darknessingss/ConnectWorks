using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerEquipment : MonoBehaviour
{
    [Serializable]
    private class GearSlot
    {
        public InventoryItemDefinition item;
        public GameObject[] models;
        public Button button;
        public Image icon;
        public int armor;
        public int damage;
        [NonSerialized] public bool equipped;
    }

    [SerializeField] private GearSlot[] slots;
    [SerializeField] private HotbarController hotbar;
    [SerializeField] private PlayerVitalsHud vitals;
    [SerializeField] private Text hint;
    private InventoryModel bag;

    public static bool IsHandItem(string id) => id == "forest_sword" || id == "sun_shield";

    public bool IsHeld(string id)
    {
        foreach (var slot in slots)
            if (slot.item.ID == id) return slot.equipped;
        return false;
    }

    public void Bind(InventoryModel inventory)
    {
        bag = inventory;
        foreach (var slot in slots)
            slot.button.onClick.AddListener(() => Unequip(slot));
        Refresh();
    }

    public void UseItem(int index)
    {
        var item = bag.Slots[index].Item;
        if (IsHandItem(item.ID) || item.HealAmount > 0)
        {
            hotbar.SelectSlot(index);
            return;
        }

        foreach (var slot in slots)
        {
            if (slot.item.ID != item.ID || slot.equipped) continue;
            bag.TryRemoveAt(index, 1);
            slot.equipped = true;
            hint.text = item.DisplayName + "   ·   Снять — нажми на предмет внизу";
            Refresh();
            return;
        }
    }

    public void ToggleHand(string id)
    {
        foreach (var slot in slots)
        {
            if (slot.item.ID != id) continue;
            slot.equipped = !slot.equipped;
            hint.text = slot.item.DisplayName + (slot.equipped ? "   ·   В руке" : "   ·   В рюкзаке");
            Refresh();
            return;
        }
    }

    private void Unequip(GearSlot slot)
    {
        if (!IsHandItem(slot.item.ID) && !bag.TryAdd(slot.item, 1, out _))
        {
            hint.text = "Освободи место в рюкзаке";
            return;
        }
        slot.equipped = false;
        hint.text = slot.item.DisplayName + "   ·   В рюкзаке";
        Refresh();
    }

    private void Refresh()
    {
        int armor = 0;
        int damage = 0;
        foreach (var slot in slots)
        {
            slot.icon.sprite = slot.item.Icon;
            slot.icon.color = slot.equipped ? Color.white : new Color(0.65f, 0.8f, 0.73f, 0.25f);
            slot.button.interactable = slot.equipped;
            foreach (var model in slot.models) model.SetActive(slot.equipped);
            if (!slot.equipped) continue;
            armor += slot.armor;
            damage += slot.damage;
        }

        vitals.SetArmor(armor);
        hotbar.SetWeapon(damage);
    }
}
