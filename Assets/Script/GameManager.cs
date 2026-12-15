using System;
using Script;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private GameObject _casePrefab;
    [SerializeField] private GameObject _interractPrefab;
    [SerializeField] private GameObject _playerGrid;
    [SerializeField] private GameObject _antennePrefab;
    public static GameObject _interactableObjectPrefab;
    public static GameObject _antenneObjectPrefab;
    [Header("Grid size")]
    [SerializeField] private int _cellWidth;
    [SerializeField] private int _cellHeight;

    private static GameObject[,] _grid;
    public static GameObject[,] Grid => _grid;

    public static GameObject InteractableObjectPrefab => _interactableObjectPrefab;
    public static GameObject AntennePrefab => _antenneObjectPrefab;
    private void Awake() {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _interactableObjectPrefab = _interractPrefab;
        _antenneObjectPrefab = _antennePrefab;
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        GameStart();
    }

    public void Start()
    {
        //GameStart();
        //Grid[5, 5].transform.position = new Vector3(10, 10, 0);
        
    }

    /// <summary>
    /// Fonction se lancant en début de manche
    /// </summary>
    private void GameStart() {
        _grid = new GameObject[_cellWidth, _cellHeight];
        GenerateGrid(_cellWidth, _cellHeight);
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
                GameObject cell = Instantiate(_casePrefab, new Vector2(i, j), Quaternion.identity);
                cell.GetComponent<Cell>().CellPosition = new Vector2Int(i, j);
                _grid[i, j] = cell;
                cell.transform.SetParent(_playerGrid.transform, true);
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

