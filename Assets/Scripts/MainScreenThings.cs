using UnityEngine;

public class MainScreenThings : MonoBehaviour
{
    public GameObject TextBox;
    public GameObject KeyItemDisplay;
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
