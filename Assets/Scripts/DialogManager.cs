using UnityEngine;
using System.Collections;
using TMPro;

public class DialogManager : MonoBehaviour
{
    public static DialogManager Instance;

    public GameObject yapPanel;
    public TextMeshProUGUI yapText;
    public TextMeshProUGUI nameText;

    public float wordSpeed = 0.03f;
    public float textCooldown = 0.2f;

    private string[] currentDialogue;
    private string currentNPCName;
    private int index;
    private Coroutine yapCoroutine;
    private bool isYapping;
    private bool canAdvance = true; // Gameboy Advance

    void Awake()
    {
        if (Instance != null) Destroy(gameObject);
        Instance = this;
        yapPanel.SetActive(false);
    }

    public void StartYapping(string[] dialogue, string npcName)
    {
        currentDialogue = dialogue;
        currentNPCName = npcName;
        index = 0;
        yapPanel.SetActive(true);
        yapText.text = "";
        nameText.text = currentNPCName;
        yapCoroutine = StartCoroutine(TypeSentence(dialogue[index]));
    }

    

    void NextLine()
    {
        if (index < currentDialogue.Length - 1)
        {
            index++;
            yapText.text = "";
            nameText.text = currentNPCName;
            yapCoroutine = StartCoroutine(TypeSentence(currentDialogue[index]));
        }
        else
        {
            StopYapping();
        }
    }

    IEnumerator TypeSentence(string sentence)
    {
        isYapping = true;
        yapText.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            yapText.text += letter;
            yield return new WaitForSeconds(wordSpeed);
        }
        isYapping = false;
    }

    void SkipYapping()
    {
        if (yapCoroutine != null)
            StopCoroutine(yapCoroutine);

        yapText.text = currentDialogue[index];
        isYapping = false;
    }

    IEnumerator YapCooldown()
    {
        canAdvance = false;
        yield return new WaitForSeconds(textCooldown);
        canAdvance = true;
    }

    public void StopYapping()
    {
        yapPanel.SetActive(false);
        StartCoroutine(YapCooldown());
    }
}
