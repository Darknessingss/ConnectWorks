using KTs.Practice.Scripts;
using StrangeGame.Shop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-200)]
public sealed class GameplayInput : MonoBehaviour
{
    [SerializeField] private WindRunnerMovement player;
    [SerializeField] private ShopFacade shop;
    [SerializeField] private ItemSlot slots;
    [SerializeField] private GameObject inventory, settings, gameOver;
    private InputAction pause, openShop, openInventory, attack, interact;
    private readonly InputAction[] select = new InputAction[5];
    private Unit unit;
    private bool paused;
    private float previousScale;
    private bool Blocked => gameOver.activeSelf || settings.activeSelf || inventory.activeSelf || shop.IsOpen;

    private void Awake()
    {
        var map = InputSystem.actions.FindActionMap("Player", true);
        pause = map.FindAction("Pause", true);
        openShop = map.FindAction("Shop", true);
        openInventory = map.FindAction("Inventory", true);
        attack = map.FindAction("Attack", true);
        interact = map.FindAction("Interact", true);
        for (int i = 0; i < select.Length; i++)
            select[i] = map.FindAction("Slot" + (i + 1), true);
        unit = player.GetComponent<Unit>();
    }

    private static void ShowCursor(bool visible)
    {
        // Escape or a focus change can release the cursor after the pause UI closes.
        var mode = visible ? CursorLockMode.None : CursorLockMode.Locked;
        if (Cursor.lockState != mode) Cursor.lockState = mode;
        if (Cursor.visible != visible) Cursor.visible = visible;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (focused && isActiveAndEnabled) ShowCursor(Blocked);
    }

    private void Update()
    {
        if (!gameOver.activeSelf)
        {
            if (pause.WasPressedThisFrame())
            {
                if (shop.IsOpen) shop.Close();
                else if (inventory.activeSelf) inventory.SetActive(false);
                else settings.SetActive(!settings.activeSelf);
            }
            else if (!settings.activeSelf && openInventory.WasPressedThisFrame())
            {
                if (shop.IsOpen) shop.Close();
                inventory.SetActive(!inventory.activeSelf);
            }
            else if (!settings.activeSelf && openShop.WasPressedThisFrame())
                ToggleShop();
        }
        SyncWindows();
        if (Blocked || !player.isActiveAndEnabled) return;
        for (int i = 0; i < select.Length; i++)
            if (select[i].WasPressedThisFrame()) slots.SelectSlot(i);
        if (interact.WasPressedThisFrame()) Interact();
    }

    public void ToggleShop()
    {
        if (gameOver.activeSelf || settings.activeSelf) return;
        inventory.SetActive(false);
        if (shop.IsOpen) shop.Close();
        else shop.Open();
    }

    private void LateUpdate()
    {
        bool wasBlocked = player.InputBlocked;
        SyncWindows();
        if (Application.isFocused || Application.isBatchMode) ShowCursor(Blocked);
        if (wasBlocked || Blocked || !player.isActiveAndEnabled || !attack.WasPressedThisFrame()) return;
        if (attack.activeControl?.device is Pointer && EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject()) return;
        unit.Attack();
    }

    private void SyncWindows()
    {
        player.InputBlocked = Blocked;
        if (paused == settings.activeSelf) return;
        paused = settings.activeSelf;
        if (paused)
        {
            previousScale = Time.timeScale;
            Time.timeScale = 0;
        }
        else if (!gameOver.activeSelf) Time.timeScale = previousScale;
    }

    private void OnDisable()
    {
        ShowCursor(true);
        if (paused) Time.timeScale = previousScale;
        paused = false;
        if (player) player.InputBlocked = false;
    }

    private void Interact()
    {
        var origin = player.transform.position;
        float closest = float.PositiveInfinity;
        IInteractable target = null;
        foreach (var hit in Physics.OverlapSphere(origin, 3f))
        {
            var candidate = hit.GetComponentInParent<IInteractable>();
            if (candidate == null) continue;
            var direction = hit.bounds.center - origin;
            if (Vector3.Dot(direction, player.transform.forward) < 0 || direction.sqrMagnitude >= closest) continue;
            target = candidate;
            closest = direction.sqrMagnitude;
        }
        target?.Interact();
    }
}
