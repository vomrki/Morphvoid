using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Transform _bar;

    private float _maxHealth = 100f;
    private float _currentHealth = 100f;

    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);

        float healthPercent = _currentHealth / _maxHealth;

        _bar.localScale = new Vector3(
            healthPercent,
            1f,
            1f
        );
    }

    public float Health()
    {
        return _currentHealth;
    }
}
