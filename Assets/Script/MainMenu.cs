using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject PanelOptions;
    [SerializeField] private GameObject PanelCredits;
    [SerializeField] private GameObject PanelSon;
    [SerializeField] private GameObject PanelControles;
    [SerializeField] private GameObject PanelVideo;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private Button _mainFirstButton;
    [SerializeField] private Button _creditFirstButton;
    [SerializeField] private Button _optionFirstButton;
    
    public void OpenOptions()
    {
        PanelOptions.SetActive(true);
        mainMenu.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_optionFirstButton.gameObject);
    }

    public void OpenCredits()
    {
        PanelCredits.SetActive(true);
        mainMenu.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_creditFirstButton.gameObject);
    }

    public void ReturnToMain()
    {
        PanelOptions.SetActive(false);
        PanelCredits.SetActive(false);
        mainMenu.SetActive(true);
        EventSystem.current.SetSelectedGameObject(_mainFirstButton.gameObject);
    }

    public void SonPanel()
    {
        PanelSon.SetActive(true);
        PanelControles.SetActive(false);
        PanelVideo.SetActive(false);
    }

    public void VideoPanel()
    {
        PanelVideo.SetActive(true);
        PanelControles.SetActive(false);
        PanelSon.SetActive(false);
    }

    public void ControlesPanel()
    {
        PanelControles.SetActive(true);
        PanelVideo.SetActive(false);
        PanelSon.SetActive(false);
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
