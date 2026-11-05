using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeHeroMove : MonoBehaviour
{
    private float _v;
    private float _h;

    private float _speed = 5f;

    private SlimeHeroHealth _health;
    void Start()
    {
        _health = GetComponent<SlimeHeroHealth>();
    }

    void Update()
    {
        _v = Input.GetAxisRaw("Vertical");
        _h = Input.GetAxisRaw("Horizontal");

        Move();
        WhichSideToRotate();
    }

    //Движение
    private void Move()
    {
        if (_health.IsKnockedBack)
            return;

        if (_h != 0 || _v != 0)
        {
            transform.Translate(Vector2.up * _speed * _v * Time.deltaTime);
            transform.Translate(Vector2.right * _speed * _h * Time.deltaTime);
        }
        else
        {
            
        }
    }

    //Смотреть вправо или влево?
    private void WhichSideToRotate()
    {
        if (_h > 0)
        {
            transform.localScale = new Vector2(3, 3);
        }
        else if (_h < 0)
        {
            transform.localScale = new Vector2(-3, 3);
        }
    }

}
