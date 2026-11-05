using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Shuriken : MonoBehaviour
{
    private float _speed = 8f;

    private Vector2 _shootTargetPosition;
    private Vector2 _shootDirection;

    private bool _isShooting = false;

    
    void Update()
    {
        Shoot();
    }

    //Стрелять
    private void Shoot()
    {
        if (_isShooting)
        {
            transform.Translate(_shootDirection * _speed * Time.deltaTime);
        }
    }

    //Куда летит Сюрикен
    public void SetTarget(Vector2 target)
    {
        _shootDirection = (target - (Vector2)transform.position).normalized;
        _isShooting = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Столкновение с препятствиями уровня
        if (_isShooting && other.gameObject.CompareTag("Level"))
        {
            _isShooting = false;
            Destroy(gameObject);
        }

        //Столкновение с врагом
        else if (_isShooting && other.gameObject.CompareTag("Enemy"))
        {
            _isShooting = false;
            Destroy(gameObject);
        }
    }


}
