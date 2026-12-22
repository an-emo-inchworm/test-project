using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class craftingUI : MonoBehaviour
{
    public static craftingUI Instance;
    public GameObject panel;
    //each 'crafting grid' an item can enteris a slotbutton
    public Button[] slotButtons;
    //get the output item from here
    public Button output;
    //closes this panel
    public Button close;
    public bool isOpen = false;
    public TMP_Text selectedText;
    //the item that is selected
    private string selectedItem = "";
    //checks what item is in each button slot and if it matches the recipe formula
    private string[] slots = new string[9];
    //recipe formula
    private List<Recipe> recipes = new List<Recipe>()
    {
      //recipe for the potion, if you want to add more recipes just add a comma and list them down here
        new Recipe(
            new string[]{
                "",     "leaf", "",
                "fire", "",     "fire",
                "",     "",     ""
            },
            "potion"
        )
    };
    public Transform inventoryGrid;
    public Button inventoryButtonPrefab;
    void Awake(){
        Instance = this;
        panel.SetActive(false);
        inventoryGrid.gameObject.SetActive(false);
    }

    void Start(){
      for(int i = 0; i < slots.Length; i++){
        //initially, all slots are empty
        slots[i] = "";
        int index = i;
        //add a button assigned to each slot so the player can add items from their inventory to that slot
        slotButtons[i].onClick.AddListener(() => {
            ClickSlot(index);
        });
        //add a button to retrieve the crafted item and to close the panel
        output.onClick.AddListener(Craft);
        close.onClick.AddListener(Close);
    }
  }
  //opens this panel
    public void Open(){
        if(isOpen){
            return;
        }
        inventoryGrid.gameObject.SetActive(true);
        isOpen = true;
        panel.SetActive(true);

        //makes sure your mouse can move around
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        selectedItem = "";

        RefreshUI();
    }

    //selects the item in your inventory
    public void SelectItem(string item){
        selectedItem = item;
        selectedText.text = "Selected: " + selectedItem;
    }

    //manages inventory/crafting slot clicks
    public void ClickSlot(int index){
      //if there is an item in the crafting slot (if you click on it, it means you want to withdraw that
      // item and put it back in your inventory)
        if(slots[index] != ""){
          //add that item back into your inventory
            inventory.Instance.add(slots[index]);
            //resets that crafting slot to be empty
            slots[index] = "";
        } 
        //this means the crafting slot is empty (want to add item from your inventory to that slot)
        else if(selectedItem != ""){
          //remove item from your inventory and add it to the crafting slot
            if(inventory.Instance.remove(selectedItem)){
                slots[index] = selectedItem;
            }
        }

        RefreshUI();
    }

    //checks if the recipe is created
    public Recipe CheckRecipe(){
      //goes through every recipe in the recipe list to find a match
        foreach(Recipe recipe in recipes){
            bool match = true;
            //checks each slot for each recipe to make sure each item in the slot matches that in the recipe
            for(int i = 0; i < slots.Length; i++){
                if(slots[i] != recipe.pattern[i]){
                    match = false;
                    break;
                }
            }
            if(match){
                return recipe;
            }
        }

        return null;
    }

    //sees if the recipe is correct and you can get an output
    public void Craft(){
        if(!isOpen){
            return;
        }
        //fidn the recipe from the recipe list this output matches
        Recipe matchedRecipe = CheckRecipe();

        if(matchedRecipe == null){
            return;
        }

        //resets everything once you get the output
        for(int i = 0; i < slots.Length; i++){
            slots[i] = "";
        }
        //add this output to your inventiry
        inventory.Instance.add(matchedRecipe.result);

        RefreshUI();
    }
    
    //refreshes inventory
    public void RefreshInventory(){
        foreach(Transform child in inventoryGrid){
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        Dictionary<string, int> items = inventory.Instance.getAllItems();

        int index = 0;
        //readds a button to each item still in inventory
        foreach(KeyValuePair<string, int> item in items){
            if(item.Value <= 0){
                continue;
            }

            Button button = Instantiate(inventoryButtonPrefab, inventoryGrid);

            RectTransform rect = button.GetComponent<RectTransform>();

            //positioning each button, feel free to mess around with the values
            //anchors to top left of the screen
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            //button is pivoted at top left
            rect.pivot = new Vector2(0, 1);
            //button size
            rect.sizeDelta = new Vector2(100, 50);
            //the first value determines how spaced apart the buttons are, the second determines the y axis the button appears in
            rect.anchoredPosition = new Vector2(index * 500, -1300);

            string itemName = item.Key;

            button.GetComponentInChildren<TMP_Text>().text = itemName + " x" + item.Value;
            //creates interact buttons for each item in the inventory
            button.onClick.AddListener(() => {
                SelectItem(itemName);
            });

            index++;
        }
}

    //refreshs the crating UI
    public void RefreshUI(){
      //makes each text for the selected item that of what is actally enetered into that slot
        for(int i = 0; i < slots.Length; i++){
            slotButtons[i].GetComponentInChildren<TMP_Text>().text = slots[i];
        }

        //if the selected item no longer exists in player inventory, remove it
        if(selectedItem != "" && !inventory.Instance.hasItem(selectedItem)){
            selectedItem = "";
        }

        //text showing what you have currently selected
        selectedText.text = "Selected: " + (selectedItem == "" ? "None" : selectedItem);

        RefreshInventory();

        Recipe matchedRecipe = CheckRecipe();

        //change the output text to the recipe you just crafted
        if(matchedRecipe != null){
            output.GetComponentInChildren<TMP_Text>().text = matchedRecipe.result;
            output.interactable = true;
        } else {
            output.GetComponentInChildren<TMP_Text>().text = "";
            output.interactable = false;
        }
    }

    //closes the crafting panel (exit button)
    public void Close(){
      //makes sure all the items you added into the crafting slots goes back into your inventory
        for(int i = 0; i < slots.Length; i++){
            if(slots[i] != ""){
                inventory.Instance.add(slots[i]);
                slots[i] = "";
            }
        }
        inventoryGrid.gameObject.SetActive(false);
        //gets rid of everything selected
        selectedItem = "";
        isOpen = false;

        panel.SetActive(false);

        //locks the cursor again
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
