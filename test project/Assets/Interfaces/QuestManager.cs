using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;
    private Dictionary<string, int> quests = new Dictionary<string, int>();

    void Awake(){
        Instance = this;
    }

    public void StartQuest(string quest){
        //0 means not started
        if(getQuestStatus(quest) == 0){
            //1 means in progress
            quests[quest] = 1;
        }
    }

    public void CompleteQuest(string quest){
        if(getQuestStatus(quest) == 1){
            //2 means completed
            quests[quest] = 2;
        }
    }

    //returns if a quest is not started, in progress, or completed
    public int getQuestStatus(string quest){
        if(quests.ContainsKey(quest)){
            return quests[quest];
        }
        return 0;
    }
}