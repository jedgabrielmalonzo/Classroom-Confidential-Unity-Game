using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonUI : MonoBehaviour
{
     public void LoadDay1()
    {
        SceneManager.LoadScene("Day1");
    }
    public void LoadDay2()
    {
        SceneManager.LoadScene("Day2");
    }
     public void LoadDay3()
    {
        SceneManager.LoadScene("Day3");
    }
     public void LoadDay4()
    {
        SceneManager.LoadScene("Day4");
    }
     public void LoadDay5()
    {
        SceneManager.LoadScene("Day5");
    }
     public void LoadDay6()
    {
        SceneManager.LoadScene("Day6");
    }
      public void LoadCutscene1()
    {
        SceneManager.LoadScene("Cutscene1");
    }
     public void Progression_Menu()
    {
        SceneManager.LoadScene("Progression Menu");
    }
      public void Credits()
    {
        SceneManager.LoadScene("Credits");
    }
    public void QuitGame()
    {
        Application.Quit();
    }

}
