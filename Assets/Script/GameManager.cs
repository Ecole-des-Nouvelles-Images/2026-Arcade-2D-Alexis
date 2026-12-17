using System;
using System.Collections.Generic;
using Script;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private MancheManager _mancheManager;
    [SerializeField] private GameObject _uiLoading;
    [Header("Player")]
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private List<GameObject> _playerList;
    [SerializeField] private int _playerCount; // SerializeField pour debug
    private Player _playerHost;
    
    public static GameObject _uiStaticLoading;
    public static List<GameObject> _playerListStatic;
    public static int _playerCountStatic;
    public static int PlayerCount
    {
        get { return _playerCountStatic; }
    }
    public static GameObject UiLoading => _uiStaticLoading;

    public static List<GameObject> PlayerList
    {
        get { return _playerListStatic; }
    }
    
    private void Awake() {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        _uiStaticLoading = _uiLoading;
        _playerListStatic = _playerList;
        DontDestroyOnLoad(_uiStaticLoading);
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        _playerCount = _playerList.Count;
        _playerCountStatic = _playerCount;
    }

    /// <summary>
    /// Fonction se lancant en début de manche
    /// </summary>
    public void GameAwake() {
        _uiLoading.SetActive(true);
        SceneManager.LoadScene("GameScene");
        
        _uiStaticLoading.SetActive(true);
    }
}

