using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PirateWarriorMove : MonoBehaviour
{
    private float _speed = 0.8f;

    private GameObject mh;
    private MainHeroHealth mainHeroHealth;

    private PirateWarrior PirateWarrior;
    void Start()
    {
        mh = GameObject.FindGameObjectWithTag("Main Hero");
        mainHeroHealth = mh.GetComponent<MainHeroHealth>();

        PirateWarrior = gameObject.GetComponent<PirateWarrior>();
    }

    
    void Update()
    {
        if (mh != null && !PirateWarrior.IsKnockedBack && !PirateWarrior.isDied && !mainHeroHealth._isDied)
        {
            transform.position = Vector2.MoveTowards(transform.position, mh.transform.position, _speed * Time.deltaTime);
        }

        if (mh != null)
        {
            WhichSideToRotate();
        }
        
    }

    //Смотреть вправо или влево?
    private void WhichSideToRotate()
    {
        if (transform.position.x > mh.transform.position.x)
        {
            transform.localScale = new Vector2(5, 5);
        }
        else if (transform.position.x < mh.transform.position.x)
        {
            transform.localScale = new Vector2(-5, 5);
        }
    }
}
