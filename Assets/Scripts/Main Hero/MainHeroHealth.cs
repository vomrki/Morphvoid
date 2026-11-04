using UnityEngine;
using UnityEngine.UI;

public class MainHeroHealth : MonoBehaviour
{
    [Header("Здоровье")]
    [SerializeField] private int _maxHealth = 100;

    [Header("Урон от врагов")]
    [SerializeField] private int _enemyDamage = 10;
    [SerializeField] private float _damageCooldown = 1.2f;

    [Header("UI")]
    [SerializeField] private Image[] _hearts;
    [SerializeField] private Sprite _fullHeart;
    [SerializeField] private Sprite _halfHeart;

    private int _currentHealth;
    private int _healthPerHeart;
    private float _nextDamageTime;

    private void Start()
    {
        _currentHealth = _maxHealth; // В начале игры всегда полное здоровье
        _healthPerHeart = _maxHealth / _hearts.Length;

        UpdateHealthBar();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Enemy")) return;
        if (Time.time < _nextDamageTime) return;

        TakeDamage(_enemyDamage);
        _nextDamageTime = Time.time + _damageCooldown; // Задержка между атаками
    }

    public void TakeDamage(int damage)
    {
        _currentHealth = Mathf.Max(_currentHealth - damage, 0);
        UpdateHealthBar();

        if (_currentHealth == 0)
            Destroy(gameObject);
    }

    public void Heal(int amount)
    {
        _currentHealth = Mathf.Min(_currentHealth + amount, _maxHealth);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        int halfHeart = _healthPerHeart / 2;

        for (int i = 0; i < _hearts.Length; i++)
        {
            // Сколько здоровья приходится на это сердце
            int remaining = _currentHealth - i * _healthPerHeart;

            if (remaining >= _healthPerHeart)
            {
                _hearts[i].gameObject.SetActive(true);
                _hearts[i].sprite = _fullHeart;
            }
            else if (remaining >= halfHeart && remaining > 0)
            {
                _hearts[i].gameObject.SetActive(true);
                _hearts[i].sprite = _halfHeart;
            }
            else
            {
                _hearts[i].gameObject.SetActive(false);
            }
        }
    }
}