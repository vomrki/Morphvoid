using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PirateWarrior : MonoBehaviour
{
    private GameObject hb;
    private HealthBar healthBar;
    private SpriteRenderer _sr;
    private Animator _animator;
    private Coroutine _damageFlashCoroutine;

    [Header("Отбрасывание")]
    [SerializeField] private float _knockbackDistance = 0.1f;
    [SerializeField] private float _knockbackDuration = 0.02f;

    private bool _isKnockedBack;
    public bool IsKnockedBack => _isKnockedBack;

    public bool isDied = false;
    void Start()
    {
        _animator = GetComponent<Animator>();
        _animator.SetBool("isDieing", false);
        isDied = false;

        _sr = GetComponent<SpriteRenderer>();
        hb = GameObject.FindGameObjectWithTag("HealthBar");
        healthBar = hb.GetComponent<HealthBar>();
    }

    private void Update()
    {
        //Разрушаем если здоровье = 0
        if (healthBar.Health() <= 0)
        {
            _animator.SetBool("isDieing", true);
            isDied = true;
            Destroy(gameObject, 0.84f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Если касается атаки врага
        if (other.gameObject.CompareTag("Attack"))
        {
            Vector2 direction = (transform.position - other.transform.position).normalized;

            healthBar.TakeDamage(10);
            StartCoroutine(Knockback(direction));//Отбрасываем врага
            if (_damageFlashCoroutine != null)
            {
                StopCoroutine(_damageFlashCoroutine);
            }

            _damageFlashCoroutine = StartCoroutine(DamageFlash());//Делаем героя на время прозрачным
        }
    }

    //Отбрасывание врага во время получения урона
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

    //Прозрачность во время получения урона
    private IEnumerator DamageFlash()
    {
        Color color = _sr.color;
        color.b = 0.5f;
        color.g = 0.5f;
        _sr.color = color;

        yield return new WaitForSeconds(0.3f);

        color.b = 1f;
        color.g = 1f;
        _sr.color = color;

        _damageFlashCoroutine = null;
    }
}
