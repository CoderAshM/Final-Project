using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionScript : MonoBehaviour
{
    public bool PlayerInRange = false;
    public bool QuestActive = false;
    public List<DialogueLine> Lines;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerInRange == true)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                PlayerScript.Player_Movement_Enabled = false;
                Debug.Log("Interaction test successful");
                Camera.main.GetComponent<MainScreenThings>().PlayLines(Lines);
                
            }
        }


    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            PlayerInRange = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            PlayerInRange = false;
        }
    }

}
