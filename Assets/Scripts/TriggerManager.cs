using System;
using System.Collections.Generic;
using UnityEngine;

public class TriggerManager : MonoBehaviour
{

    public AudioManager audioScript;

 

    public void RelayAffect(int affectID, bool enter, bool special)//stuff
    {
        if ( special)
        {
            audioScript.Pause(enter);
        }
        else
        {
            audioScript.setActive(affectID, enter);
        }
            

    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
