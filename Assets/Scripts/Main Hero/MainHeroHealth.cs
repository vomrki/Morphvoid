using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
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

    [Header("Отбрасывание")]
    [SerializeField] private float _knockbackDistance = 0.5f;
    [SerializeField] private float _knockbackDuration = 0.15f;

    private bool _isKnockedBack;
    public bool IsKnockedBack => _isKnockedBack;

    public bool CanTakeDamage;
    

    private int _currentHealth;
    private int _healthPerHeart;
    private float _nextDamageTime;
    private SpriteRenderer _sr;
    private Coroutine _damageFlashCoroutine;
    private Animator _animator;

    public bool IsDied = false;

    private void Start()
    {
        _sr = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();

        _currentHealth =  PlayerPrefs.GetInt("CurrentHealth", _maxHealth);
        _healthPerHeart = _maxHealth / _hearts.Length;

        _animator.SetBool("isDieing", false);
        CanTakeDamage = true;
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
        if (IsDied) return;
        if (!CanTakeDamage) return;
        _currentHealth = Mathf.Max(PlayerPrefs.GetInt("CurrentHealth", _maxHealth) - damage, 0);

        UpdateHealthBar();

        StartCoroutine(Knockback(direction));//Отбрасываем героя
        if (_damageFlashCoroutine != null)
        {
            StopCoroutine(_damageFlashCoroutine);
        }

        //Если после получения урона здоровье равняется или меньше 0 то конец игры
        if (PlayerPrefs.GetInt("CurrentHealth", _maxHealth) <= 0)
        {
            IsDied = true;

            _animator.SetBool("isDieing", true);

            StartCoroutine(RestartScene());
        }
        else
        {
            _damageFlashCoroutine = StartCoroutine(DamageFlash());//Делаем героя на время прозрачным если он не умер
        }
            
    }

    //Исцеление
    public void Heal(int amount)
    {
        _currentHealth = Mathf.Min(PlayerPrefs.GetInt("CurrentHealth", _maxHealth) + amount, _maxHealth);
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

        PlayerPrefs.SetInt("CurrentHealth", _currentHealth);
    }

    //Анимация после получения урона
    private IEnumerator DamageFlash()
    {
        CanTakeDamage = false;
        Color color = _sr.color;
        color.b = 0.5f;
        color.g = 0.5f;//Красный цвет
        _sr.color = color;

        yield return new WaitForSeconds(0.2f);

        color.b = 1f;
        color.g = 1f;
        _sr.color = color;
        CanTakeDamage = true;

        _damageFlashCoroutine = null;

    }

    //Отбрасывание героя после получения урона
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

    private IEnumerator RestartScene()
    {
        Debug.Log("Перезапуск начался");

        yield return new WaitForSecondsRealtime(1f);

        Debug.Log("Ожидание завершено");

        Time.timeScale = 1f;

        Scene activeScene = SceneManager.GetActiveScene();

        Debug.Log("Загружаем сцену: " + activeScene.name);

        SceneManager.LoadScene(activeScene.buildIndex);
    }
}