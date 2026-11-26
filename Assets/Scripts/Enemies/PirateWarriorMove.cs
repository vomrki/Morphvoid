using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PirateWarriorMove : MonoBehaviour
{
    private float _speed = 0.8f;

    private GameObject mh;
    private MainHeroHealth _mainHeroHealth;
    private SlimeHeroHealth _slimeHeroHealth;

    private PirateWarrior PirateWarrior;

    private string _targetHero;

    public bool CanAttack = false;
    void Start()
    {
        PirateWarrior = gameObject.GetComponent<PirateWarrior>();

        CanAttack = false;
    }

    
    void Update()
    {
        mh = GameObject.FindGameObjectWithTag("Main Hero");
        
        if(mh != null)
        {
            _targetHero = mh.name;
            if (_targetHero == "Main Hero")
            {
                _mainHeroHealth = mh.GetComponent<MainHeroHealth>();
                if (!PirateWarrior.IsKnockedBack && !PirateWarrior.IsDied && !_mainHeroHealth.IsDied && CanAttack)
                {
                    transform.position = Vector2.MoveTowards(transform.position, mh.transform.position, _speed * Time.deltaTime);
                }
            }
            else
            {
                _slimeHeroHealth = mh.GetComponent<SlimeHeroHealth>();
                if (!PirateWarrior.IsKnockedBack && !PirateWarrior.IsDied && !_slimeHeroHealth.IsDied && CanAttack)
                {
                    transform.position = Vector2.MoveTowards(transform.position, mh.transform.position, _speed * Time.deltaTime);
                }
            }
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
