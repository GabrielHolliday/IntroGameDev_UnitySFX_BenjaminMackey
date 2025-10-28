using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class TinyTrigger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private TriggerManager manager;
    public int affectID;
    private Light localLight;
    public bool toggle;
    private bool on = false;
    void Start()
    {
        localLight = gameObject.GetComponentInChildren<Light>();
        localLight.enabled = false;
        manager = gameObject.GetComponentInParent<TriggerManager>();
    
    }

    private void OnTriggerEnter(UnityEngine.Collider collision)
    {
        
        if (manager != null && affectID != 0)
        {
            if(toggle == true )
            {
                if(on == false)
                {
                    localLight.enabled = true;
                    manager.RelayAffect(affectID, true);
                }
                else
                {
                    localLight.enabled = false;
                    manager.RelayAffect(affectID, false);
                }
                on = !on;
            }
            else
            {
                localLight.enabled = true;
                manager.RelayAffect(affectID, true);
            }
            
        }
    }

    private void OnTriggerExit(UnityEngine.Collider collision)
    {
        if (manager != null && affectID != 0 && toggle == false)
        {
            localLight.enabled = false;
            manager.RelayAffect(affectID, false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
