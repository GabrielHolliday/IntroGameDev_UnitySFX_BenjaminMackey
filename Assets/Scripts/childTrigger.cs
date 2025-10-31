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
    public bool special;
    void Start()
    {
        localLight = gameObject.GetComponentInChildren<Light>();
        localLight.enabled = false;
        manager = transform.parent.GetComponent<TriggerManager>();
    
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
                    manager.RelayAffect(affectID, true, special);
                }
                else
                {
                    localLight.enabled = false;
                    manager.RelayAffect(affectID, false, special);
                }
                on = !on;
            }
            else
            {
                localLight.enabled = true;
                manager.RelayAffect(affectID, true, special);
            }
            
        }
    }

    private void OnTriggerExit(UnityEngine.Collider collision)
    {
        if (manager != null && affectID != 0 && toggle == false)
        {
            localLight.enabled = false;
            manager.RelayAffect(affectID, false, special);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
