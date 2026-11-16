using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PirateWarriorSense : MonoBehaviour
{

    public GameObject PirateWarrior;
    private PirateWarriorMove _pirateWarriorMove;

    void Start()
    {
        _pirateWarriorMove = PirateWarrior.GetComponent<PirateWarriorMove>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        _pirateWarriorMove.CanAttack = true;
    }
}
