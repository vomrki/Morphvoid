using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainHero : MonoBehaviour
{
    private int _health = 100;

    public bool isShooting = false;
    public Vector2 shootTargetPosition;

    public GameObject shuriken;
    void Start()
    {
        
    }

    
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) //Если нажата ЛКМ
        {
            //Находим позицию куда нажал игрок
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            shootTargetPosition = new Vector2(mouseWorldPos.x, mouseWorldPos.y);

            isShooting = true;

            //Создаём сюрикен
            GameObject newShuriken = Instantiate(
                shuriken,
                transform.position,
                Quaternion.identity
                );

            Shuriken shurikenScript = newShuriken.GetComponent<Shuriken>();

            shurikenScript.SetTarget(shootTargetPosition); //Передём позицию нажатой области сюрикену
        }
    }

    
}
