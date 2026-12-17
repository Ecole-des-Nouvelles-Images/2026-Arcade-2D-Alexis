using UnityEngine;
using UnityEngine.SceneManagement;

public class Lobby : MonoBehaviour
{
    [SerializeField] private GameManager _mancheManager;
    public void PlayGame()
    {
        _mancheManager.GameAwake();
    }

    public void ReturnToMain()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
