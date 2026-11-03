using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainHeroMove : MonoBehaviour
{
    private float _v;
    private float _h;

    private float _speed = 5f;

    public Sprite walk;

    public SpriteRenderer sr;
    public Animator animator;
    void Start()
    {
        animator.enabled = true;
    }

    void Update()
    {
        _v = Input.GetAxisRaw("Vertical");
        _h = Input.GetAxisRaw("Horizontal");

        Move();
        WhichSideToRotate();
    }

    private void Move()
    {
        if (_h != 0 || _v != 0)
        {
            animator.enabled = false;
            sr.sprite = walk;

            transform.Translate(Vector2.up * _speed * _v * Time.deltaTime);
            transform.Translate(Vector2.right * _speed * _h * Time.deltaTime);
        }
        else
        {
            animator.enabled = true;
        }
    }

    private void WhichSideToRotate()
    {
        if (_h > 0)
        {
            transform.localScale = new Vector2(10, 10);
        }
        else if (_h < 0)
        {
            transform.localScale = new Vector2(-10, 10);
        }
    }

}
