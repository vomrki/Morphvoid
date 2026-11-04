using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PirateWarrior : MonoBehaviour
{
    private GameObject hb;
    private HealthBar healthBar;
    void Start()
    {
        hb = GameObject.FindGameObjectWithTag("HealthBar");
        healthBar = hb.GetComponent<HealthBar>();
    }

    private void Update()
    {
        if (healthBar.Health() <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Attack"))
        {
            healthBar.TakeDamage(10);
        }
    }
}
