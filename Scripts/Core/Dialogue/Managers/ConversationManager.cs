using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine;
using System.Collections;

namespace DIALOGUE
{
    public class ConversationManager
    {
        // Start is called once
        private DialogueSystem dialogueSystem => DialogueSystem.instance;
        private Coroutine process = null;
        public bool isRunnig => process != null;

        private TextArchitect architect = null;

        private bool userPrompt = false;

        public ConversationManager(TextArchitect architect){
            this.architect = architect;
            dialogueSystem.onUserPrompt_Next += OnUserPrompt_Next;
        }

        private void OnUserPrompt_Next(){
            userPrompt = true;
        }
        public void StartConversation(List<string> conversation){
            StopConversation();

            process = dialogueSystem.StartCoroutine(RunningConverstion(conversation));
        }
        public void StopConversation(){
            if(!isRunnig){
                return;
            }

            dialogueSystem.StopCoroutine(process);
            process = null;
        }

        IEnumerator RunningConverstion(List<string> conversation){
            for(int i = 0; i < conversation.Count; i++){

                if(string.IsNullOrWhiteSpace(conversation[i])){
                    continue;
                }

                DIALOGUE_LINE line = DialogueParser.Parse(conversation[i]);

                //show dialogue
                if(line.hasDialogue){
                    yield return Line_RunDialogue(line);
                }

                if(line.hasCommands){
                    yield return Line_RunCommands(line);

                }

            }
        }

        IEnumerator Line_RunDialogue(DIALOGUE_LINE line){
            if(line.hasSpeaker){
                dialogueSystem.ShowSpeakerName(line.speaker);
            }else{
                dialogueSystem.HideSpeakerName();
            }

            //build dialogue
            yield return BuildDialogue(line.dialogue);

            //wait for user input
            yield return WaitForUserInput();
        }

        IEnumerator Line_RunCommands(DIALOGUE_LINE line){
            Debug.Log(line.commands);
            yield return null;
        }

        IEnumerator BuildDialogue(string dialogue){
            architect.Build(dialogue);

            while(architect.isBuilding){

                if(userPrompt){
                    if(!architect.hurryUp){
                        architect.hurryUp = true;
                    }else{
                        architect.ForceComplete();
                    }
                    userPrompt = false;
                }
                yield return null;
            }
        }

        IEnumerator WaitForUserInput(){
            while(!userPrompt){
                yield return null;
            }

            userPrompt= false;
        }

    }
}
