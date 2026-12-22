using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class crafter : MonoBehaviour, IInteractable
{
    public void Interact(){
        craftingUI.Instance.Open();
    }
}
