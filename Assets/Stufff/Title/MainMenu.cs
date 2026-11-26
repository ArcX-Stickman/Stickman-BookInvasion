using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Animator Stickman;

    public bool CanTransition;
    public bool Story;
    public GameObject Selection1;
    public GameObject Selection2;
    public JustAShootSFX StickManager;
    public bool DesktopGo;
    public GameObject ResetButton;
    public GameObject Settings_Menu;

    // UI stuff
    public Image BlackSqaure;
    public TextMeshProUGUI Text1;
    public TextMeshProUGUI Text2;

    private void Start()
    {
        Selection2.gameObject.SetActive(false);
        CanTransition = false;
    }

    private void Update()
    {
        if (CanTransition && Story)
        {
            SceneManager.LoadScene(1);
        }

        if(CanTransition && DesktopGo)
        {
            Application.Quit();
        }
    }

    public void PlayGame()
    {
        StickManager.Fadeactive = true;
        Story = true;
        Click();
        
        
    }

    public void Settings()
    {
        StartCoroutine(ShowSettings());
    }
    public IEnumerator ShowSettings()
    {
        Click();

        Selection1.gameObject.SetActive(false);
        Selection2.gameObject.SetActive(false);
        float temp2 = 23123123;
        while(BlackSqaure.color.a >= 0 && Text1.color.a >= 0 || Text1.color.a >= 0 || BlackSqaure.color.a >= 0)
        {
            float temp = BlackSqaure.color.a;
            temp -= 10 * Time.fixedUnscaledDeltaTime;
            BlackSqaure.color = new Color(0,0,0,temp);

            temp2 = Text1.color.a;
            temp2 -= 10 * Time.fixedUnscaledDeltaTime;
            Text1.color = new Color(255, 255, 255, temp2);
            Text2.color = new Color(255, 255, 255, temp2);

            yield return null;
        }

        yield return WaitSec(0.5f);

        Settings_Menu.gameObject.SetActive(true);

        
    }

    public IEnumerator WaitSec(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        yield break;
    }


    public void Survival()
    {
        StickManager.Fadeactive = true;
        
        Click();
        SceneManager.LoadSceneAsync("Survival");

    }

    public void Click()
    {
        Stickman.SetTrigger("Shoot");
    }

    public void StartButton()
    {
        Selection1.gameObject.SetActive(false);
        Selection2.gameObject.SetActive(true);
        Click();
    }

    public void Back()
    {
        Story = false;
        Selection1.gameObject.SetActive(true);
        Selection2.gameObject.SetActive(false);
        Click();
    }

    public void Reset()
    {
        SaveSystem.ResetGame();
        Destroy(ResetButton);
        Stickman.SetTrigger("Shoot");

    }

    public void Online()
    {
        SceneManager.LoadSceneAsync("OnlineGame");

    }
    public void Desktop()
    {
        Click();
        StickManager.Fadeactive = true;
        DesktopGo = true;

        if (CanTransition)
        {
            Application.Quit();

        }
            
        
    }

}
