using UnityEngine;
public enum LevelState
{
    GoodFuture,
    Present,
    BadFuture
}

public class KirliOMetre : MonoBehaviour
{
    public LevelState zone;
    public static KirliOMetre Instance { get; private set; }

    public float kirliometre = 0f;
    public float totalTrash = 1000f;
    public float GFTreshold = 300f;
    public bool levelEnd = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        kirliometre = totalTrash;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.LogWarning(zone);
        Debug.LogWarning(kirliometre);
    }

    public void StateCheck()
    {
        if (kirliometre <= GFTreshold)
        {
            zone = LevelState.GoodFuture;
        }
        else if (levelEnd)
        {
            zone = LevelState.BadFuture;
        }
        else
            zone = LevelState.Present;
    }
}
