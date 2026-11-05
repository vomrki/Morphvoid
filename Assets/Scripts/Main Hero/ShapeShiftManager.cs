using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShapeShiftManager : MonoBehaviour
{
    public GameObject MainHero;
    public GameObject SlimeHero;

    public MainHeroMove MainHeroMove;
    public SlimeHeroMove SlimeHeroMove;
    
    void Update()
    {
        if (MainHero != null && SlimeHero != null)
        {
            if (PlayerPrefs.GetString("Current hero", "Main Hero") == "Main Hero")
            {
                MainHero.SetActive(true);
                SlimeHero.SetActive(false);
            }
            else
            {
                MainHero.SetActive(false);
                SlimeHero.SetActive(true);
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                ShapeShift();
            }
        }
    }

    private void ShapeShift()
    {
        if (PlayerPrefs.GetString("Current hero", "Main Hero") == "Main Hero")
        {
            StartCoroutine(MainHeroToSlimeHero());
        }
        else
        {
            StartCoroutine(SlimeHeroToMainHero());
        }
    }

    IEnumerator MainHeroToSlimeHero()
    {
        if (MainHero != null && SlimeHero != null)
        {
            MainHeroMove.IsShapeShifting = true;
            yield return new WaitForSeconds(0.66f);
            MainHeroMove.IsShapeShifting = false;

            PlayerPrefs.SetString("Current hero", "Slime Hero");
            SlimeHero.transform.position = new Vector2(MainHero.transform.position.x, MainHero.transform.position.y);
        }
            
    }

    IEnumerator SlimeHeroToMainHero()
    {
        if (MainHero != null && SlimeHero != null)
        {
            SlimeHeroMove.IsShapeShifting = true;
            yield return new WaitForSeconds(0.66f);
            SlimeHeroMove.IsShapeShifting = false;

            PlayerPrefs.SetString("Current hero", "Main Hero");
            MainHero.transform.position = new Vector2(SlimeHero.transform.position.x, SlimeHero.transform.position.y);
        }
    }





    private void OnEnable()
    {
        PlayerPrefs.SetInt("CurrentHealth", 100);
    }
}
