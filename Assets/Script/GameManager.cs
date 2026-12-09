using System;
using Script;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private GameObject _casePrefab;
    [Header("Grid size")]
    [SerializeField] private int _cellWidth;
    [SerializeField] private int _cellHeight;

    private static GameObject[,] _grid;
    public static GameObject[,] Grid => _grid;
    
    private void Awake() {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Start()
    {
        GameStart();
        //Grid[5, 5].transform.position = new Vector3(10, 10, 0);
        
    }

    /// <summary>
    /// Fonction se lancant en début de manche
    /// </summary>
    private void GameStart() {
        _grid = new GameObject[_cellWidth, _cellHeight];
        GenerateGrid(_cellWidth, _cellHeight);
        
        Debug.Log(_grid.Length);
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
                _grid[i, j] = cell;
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

