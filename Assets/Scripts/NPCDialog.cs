using UnityEngine;

public class NPCDialog : MonoBehaviour
{
    public string[] whatsBroYapping;
    public string npcName;
    public KeyCode grab;
    private bool playerInProximity = false;

    void Update()
    {
        if (playerInProximity && OVRInput.Get(OVRInput.Axis1D.PrimaryHandTrigger) !=0 )
        {
            if (!DialogManager.Instance.yapPanel.activeSelf)
            {
                DialogManager.Instance.StartYapping(whatsBroYapping, npcName);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) playerInProximity = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInProximity = false;
        }
    }
}

