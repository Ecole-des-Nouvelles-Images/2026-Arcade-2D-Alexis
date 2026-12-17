using UnityEngine;
using UnityEngine.SceneManagement;

public class Lobby : MonoBehaviour
{
    public void PlayGame()
    {
        GameManager.Instance.GameAwake();
    }

    public void ReturnToMain()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
