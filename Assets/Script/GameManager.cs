using System;
using System.Collections.Generic;
using Script;
using UnityEngine;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private GameObject _cellPrefab;
    [SerializeField] private GameObject _cellGrid;
    [SerializeField] private MancheManager _mancheManager;
    [SerializeField] private GameObject _uiLoading;
    [Header("Grid size")]
    [SerializeField] private int _cellWidth;
    [SerializeField] private int _cellHeight;
    [Header("Player")]
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private List<Player> _playerList;
    [SerializeField] private int _playerCount; // SerializeField pour debug
    private static GameObject[,] _grid;
    private Player _playerHost;
    
    public static GameObject _uiStaticLoading;
    public static List<Player> _playerListStatic;
    public static int _playerCountStatic;
    public static int PlayerCount
    {
        get { return _playerCountStatic; }
    }
    public static GameObject UiLoading => _uiStaticLoading;

    public static List<Player> PlayerList
    {
        get { return _playerListStatic; }
    }
    public static GameObject[,] Grid => _grid;
    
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
        
        GameAwake();
        Debug.Log(Grid.GetLength(1) + " - "+ Grid.GetLength(0));
    }

    private void Update()
    {
        _playerCountStatic = _playerCount;
    }

    /// <summary>
    /// Fonction se lancant en début de manche
    /// </summary>
    private void GameAwake() {
        _uiStaticLoading.SetActive(true);
        _grid = new GameObject[_cellWidth, _cellHeight];
        GenerateGrid(_cellWidth, _cellHeight);
        Instantiate(_mancheManager);
    }

    private void Start()
    {
        
    }

    /// <summary>
    /// Génère une grille selon le nombre indiqué en paramètre width, height
    /// </summary>
    private void GenerateGrid(int width, int height)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                GameObject cell = Instantiate(_cellPrefab, new Vector2(i, j), Quaternion.identity);
                cell.GetComponent<Cell>().CellPosition = new Vector2Int(i, j);
                _grid[i, j] = cell;
                cell.transform.SetParent(_cellGrid.transform, true);
            }
            
        }
    }

    /// <summary>
    /// Clear la grille
    /// </summary>
    private void DestructGrid()
    {
        Array.Clear(_grid, 0, _grid.Length);
    }
}

