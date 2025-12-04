using UnityEngine;

public enum TrashType
{
    Cam,
    Kağıt,
    Metal,
    Plastik
}
public class ÇöpItem : MonoBehaviour
{
    [SerializeField] TrashType trashType;
    public float çöpAdd;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("CamÇöpKutusu") && trashType == TrashType.Cam)
        {
            ÇöpScore.Instance.ÇöpAmount += çöpAdd;
            KirliOMetre.Instance.kirliometre -= çöpAdd;
            KirliOMetre.Instance.StateCheck();
            Destroy(gameObject);
        }

        if (collision.CompareTag("MetalÇöpKutusu") && trashType == TrashType.Metal)
        {
            ÇöpScore.Instance.ÇöpAmount += çöpAdd;
            KirliOMetre.Instance.kirliometre -= çöpAdd;
            KirliOMetre.Instance.StateCheck();
            Destroy(gameObject);
        }

        if (collision.CompareTag("PlastikÇöpKutusu") && trashType == TrashType.Plastik)
        {
            ÇöpScore.Instance.ÇöpAmount += çöpAdd;
            KirliOMetre.Instance.kirliometre -= çöpAdd;
            KirliOMetre.Instance.StateCheck();
            Destroy(gameObject);
        }

        if (collision.CompareTag("KağıtÇöpKutusu") && trashType == TrashType.Kağıt)
        {
            ÇöpScore.Instance.ÇöpAmount += çöpAdd;
            KirliOMetre.Instance.kirliometre -= çöpAdd;
            KirliOMetre.Instance.StateCheck();
            Destroy(gameObject);
        }
    }
}
