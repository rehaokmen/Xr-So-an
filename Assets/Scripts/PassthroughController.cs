using UnityEngine;
using Oculus;

public class PassthroughController : MonoBehaviour
{
    private OVRPassthroughLayer passthrough;

    [Range(-1f, 1f)]
    public float minBrightness = -0.5f;
    [Range(-1f, 1f)]
    public float maxBrightness = 0.5f;

    private void Start()
    {
        passthrough = GetComponent<OVRPassthroughLayer>();
        if (passthrough == null)
        {
            Debug.LogError("OVRPassthroughLayer bulunamadý!");
        }
    }

    private void Update()
    {
        float ratio = 1f - (KirliOMetre.Instance.kirliometre / KirliOMetre.Instance.totalTrash);
        float brightness = Mathf.Lerp(minBrightness, maxBrightness, ratio);

        passthrough.colorMapEditorBrightness = brightness;
    }
}
