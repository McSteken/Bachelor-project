using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject OptionsPanel;
    [SerializeField] GameObject MainMenuPanel;
    [SerializeField] GameObject ArucoCanvas;
    [SerializeField] GameObject MainCanvas;

    public void PlayGame()
    {
       // ArucoCanvas.SetActive(false);
        MainCanvas.SetActive(true);
        SceneManager.LoadSceneAsync(1);
    }

    public void OpenOptions()
    {
        MainMenuPanel.SetActive(false);
        OptionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        OptionsPanel.SetActive(false);
        MainMenuPanel.SetActive(true);
    }

    public void Calibrate()
    {
        ArucoCanvas.SetActive(true);
        MainCanvas.SetActive(false);

    }

    public void OnDigitalCardCheck(GameObject checkbox)
    {
        if (checkbox.GetComponent<Toggle>().isOn)
        {
            PlayerPrefs.SetInt("digitalCards", 1);
        }
        else
        {
            PlayerPrefs.SetInt("digitalCards", 0);
        }
    }
}
