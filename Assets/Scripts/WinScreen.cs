using OpenCvSharp.Demo;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    public GameObject WinScreenCanvas;
    public TextMeshProUGUI WinTextLeft;
	public TextMeshProUGUI WinTextRight;
	public TextMeshProUGUI timeText;
    [SerializeField] GameObject ArucoCanvas;

    private GameObject[] towers;
    private int LeftTowers;
    private int RightTowers;

    int seconds = 0;
    float timeLeft = 300.0f;


    [SerializeField] AudioClip winMusic;
    [SerializeField] AudioClip clockTickingSound;
    [SerializeField] AudioSource audioSource;

    [SerializeField] AudioSource musicAudioSource;

    // Start is called before the first frame update
    void Start()
    {
        LeftTowers = 3; 
        RightTowers = 3;
    }

    // Update is called once per frame
    void Update()
    {
        timeLeft -= Time.deltaTime;
        seconds = (int)timeLeft;

        if (timeLeft < 10f && timeLeft > 0f && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(clockTickingSound);
        }

        timeText.text = seconds.ToString();

        CheckTowersLeft();

        ActivateWinScreen();
    }

    void CheckTowersLeft()
    {
        towers = GameObject.FindGameObjectsWithTag("Tower");
        LeftTowers = 0;
        RightTowers = 0;

        for (int i = 0; i < towers.Length; i++)
        {
            AI_combat ai_combat = towers[i].GetComponent<AI_combat>();
            if (ai_combat.team == "Left")
            {
                LeftTowers++;
            }
            else
            {
                RightTowers++;
            }
        }
    }

    void ActivateWinScreen()
    {
        if (!WinScreenCanvas.activeSelf)
        {
            if (LeftTowers == 0)
            {
                musicAudioSource.Stop();
                audioSource.PlayOneShot(winMusic);

                WinScreenCanvas.SetActive(true);
                WinTextLeft.text = "You Lost! :(";
				WinTextRight.text = "You Won! :D";
				Time.timeScale = 0f;
            }
            else if (RightTowers == 0)
            {
                musicAudioSource.Stop();
                audioSource.PlayOneShot(winMusic);

                WinScreenCanvas.SetActive(true);
                WinTextLeft.text = "You Won! :D";
				WinTextRight.text = "You Lost! :(";
				Time.timeScale = 0f;
            }

            else if (timeLeft <= 0)
            {
                musicAudioSource.Stop();
                audioSource.PlayOneShot(winMusic);

                if (LeftTowers < RightTowers)
                {
                    WinScreenCanvas.SetActive(true);
					WinTextLeft.text = "You Lost! :(";
					WinTextRight.text = "You Won! :D";
					Time.timeScale = 0f;
                }
                else if (RightTowers < LeftTowers)
                {
                    WinScreenCanvas.SetActive(true);
					WinTextLeft.text = "You Won! :D";
					WinTextRight.text = "You Lost! :(";
					Time.timeScale = 0f;
                }
                else if (RightTowers == LeftTowers)
                {
                    WinScreenCanvas.SetActive(true);
					WinTextLeft.text = "It's a Tie! :|";
					WinTextRight.text = "It's a Tie! :|";
					Time.timeScale = 0f;
                }
            }


        }
    }

    public void PlayAgain()
    {
        Destroy(ArucoCanvas); // Om man inte explicit destroyar objektet hinner inte webbkameran stängas av och låter inte den användas i nästa scen.
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync(1);
    }

    public void GoToMainMenu()
    {
        Destroy(ArucoCanvas);

        Time.timeScale = 1f;
        
        SceneManager.LoadSceneAsync(0);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
