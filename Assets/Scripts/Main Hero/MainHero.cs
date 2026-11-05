using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainHero : MonoBehaviour
{
    public bool IsShooting = false;
    public Vector2 ShootTargetPosition;

    public GameObject Shuriken;

    private float _shurikenDelay = 0.3f;
    private bool _canAttack = true;

    private MainHeroHealth _health;
    private void Start()
    {
        _health = gameObject.GetComponent<MainHeroHealth>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && _canAttack && !_health.IsDied) //Если нажата ЛКМ
        {
            //Находим позицию куда нажал игрок
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            ShootTargetPosition = new Vector2(mouseWorldPos.x, mouseWorldPos.y);

            IsShooting = true;

            //Создаём сюрикен
            GameObject newShuriken = Instantiate(
                Shuriken,
                transform.position,
                Quaternion.identity
                );

            Shuriken shurikenScript = newShuriken.GetComponent<Shuriken>();

            shurikenScript.SetTarget(ShootTargetPosition); //Передём позицию нажатой области сюрикену
            StartCoroutine(ShurikenAttack());
        }
    }

    //Задержка между атаками
    IEnumerator ShurikenAttack()
    {
        _canAttack = false;
        yield return new WaitForSeconds(_shurikenDelay);
        _canAttack = true;
    }

    
}
