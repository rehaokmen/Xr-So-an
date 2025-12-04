using UnityEngine;

public class ÇöpScore : MonoBehaviour
{
    public float ÇöpAmount;
    public static ÇöpScore Instance { get; private set; }

    public float camAtık;
    public float kağıtAtık;
    public float metalAtık;
    public float plastikAtık;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

    }
    void Update()
    {
        Debug.Log(ÇöpAmount);
        Debug.LogError(new Vector2(camAtık, metalAtık));
        Debug.LogError("cam, metal");
        Debug.LogError(new Vector2(kağıtAtık, plastikAtık));
        Debug.LogError("kağıt, plastik");

    }
}