using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PirateWarriorMove : MonoBehaviour
{
    private float _speed = 0.8f;

    private GameObject mh;
    void Start()
    {
        mh = GameObject.FindGameObjectWithTag("Main Hero");
    }

    
    void Update()
    {
        if (mh != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, mh.transform.position, _speed * Time.deltaTime);
        }
        
    }
}
