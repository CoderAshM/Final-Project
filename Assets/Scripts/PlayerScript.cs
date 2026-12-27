using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PlayerScript : MonoBehaviour
{
    public Rigidbody2D RB;

    public float Speed = 5;
    public static bool Player_Movement_Enabled = true;
    public bool Win_Condition_Met = false;
    public bool Room_Condition_Met = false;

    public List<bool> Key_Items_Unlocked;
    public List<string> Key_Item_Names;

    void Start()
    {
        transform.position = new Vector2(0, 0);
        Player_Movement_Enabled = true;
        Win_Condition_Met = false;
        Room_Condition_Met = false;
    }

    void Update()
    {
        Vector2 vel = new Vector2(0, 0);

        if (Player_Movement_Enabled == true)
        {
            if (Keyboard.current.rightArrowKey.isPressed && !Keyboard.current.leftArrowKey.isPressed)
            {
                vel.x = Speed;
            }

            else if (Keyboard.current.leftArrowKey.isPressed && !Keyboard.current.rightArrowKey.isPressed)
            {
                vel.x = -Speed;
            }

            else if (Keyboard.current.upArrowKey.isPressed && !Keyboard.current.downArrowKey.isPressed)
            {
                vel.y = Speed;
            }

            else if (Keyboard.current.downArrowKey.isPressed && !Keyboard.current.upArrowKey.isPressed)
            {
                vel.y = -Speed;
            }

            RB.linearVelocity = vel;
        }
        if (Player_Movement_Enabled == false)
        {
            RB.linearVelocity = new Vector2(0,0);
        }



    }
}
