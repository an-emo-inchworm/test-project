using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible : MonoBehaviour, IInteractable
{
    public string itemName;

    //if the player interacts with it, add it to the current inventory instance the player has open
    public void Interact()
    {
        inventory.Instance.add(itemName);
        //remove this object since you dont want to be able to spamclick it
        Destroy(gameObject);
    }

    //if the player walks into item, collect it
    void OnTriggerEnter(Collider other)
    {
    if (other.CompareTag("Player"))
    {
        Interact();
    }
}
}
