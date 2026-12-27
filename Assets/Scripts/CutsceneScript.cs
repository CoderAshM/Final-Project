using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CutsceneScript : MonoBehaviour

{
    //Modified code from Simple Games Assignment DialogueManager Script

    //Text Component
    public TextMeshPro Text;
    public List<DialogueLine> Lines;
    //Which line of dialogue am I currently on?
    public int Index = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Checking Scene
        Scene currentScene = SceneManager.GetActiveScene();
        Debug.Log(currentScene.name);



        //Here I make sure to imprint the first line of dialogue
        //on the text/sprite renderers
        ImprintLine();
    }

    // Update is called once per frame
    private void Update()
    {
        //If I hit space. . .
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            //Set the current line of dialogue to the next one
            Index++;
            //And redo all the text and art to match it
            ImprintLine();
        }
    }
    public void ImprintLine()
    {
        //If we've hit the end of the script. . .
        if (Index >= Lines.Count)
        {
            Scene currentScene = SceneManager.GetActiveScene();

            if (currentScene.name == "Intro Scene")
            {
                //Next Scene
                SceneManager.LoadScene("Main Game");
                return;
            }
            if (currentScene.name == "Outro Scene")
            {
                SceneManager.LoadScene("Intro Scene");
                return;
            }
        }

        //Find which line of dialogue we're currently on
        DialogueLine current = Lines[Index];
        //Set the text to match that line's dialogue text
        Text.text = current.CutsceneText;
    }
    [System.Serializable]
    public class DialogueLine
    {
        //A custom class that just records dialogue, a character, and a background
        //Think of it almost like a Vector3, but for story instead of position
        public string CutsceneText;
    }
}
