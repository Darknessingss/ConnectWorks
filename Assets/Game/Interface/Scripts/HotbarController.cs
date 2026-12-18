using KTs.Practice.Scripts;
using UnityEngine;
using UnityEngine.UI;

public class HotbarController : MonoBehaviour
{
    [SerializeField] private Image[] items;
    [SerializeField] private Text[] counts;
    [SerializeField] private CombatUnit player;
    [SerializeField] private PlayerVitalsHud vitals;
    [SerializeField] private GameObject sword;
    [SerializeField] private GameObject largePotion;
    private int swordDamage;
    [SerializeField] private GameObject potion;
    [SerializeField] private AudioClip swordSound;
    [SerializeField] private AudioClip drinkSound;
    [SerializeField] private Text actionHint;

    private Image[] frames;
    private InventoryModel inventory;
    private int selected = -1;

    private PlayerEquipment equipment;

    public void Bind(InventoryModel model, PlayerEquipment gear)
    {
        frames = new Image[items.Length];
        for (int i = 0; i < items.Length; i++)
            frames[i] = items[i].transform.parent.GetComponent<Image>();
        equipment = gear;
        player.PlayerVitals = vitals;
        inventory = model;
        inventory.OnChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (inventory != null) inventory.OnChanged -= Refresh;
    }

    public void SetWeapon(int damage)
    {
        swordDamage = damage;
        player.SetWeaponDamage(damage);
        Refresh();
    }

    public void SelectSlot(int index)
    {
        var item = inventory.Slots[index].Item;
        if (item != null && PlayerEquipment.IsHandItem(item.ID))
        {
            bool resumeSword = selected >= 0 && item.ID == "forest_sword" && equipment.IsHeld(item.ID);
            if 
                (item.ID == "forest_sword") selected = -1;
            if 
                (resumeSword) Refresh();
            else 
                equipment.ToggleHand(item.ID);
            return;
        }

        if (selected == index || item == null || item.HealAmount == 0)
        {
            selected = -1;
            Refresh();
            return;
        }

        if (index >= items.Length)
        {
            int target = selected >= 0 ? selected : 0;
            for (int i = 0; i < items.Length; i++)
            {
                if (!inventory.Slots[i].IsEmpty) 
                    continue;
                target = i;
                break;
            }
            inventory.TryMoveOrSwap(index, target);
            index = target;
        }

        selected = index;
        Refresh();
    }

    public void UseSelected()
    {
        if (selected >= 0)
        {
            int amount = inventory.Slots[selected].Item.HealAmount;
            if (vitals.TryHeal(amount))
            {
                inventory.TryRemoveAt(selected, 1);
                AudioSettingsController.PlayEffect(drinkSound);
            }
            else actionHint.text = "Здоровье полное";
            return;
        }

        if (sword.activeSelf) AudioSettingsController.PlayEffect(swordSound);
        player.Attack();
    }

    private void Refresh()
    {
        var item = selected < 0 ? null : inventory.Slots[selected].Item;
        int heal = item?.HealAmount ?? 0;
        if 
            (heal == 0) selected = -1;
        potion.SetActive(heal > 0 && heal <= 25);
        largePotion.SetActive(heal > 25);
        sword.SetActive(swordDamage > 0 && selected < 0);
        actionHint.text = selected >= 0 ? $"<color=#EFC777>ЛКМ</color>   Выпить  +{heal} HP" : "<color=#EFC777>E</color>    Подобрать";

        for (int i = 0; i < items.Length; i++)
        {
            var icon = items[i];
            var slot = inventory.Slots[i];
            icon.sprite = slot.Item?.Icon;
            icon.enabled = !slot.IsEmpty;
            counts[i].text = slot.Amount > 1 ? slot.Amount.ToString() : "";
            bool held = !slot.IsEmpty && equipment.IsHeld(slot.Item.ID)
                && (slot.Item.ID != "forest_sword" || sword.activeSelf);
            frames[i].color = i == selected || held
                ? new Color(0.55f, 0.39f, 0.16f)
                : new Color(0.09f, 0.21f, 0.19f);
        }
    }
}
