using UnityEngine;
using TMPro;
namespace DIALOGUE
{
    [System.Serializable]
    public class DialogueContainer
    {
        public GameObject root;
        //below might cause issues
        public NameContainer nameContainer = new NameContainer();
        public TextMeshProUGUI dialogueText;

    }
}
