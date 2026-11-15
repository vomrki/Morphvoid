using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BgMove : MonoBehaviour
{
    private float _speed = 1.9f;
    private float _posx;
    
    void Update()
    {
        _posx = transform.position.x;
        if (_posx <= -75)
        {
            transform.position = new Vector2(150, 0);//≈сли дошла до нужной точки то обратно перемещаем в начало
        }

        transform.Translate(Vector2.left * _speed * Time.deltaTime);//Ѕесконечно двигаем влево
    }
}
