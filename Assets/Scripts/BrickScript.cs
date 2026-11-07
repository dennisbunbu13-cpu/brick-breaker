using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickScript : MonoBehaviour
{
    public int health;

    private Color[] colors ={
        new(1,0,0),//red
        new(1.05.)
    }
    void Start()
    {
        GetComponent<Render>().material.color=colors[health-1];
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
