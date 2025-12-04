using UnityEngine;

public class TrashInfoDisplay : MonoBehaviour
{
    public GameObject infoCanvas;

    public void Show()
    {
        infoCanvas.SetActive(true);
    }

    public void Hide()
    {
        infoCanvas.SetActive(false);
    }
}
