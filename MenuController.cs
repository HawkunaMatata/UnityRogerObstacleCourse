using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    string nextLevel = "Start";
    string thisLevel = "StartMenu";
    string bossLevel = "BossLevel";
    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject optionsMenu;
    [SerializeField] GameObject player2UI;
    [SerializeField] GameObject player;
    [SerializeField] DifficultyManager difficultyManager;
    [SerializeField] GameObject bossWarning;
    public bool isOptionsOpen = false;

    //Function of Start Game button in start menu
    public void StartGame()
    {
        SceneManager.LoadScene(nextLevel);
        SceneManager.UnloadSceneAsync(thisLevel);
    }

    //Quit game button
    public void QuitGame()
    {
        Application.Quit();
    }

    //Resume game when paused
    public void ResumeGame()
    {
        Time.timeScale = 1.0f;
        pauseMenu.SetActive(false);
    }

    //open options UI menu
    public void OpenOptions()
    {
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(true);
        isOptionsOpen = true;
    }

    //close options menu
    public void CloseOptions()
    {
        pauseMenu.SetActive(true);
        optionsMenu.SetActive(false);
        isOptionsOpen = false;
    }

    //handles difficulty slider in options menu
    public void DifficultySlider()
    {
        float difficulty = optionsMenu.GetComponentInChildren<Slider>().value;
        difficultyManager.activeDiffi = difficultyManager.difficultySOs[(int)difficulty];
        difficultyManager.UpdateHealthValues();
        difficultyManager.UpdateEnemyCount();
    }

    //Toggle box to enable or disable co-op play. Activates player2 UI components and has difficulty manager spawn player 2.
    public void ToggleCoop()
    {
        bool isCoopGame = optionsMenu.GetComponentInChildren<Toggle>().isOn;
        if (isCoopGame)
        {
            Debug.Log($"Coop is {isCoopGame}");
            player2UI.SetActive(true);
            difficultyManager.SpawnCoopPlayer();
        }
        else
        {
            difficultyManager.DespawnCoopPlayer();
            Debug.Log($"Coop is {isCoopGame}");
            player2UI.SetActive(false);
        }
    }

    //Opens warning window when trying to skip to boss fight.
    public void OpenBossWarning()
    {
        bossWarning.SetActive(true);
    }

    //Opens boss level if warning disregarded.
    public void OpenBossLevel()
    {
        SceneManager.LoadScene(bossLevel);
        SceneManager.UnloadSceneAsync(thisLevel);
    }

    //Returns to start menu if warning heeded.
    public void ReturnToStartMenu()
    {
        bossWarning.SetActive(false);
    }
}
