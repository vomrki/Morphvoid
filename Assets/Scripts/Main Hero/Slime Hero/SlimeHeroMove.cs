using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeHeroMove : MonoBehaviour
{
    private float _v;
    private float _h;

    private float _speed = 5f;

    public bool IsShapeShifting = false;

    private SlimeHeroHealth _health;
    private Animator _animator;
    void Start()
    {
        _health = GetComponent<SlimeHeroHealth>();
        _animator = GetComponent<Animator>();


        _animator.SetBool("isShapeShifting", IsShapeShifting);
    }

    void Update()
    {
        _v = Input.GetAxisRaw("Vertical");
        _h = Input.GetAxisRaw("Horizontal");

        _animator.SetBool("isShapeShifting", IsShapeShifting);

        Move();
        WhichSideToRotate();
    }

    //Движение
    private void Move()
    {
        if (_health.IsKnockedBack)
            return;
        if (_health.IsDied)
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
