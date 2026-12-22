using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class npc : MonoBehaviour, IInteractable
{
    public string questID = "potion";

    public void Interact(){
        //if quest is completed
        if (QuestManager.Instance.getQuestStatus(questID) == 2){
            dialogue.Instance.show(
                new string[]{"Thank you again!"}
            );
            return;
        }
        //give intro monologue if not started yet
        if(QuestManager.Instance.getQuestStatus(questID) == 0){
            startIntro();
            return;
        }
        if(inventory.Instance.hasItem("potion")){
                dialogue.Instance.show(
                new string[]{"Is that the potion?"},
                new DialogueChoice("Yes, here you go.", CompleteQuest),
                new DialogueChoice("I'll give it to you later.", EndDialogue)
            );
            return;
        } else {
            dialogue.Instance.show(
                new string[]{"two fire and one leaf"}
            );
            return;
        }
    }

    void startIntro(){
        dialogue.Instance.show(
            new string[]
            {
                "Hi please help me make a potion",
                "Please please please please please please please please"
            },

            new DialogueChoice("Sure", AcceptQuest),
            new DialogueChoice("Maybe later", EndDialogue),
            new DialogueChoice("no", Die)
        );
    }

    void AcceptQuest(){
        QuestManager.Instance.StartQuest(questID);
        dialogue.Instance.show(
            new string[]
            {
                "Collect two fire and one leaf, then craft it using the crating tables",
            }
        );
    }

    void EndDialogue(){
        dialogue.Instance.hide();
    }

    void CompleteQuest(){
        QuestManager.Instance.CompleteQuest(questID);
        dialogue.Instance.show(
            new string[]{
                "Thanks!"
            }
        );
    }

    void Die(){
        dialogue.Instance.hide();
        Destroy(gameObject);
    }
}