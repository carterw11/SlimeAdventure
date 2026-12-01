using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.IO;
using System.Linq;

public class MainMenu : MonoBehaviour
{
    private string filePath = Application.dataPath + "/SaveData.txt";
    Dictionary<string, float> scores = new Dictionary<string, float>();
    public TextMeshProUGUI textDisplay;

    public void StartGame() {
        Timer.ResetTime();
        GameStatMgr.ResetStats();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void QuitGame() {
        Application.Quit();
    }

    public void ReadSaveData() {
        scores = new Dictionary<string, float>();
        string[] lines = File.ReadAllLines(filePath);

        textDisplay.text = "";

        for(int i = 0; i < lines.Length; i++) {
            textDisplay.text += lines[i].Split(",")[0] + " - " + lines[i].Split(",")[1] + "s\n";
        }
    }
}
