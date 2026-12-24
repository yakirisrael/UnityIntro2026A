using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public int score = 70;
    
    public TextMeshProUGUI scoreTxt;
    public Slider healthBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {

        scoreTxt.text = "Score: " + score;
    }

    public void QuitButtonClicked()
    {
        EditorApplication.isPlaying = false;
    }
}
