using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject PanelOptions;
    [SerializeField] private GameObject PanelCredits;
    [SerializeField] private GameObject mainMenu;
    

    public void OpenOptions()
    {
        PanelOptions.SetActive(true);
        mainMenu.SetActive(false);
    }

    public void OpenCredits()
    {
        PanelCredits.SetActive(true);
        mainMenu.SetActive(false);
    }
    
    public void PlayGame()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
