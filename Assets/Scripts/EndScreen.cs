using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.IO;
using System.Linq;

public class EndScreen : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    public TMP_InputField inputField;
    private string filePath = Application.dataPath + "/SaveData.txt";

    void Start() {
        textDisplay.text = "Your Time: " + Timer.timeElapsed + "s";
    }

    public void GoToMenu() {
        if(inputField.text != "" && inputField.text.Contains(",") == false) {
            WriteToSaveFile();
            SceneManager.LoadScene(0);
        }
    }

    public void WriteToSaveFile() {
        string textToWrite = inputField.text + "," + Timer.timeElapsed;
        if(!File.Exists(filePath)) {
            File.WriteAllText(filePath, textToWrite);
        } else {
            using (var writer = new StreamWriter(filePath, true)) {
                writer.WriteLine(textToWrite);
            }
        }
    }
}
