using UnityEngine;

public class IntroVoice : MonoBehaviour
{
    public AudioClip introClip;
    private AudioSource source;

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
    }

    private void Start()
    {
        if (introClip != null)
        {
            source.PlayOneShot(introClip);
        }
        else
        {
            Debug.LogError("Intro ses klibi atanmadý!");
        }
    }
}
