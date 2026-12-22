using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class DialogueChoice
{
    public string text;
    public Action action;

    public DialogueChoice(string text, Action action)
    {
        this.text = text;
        this.action = action;
    }
}