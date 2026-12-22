using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class inventoryUI : MonoBehaviour
{
    public TMP_Text fire;
    public TMP_Text leaf;

    void Update()
    {
        //constatnly checks for updates on item counts. If there is a change, update it 
        fire.text = "Fire: " + inventory.Instance.getCount("fire");
        leaf.text = "Leaf: " + inventory.Instance.getCount("leaf");
    }
}
