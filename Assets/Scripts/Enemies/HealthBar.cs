using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Transform _bar;

    public float _maxHealth;
    private float _currentHealth;

    private void Start()
    {
        _currentHealth = _maxHealth;
    }

    //Получение урона
    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);

        float healthPercent = _currentHealth / _maxHealth;

        _bar.localScale = new Vector3(
            healthPercent,
            1f,
            1f
        );//Уменьшение шкалы здоровья через его размер 
    }

    //Возвращает здоровье
    //Чтобы нельзя было изменять здоровье через другие скрипты
    public float Health()
    {
        return _currentHealth;
    }
}
