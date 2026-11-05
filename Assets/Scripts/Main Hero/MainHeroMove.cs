using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainHeroMove : MonoBehaviour
{
    private float _v;
    private float _h;

    private float _speed = 4f;

    public bool IsShapeShifting = false;

    private Animator animator;
    private MainHeroHealth _health;
    void Start()
    {
        animator = GetComponent<Animator>();
        _health = GetComponent<MainHeroHealth>();

        animator.SetBool("isRunning", false); //Изначально персонаж не бегает
        animator.SetBool("isShapeShifting", IsShapeShifting);
    }

    void Update()
    {
        _v = Input.GetAxisRaw("Vertical");
        _h = Input.GetAxisRaw("Horizontal");

        animator.SetBool("isShapeShifting", IsShapeShifting);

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
            animator.SetBool("isRunning", true); // Смена анимации

            transform.Translate(Vector2.up * _speed * _v * Time.deltaTime);
            transform.Translate(Vector2.right * _speed * _h * Time.deltaTime);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
    }

    //Смотреть вправо или влево?
    private void WhichSideToRotate()
    {
        if (_h > 0)
        {
            transform.localScale = new Vector2(6, 6);
        }
        else if (_h < 0)
        {
            transform.localScale = new Vector2(-6, 6);
        }
    }

}
