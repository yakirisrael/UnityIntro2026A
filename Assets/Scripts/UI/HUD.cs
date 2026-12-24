using TMPro;
using UnityEditor;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public int score = 70;
    
    public TextMeshProUGUI scoreTxt;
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
