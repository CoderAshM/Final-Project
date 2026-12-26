using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    //Text Component
    public TextMeshPro Text;

    //A list of all the lines of dialogue
    //DialogueLine is a custom class at the bottom of this script
    public List<DialogueLine> Lines;
    //Which line of dialogue am I currently on?
    public int Index = 0;


    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        Debug.Log(currentScene.name);
        /*
        if (currentScene.name == "Intro Scene" || currentScene.name == "Outro Scene")
        {

        }
        else
        {

        }
        */

            //Here I make sure to imprint the first line of dialogue
            //on the text/sprite renderers
            ImprintLine();
    }

    private void Update()
    {
        //If I hit space. . .
        if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.xKey.wasPressedThisFrame)
        {
            //Set the current line of dialogue to the next one
            Index++;
            //And redo all the text and art to match it
            ImprintLine();
        }
    }

    //Makes all the text and art match the dialogue line we're currently on
    public void ImprintLine()
    {
        //If we've hit the end of the script. . .
        if (Index >= Lines.Count)
        {
            //End the game
            //if (currentScene.name == "Intro Scene")
            //{
            SceneManager.LoadScene("Main Game");
            return;
            //}

            /*
            if (currentScene.name == "Main Game")
            {
                SceneManager.LoadScene("Outro Scene");
                return;
            }
            */
        }

        //Find which line of dialogue we're currently on
        DialogueLine current = Lines[Index];
        //Set the text to match that line's dialogue text
        Text.text = current.Text;

    }
}

//This line makes a class appear in the Unity Inspector
//when used as a variable type
[System.Serializable]
public class DialogueLine
{
    //A custom class that just records dialogue, a character, and a background
    //Think of it almost like a Vector3, but for story instead of position
    public string Text;
}
