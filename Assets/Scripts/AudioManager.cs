using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<AudioSource> tracks = new List<AudioSource>();
    void Start()
    {
        
        double time = AudioSettings.dspTime + 1;
        for (int i = 0; i < transform.childCount; i++)
        {
            tracks.Add(transform.GetChild(i).GetComponent<AudioSource>());
            transform.GetChild(i).GetComponent<AudioSource>().PlayScheduled(time);
        }

    }

    public void Pause(bool on)
    {
        for (int i = 0; i < 3; i++)
        {
            if(on) tracks[i].Pause();
            else tracks[i].UnPause();

        }
    }

    public void setActive(int index, bool on)
    {
        if(index <= 3)
        {
            if (on) tracks[index - 1].volume = 1;
            else tracks[index - 1].volume = 0;
        }
        else if (on)
        {
            tracks[index - 1].volume = 1;
            tracks[index - 1].Play();
        }
        else if (!on)
        {
            tracks[index - 1].Stop();
        }
        

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
