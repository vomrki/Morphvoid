using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShurikenRotation : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed = 720f;

    private void Update()
    {
        //Беспрерывно вращаем сюрикен (Анимация вращения)
        transform.Rotate(
            0f,
            0f,
            _rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }
}
