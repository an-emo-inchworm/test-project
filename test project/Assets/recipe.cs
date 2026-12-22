using System;

[Serializable]
public class Recipe
{
    //where each item should go on the crafting grid
    public string[] pattern;
    //what this recipe actually yields
    public string result;

    public Recipe(string[] pattern, string result){
        this.pattern = pattern;
        this.result = result;
    }
}