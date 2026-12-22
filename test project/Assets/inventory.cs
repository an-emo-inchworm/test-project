using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class inventory : MonoBehaviour
{
    //instance of an inventory
    public static inventory Instance;
    //maps the item name to the amount of that object the player has (etc the player has two fire objects -> fire:2)
    public Dictionary<string, int> map = new Dictionary<string, int>();

    void Awake()
    {
        Instance = this;
    }

    //adds one object of name item to the inventory
    public void add(string item)
    {
        //if the player currently has at least one of this item in their inventory, add one more to that count
        if(map.ContainsKey(item)){
            map[item]++;
        } else {
            //otherwise this is the first object of name item that the player picks up, so add that to the map with the value 1 since 
            //theres only one of them
            map.Add(item, 1);
        }
    }
    //returns true if this item exists in the inventory, false otherwise
    public bool hasItem(string item){
        if(map.ContainsKey(item)){
            return true;
        }
        return false;
    }

    //given the name of an object, return how many items of that name the player currently has in their inventory
    public int getCount(string item)
    {
        //gives current count of amount of items of name item the player has
        if(map.ContainsKey(item)){
            return map[item];
        } else {
            //otherwise the player has no item of that name, so return 0
            return 0;
        }
    }

    public bool remove(string item){
        //does nothing if theres nthing to remove
        if(!hasItem(item)){
            return false;
        }
        //one less of this item in the inventory
        map[item]--;
        //if none of this item exists in inventory, get rid of it completely
        if(map[item] == 0){
            map.Remove(item);
        }
        return true;
    }
    //returns all the items currently in the inventory
    public Dictionary<string, int> getAllItems(){
        return new Dictionary<string, int>(map);
    }
}
