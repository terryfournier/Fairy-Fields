using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Xp_Bar : MonoBehaviour
{
    public float xp = 0;
    public float maxXp = 100;
    public int currentLevel = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.transform.localScale = new Vector3(xp / maxXp, 1, 1);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButton(0))
        {
            Debug.Log("xp increasing");
            xp +=10;

            if(maxXp <= xp)
            {
                xp -= maxXp;

                currentLevel++;

                maxXp = 100+((1.0f/16.0f)* (currentLevel* currentLevel))*10;
            }

            this.transform.localScale = new Vector3(xp/maxXp, 1, 1);
        }
    }
}
