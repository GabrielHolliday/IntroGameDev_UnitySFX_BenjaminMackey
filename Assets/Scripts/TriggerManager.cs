using System;
using System.Collections.Generic;
using UnityEngine;

public class TriggerManager : MonoBehaviour
{

    public AudioManager audioScript;

 

    public void RelayAffect(int affectID, bool enter)//stuff
    {
        switch(affectID)
        {
            case 1: //track1 play
                Debug.Log("track1 playing");
                break;
            case 2: //track2 play
                Debug.Log("track2 playing");
                break;
            case 3: //track3 play 
                Debug.Log("track3 playing");
                break;
            case 4: //play/pause
                Debug.Log("Play/Pause");
                break;
            case 5: //air horn
                Debug.Log("airHorn");
                break;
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
