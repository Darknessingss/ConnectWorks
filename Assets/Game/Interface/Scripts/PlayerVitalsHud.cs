using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerVitalsHud : MonoBehaviour
{
    [SerializeField] private GameOverController gameOverManager;
    [SerializeField] private Rigidbody hero;
    [SerializeField] private Image _hpBar;
    [SerializeField] private Image _urmBar;
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private TextMeshProUGUI armorText;
    [SerializeField] private Image[] hearts;
    [SerializeField] private int maxLife = 3;
    private const float MaxHP = 100f;
    private float hp;
    private int lives;
    private int armor;
    private float safeUntil;
    private Vector3 spawn;

    private void Awake()
    {
        spawn = hero.position;
        lives = maxLife;
        hp = MaxHP;
        Refresh();
    }
    public void SetArmor(int value)
    {
        armor = value;
        Refresh();
    }

    public bool TryHeal(float amount)
    {
        if (lives == 0 || hp >= MaxHP) 
            return false;
        hp = Mathf.Min(MaxHP, hp + amount);
        Refresh();
        return true;
    }

    public bool TakeDamage(float damage)
    {
        if (lives == 0 || Time.time < safeUntil || damage <= armor) return false;
        hp = Mathf.Max(0, hp - (damage - armor));
        if (hp == 0)
        {
            lives--;
            if (lives == 0)
                gameOverManager.TriggerGameOver();
            else
            {
                hp = MaxHP;
                hero.linearVelocity = Vector3.zero;
                hero.position = spawn;
                safeUntil = Time.time + 2f;
            }
        }
        Refresh();
        return true;
    }

    private void Refresh()
    {
        _hpBar.fillAmount = hp / MaxHP;
        _hpText.text = $"{Mathf.CeilToInt(hp)} / 100";
        _urmBar.fillAmount = armor / 15f;
        armorText.text = armor.ToString();
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].color = i < lives ? Color.white : new Color(0.35f, 0.38f, 0.4f, 0.6f);
    }
}
