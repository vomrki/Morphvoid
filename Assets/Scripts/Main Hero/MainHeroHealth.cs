using UnityEngine;
using UnityEngine.UI;
using System.Collections;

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

    [Header("Отбрасывание")]
    [SerializeField] private float _knockbackDistance = 0.5f;
    [SerializeField] private float _knockbackDuration = 0.15f;

    private bool _isKnockedBack;
    public bool IsKnockedBack => _isKnockedBack;

    private int _currentHealth;
    private int _healthPerHeart;
    private float _nextDamageTime;
    private SpriteRenderer _sr;
    private Coroutine _damageFlashCoroutine;
    public Animator animator;

    public bool _isDied = false;

    private void Start()
    {
        _sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        _currentHealth = _maxHealth; // В начале игры всегда полное здоровье
        _healthPerHeart = _maxHealth / _hearts.Length;

        animator.SetBool("isDieing", false);
        UpdateHealthBar();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        //Столкновение с врагом
        if (!collision.gameObject.CompareTag("Enemy")) return;
        if (Time.time < _nextDamageTime) return;

        Vector2 direction = (transform.position - collision.transform.position).normalized;

        TakeDamage(_enemyDamage, direction);

        _nextDamageTime = Time.time + _damageCooldown; // Задержка между атаками
    }

    //Получение урона
    public void TakeDamage(int damage, Vector2 direction)
    {
        if (_isDied) return;
        _currentHealth = Mathf.Max(_currentHealth - damage, 0);

        UpdateHealthBar();

        StartCoroutine(Knockback(direction));//Отбрасываем героя
        if (_damageFlashCoroutine != null)
        {
            StopCoroutine(_damageFlashCoroutine);
        }


        if (_currentHealth == 0)
        {
            _isDied = true;

            Color color = _sr.color;
            color.a = 1f;
            _sr.color = color;

            animator.SetBool("isDieing", true);
            Destroy(gameObject, 1f);
        }
        else
        {
            _damageFlashCoroutine = StartCoroutine(DamageFlash());//Делаем героя на время прозрачным если он не умер
        }
            
    }

    //Исцеление
    public void Heal(int amount)
    {
        _currentHealth = Mathf.Min(_currentHealth + amount, _maxHealth);
        UpdateHealthBar();
    }

    //Сердечки здоровья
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

    //Прозрачность во время получения урона
    private IEnumerator DamageFlash()
    {
        Color color = _sr.color;
        color.a = 0.5f;
        _sr.color = color;

        yield return new WaitForSeconds(_damageCooldown);

        color.a = 1f;
        _sr.color = color;

        _damageFlashCoroutine = null;

    }

    //Отбрасывание героя во время получения урона
    private IEnumerator Knockback(Vector2 direction)
    {
        _isKnockedBack = true;

        Vector2 startPosition = transform.position;
        Vector2 targetPosition = startPosition + direction * _knockbackDistance;

        float elapsed = 0f;

        while (elapsed < _knockbackDuration)
        {
            transform.position = Vector2.Lerp(
                startPosition,
                targetPosition,
                elapsed / _knockbackDuration
            );

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.position = targetPosition;

        _isKnockedBack = false;
    }
}