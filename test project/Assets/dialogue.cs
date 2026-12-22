using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class dialogue : MonoBehaviour
{
    public static dialogue Instance;
    //panel for the text
    public GameObject panel;
    public TMP_Text text;
    //choice buttons
    public Button[] buttons;
    //delay between words
    public float delay = 0.15f;
    public bool isOpen = false;
    private Coroutine c;

    void Awake()
    {
        Instance = this;
        //dont want thie dialogue box to show up immediately
        panel.SetActive(false);
    }

    public void show(string[] messages, params DialogueChoice[] choices)
    {
        //makes sure only one corouting (textbox being displayed) at once, if one is already active dont do anything
        if(c != null){
            StopCoroutine(c);
        }

        isOpen = true;
        panel.SetActive(true);

        //unlock the cursor so the player can use their mouse to select choices
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //clears previous text from any orevious conversations
        text.text = "";
        //sets each choice button from previous to be inactive
        foreach (Button item in buttons)
        {
            item.gameObject.SetActive(false);
        }
        //starts showing the message being disolayed, cant do anything until it finishes
        c = StartCoroutine(TypeDialogue(messages, choices));
    }

    IEnumerator TypeDialogue(string[] messages, DialogueChoice[] choices)
    {
        for(int j = 0; j < messages.Length; j++)
        {
            text.text = "";

            //splits the words by spaces so each word shows up one after the other
            string[] words = messages[j].Split(' ');

            for(int i = 0; i < words.Length; i++){
                //shows each word individually
                text.text += words[i];
                //add a space between each word unless its the last word
                if(i < words.Length - 1){
                    text.text += ' ';
                    yield return new WaitForSecondsRealtime(delay);
                }
            }
            //when all words are done showing, pause until the player clicks again
            if(j < messages.Length - 1)
            {
                yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
            }
        }
        //if there are dialogue options, show them. otherwise, hide the box
        if(choices.Length > 0)
        {
            ShowChoices(choices);
            c = null;
        }
        else
        {
            yield return new WaitUntil(() => Input.GetMouseButtonDown(0));
            c = null;
            hide();
        }
    }

    void ShowChoices(DialogueChoice[] choices)
    {
        //makes cursor visible so you can click on options
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            //sinces buttons are reused, get rid of previous listeners it was assigned to
            button.onClick.RemoveAllListeners();
            if (i < choices.Length){
                DialogueChoice choice = choices[i];
                button.gameObject.SetActive(true);
                //sets choice text
                button.GetComponentInChildren<TMP_Text>().text = choice.text;
                //what happens when you click on that button
                button.onClick.AddListener(() =>
                {
                    choice.action.Invoke();
                });
            }
            else
            {
                //sometimes not all buttons will be assigned to something if there are less choices
                button.gameObject.SetActive(false);
            }
        }
    }
    //hides dialogue
    public void hide()
    {
        if (c != null)
        {
            //stops text from generating
            StopCoroutine(c);
            c = null;
        }

        isOpen = false;

        panel.SetActive(false);
        //locks cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}