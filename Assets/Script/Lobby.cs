using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Lobby : MonoBehaviour
{
    [SerializeField] private Image[] _skinImages;
    [SerializeField] private Image[] _colorImages;
    [SerializeField] private TextMeshProUGUI[] _nameTexts;
    [SerializeField] private GameObject[] _readyPanels;
    [SerializeField] private Button _playButton;

    [Header("Choix possibles")]
    [SerializeField] private Sprite[] _lobbySkins;
    [SerializeField] private Sprite[] _gameSkins;
    [SerializeField] private string[] _skinNames;

    private Color[] _colors = { Color.red, Color.green, Color.cyan, Color.yellow };
    private int[] _skinIndex = { 0, 1, 2, 3 };
    private int[] _colorIndex = { 0, 1, 2, 3 };
    private bool[] _onColor = new bool[4];
    private bool _allReady;
    private float[] _joinTime = new float[4];

    private void Start()
    {
        _playButton.interactable = false;
    }

    public void OnPlayerJoined(PlayerInput playerInput)
    {
        DontDestroyOnLoad(playerInput.gameObject);
        playerInput.GetComponent<PlayerController>().enabled = false;
        playerInput.transform.position = new Vector3(1000, 1000, 0);
        GameManager.PlayerList.Add(playerInput.gameObject);
        EventSystem.current.SetSelectedGameObject(null);

        int number = GameManager.PlayerList.Count - 1;
        _joinTime[number] = Time.time;

        while (IsColorTaken(number))
        {
            _colorIndex[number] = (_colorIndex[number] + 1) % _colors.Length;
        }
    }

    private void Update()
    {
        CheckAllReady();

        for (int i = 0; i < GameManager.PlayerList.Count; i++)
        {
            Player player = GameManager.PlayerList[i].GetComponent<Player>();
            PlayerInput input = GameManager.PlayerList[i].GetComponent<PlayerInput>();
            InputController controller = GameManager.PlayerList[i].GetComponent<InputController>();

            Vector2Int direction = controller.MoveTrigger.Value;
            controller.MoveTrigger.Stop();

            if (input.actions["InteractThree"].WasPressedThisFrame())
            {
                if (!player.IsReady)
                {
                    ReturnToMain();
                    return;
                }
                player.IsReady = false;
            }

            if (input.actions["InteractFour"].WasPressedThisFrame() && Time.time > _joinTime[i] + 0.2f)
            {
                player.IsReady = true;
            }

            if (!player.IsReady)
            {
                if (direction.y > 0) _onColor[i] = false;
                if (direction.y < 0) _onColor[i] = true;

                if (direction.x != 0)
                {
                    if (_onColor[i])
                    {
                        do
                        {
                            _colorIndex[i] = (_colorIndex[i] + direction.x + _colors.Length) % _colors.Length;
                        }
                        while (IsColorTaken(i));
                    }
                    else
                    {
                        _skinIndex[i] = (_skinIndex[i] + direction.x + _lobbySkins.Length) % _lobbySkins.Length;
                    }
                }
            }

            player.PlayerColor = _colors[_colorIndex[i]];
            player.Skin = _gameSkins[_skinIndex[i]];

            _colorImages[i].color = _colors[_colorIndex[i]];
            _skinImages[i].sprite = _lobbySkins[_skinIndex[i]];
            _nameTexts[i].text = "J-" + (i + 1) + " " + _skinNames[_skinIndex[i]];
            _readyPanels[i].SetActive(player.IsReady);
            _skinImages[i].transform.localScale = _onColor[i] ? Vector3.one : Vector3.one * 1.1f;
            _colorImages[i].transform.localScale = _onColor[i] ? Vector3.one * 1.1f : Vector3.one;
        }
    }

    private void CheckAllReady()
    {
        bool allReady = GameManager.PlayerList.Count > 0;

        foreach (GameObject player in GameManager.PlayerList)
        {
            if (!player.GetComponent<Player>().IsReady)
            {
                allReady = false;
            }
        }

        if (allReady == _allReady) return;

        _allReady = allReady;
        _playButton.interactable = allReady;

        if (allReady)
        {
            _playButton.Select();
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    private bool IsColorTaken(int number)
    {
        for (int i = 0; i < GameManager.PlayerList.Count; i++)
        {
            if (i != number && _colorIndex[i] == _colorIndex[number])
            {
                return true;
            }
        }
        return false;
    }

    public void PlayGame()
    {
        GameManager.Instance.GameAwake();
    }

    public void ReturnToMain()
    {
        foreach (GameObject player in GameManager.PlayerList)
        {
            Destroy(player);
        }
        GameManager.PlayerList.Clear();
        SceneManager.LoadScene("MainMenu");
    }
}

