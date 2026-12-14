using TMPro;
using UnityEngine;

public class DialogueLines : MonoBehaviour
{
    [SerializeField] string[] timelineTextLines;
    [SerializeField] TMP_Text dialogueText;

    int currentTimeLine=0;
    public void nextDialogueLine()
    {
        currentTimeLine++;
        dialogueText.text=timelineTextLines[currentTimeLine];
    }
}
