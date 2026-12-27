using System.Collections.Generic;
using UnityEngine;

public class MainScreenThings : MonoBehaviour
{
    public GameObject TextBox;
    public GameObject KeyItemDisplay;

    //Audio Player
    public AudioSource AS;

    //The SpriteRenderer that draws the collected item
    public SpriteRenderer KeyItemPopUp;

    //The SpriteRenderer that draws the background
    //public SpriteRenderer Background;

    //A list of all the Key Item Sprites
    public Sprite KeyBasket;
    public Sprite KeyBread;
    public Sprite KeyPie;
    public Sprite KeyMeat;
    public Sprite KeyCheese;
    public Sprite KeyFruitBowl;
    public Sprite KeySalad;
    public Sprite KeyJamJar;
    public Sprite KeyLemonade;

    //List of sound clips
    public List<AudioClip> SoundEffects;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TextBox.SetActive(false);
        KeyItemDisplay.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
