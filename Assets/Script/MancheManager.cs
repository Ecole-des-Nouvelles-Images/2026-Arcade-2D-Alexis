using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;
using Object = System.Object;
using Random = UnityEngine.Random;

namespace Script
{
    public class MancheManager : MonoBehaviour
    {
        [SerializeField] private GameObject _antennePrefab;
        [SerializeField] private GameObject _bonusPrefab;
        [SerializeField] private float _mancheTime;
        [SerializeField] private float _timeBeforFrenzy;
        [SerializeField] private TextMeshProUGUI _uiMancheTimer;
        [SerializeField] private GameObject _cellPrefab;
        private static List<GameObject> _bonusList;
        private static List<GameObject> _antenneList;
        public static GameObject _antenneObjectPrefab;

        private List<Vector2> _SpawnTwoPlayer = new()
        {
            new Vector2(0, 3),
            new Vector2(10, 3)
        };
        private List<Vector2> _SpawnThreePlayer = new()
        {
            new Vector2(0, 3),
            new Vector2(10, 3),
            new Vector2(5, 0)
        };
        private List<Vector2> _SpawnFourPlayer= new()
        {
            new Vector2(0, 0),
            new Vector2(0, 6),
            new Vector2(10, 0),
            new Vector2(10, 6)
        };
        
        [Header("Grid size")]
        [SerializeField] private int _cellWidth;
        [SerializeField] private int _cellHeight;
        
        // Liste des spawns possible
        private List<GameObject> _cellSpawnAntenneNorth; 
        private List<GameObject> _cellSpawnAntenneSouth;
        private List<GameObject> _cellSpawnAntenneEast;
        private List<GameObject> _cellSpawnAntenneWest;
        
        private static GameObject[,] _grid;
        
        public static GameObject[,] Grid => _grid;
        
        public static MancheManager Instance;
        public static GameObject AntennePrefab => _antenneObjectPrefab;
        public static List<GameObject> AntenneList => _antenneList;
        public static List<GameObject> BonusList => _bonusList;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _antenneObjectPrefab = _antennePrefab;
            _antenneList = new List<GameObject>();
            _bonusList = new List<GameObject>();
            Instance = this;
            _grid = new GameObject[_cellWidth, _cellHeight];
            GenerateGrid(_cellWidth, _cellHeight);
            GetAntenneCellsSpawn();
        }

        void Start()
        {
            GameManager.UiLoading.SetActive(false);
            
            List<Vector2> spawns = _SpawnTwoPlayer;
            if (GameManager.PlayerList.Count == 3) spawns = _SpawnThreePlayer;
            if (GameManager.PlayerList.Count == 4) spawns = _SpawnFourPlayer;

            for (int i = 0; i < GameManager.PlayerList.Count; i++)
            {
                GameObject player = GameManager.PlayerList[i];
                player.GetComponent<Player>().SpawnX = (int)spawns[i].x;
                player.GetComponent<Player>().SpawnY = (int)spawns[i].y;
                player.GetComponent<PlayerController>().enabled = true;
            }
        }

        private void Update()
        {
            _mancheTime -= Time.deltaTime;
            int minutes = Mathf.FloorToInt(_mancheTime / 60);
            int seconds = Mathf.FloorToInt(_mancheTime % 60);
            if (_mancheTime > 0)
            {
                _uiMancheTimer.text = string.Format("{00:00}:{01:00}", minutes, seconds);
            }
            else
            {
                _uiMancheTimer.text = string.Format("{00:00}:{01:00}", 0, 0);
                EndManche();
            }

            if (_mancheTime < _timeBeforFrenzy)
            {
                FrenzyMode();
            }
            
            if (_antenneList.Count < GameManager.PlayerCount)
            {
                SpawnAntenne();
            }
        }

        public void SpawnAntenne()
        {
            int choice = Random.Range(1,4);
            List<GameObject> spawnListe =  new List<GameObject>();

            switch (choice)
            {
                case 1:
                    spawnListe = _cellSpawnAntenneNorth;
                    break;
                case 2:
                    spawnListe = _cellSpawnAntenneSouth;
                    break;
                case 3:
                    spawnListe = _cellSpawnAntenneEast;
                    break;
                case 4:
                    spawnListe = _cellSpawnAntenneWest;
                    break;
            }
            
            Cell cell = spawnListe[Random.Range(0, spawnListe.Count)].GetComponent<Cell>();
            if(cell.IsInteractable) return;
            cell.AddAtenneObject();
        }

        public void SpawnBonus()
        {
            Debug.Log("SpawnBonus");
            // do it later
        }

        public void GetAntenneCellsSpawn()
        {
            int GridSizeX = MancheManager.Grid.GetLength(0);
            int GridSizeY = MancheManager.Grid.GetLength(1);
            _cellSpawnAntenneNorth = new List<GameObject>();
            _cellSpawnAntenneSouth = new List<GameObject>();
            _cellSpawnAntenneEast = new List<GameObject>();
            _cellSpawnAntenneWest = new List<GameObject>();
            foreach (GameObject cell in MancheManager.Grid)
            {
                Cell cellClone = cell.GetComponent<Cell>();
                if (cellClone.CellPosition.x == 0)
                {
                    if (cellClone.CellPosition.y > 0 && cellClone.CellPosition.y < GridSizeY-1)
                    {
                        _cellSpawnAntenneWest.Add(cell);
                    }
                }
                
                if (cellClone.CellPosition.x == GridSizeX -1)
                {
                    if (cellClone.CellPosition.y > 0 && cellClone.CellPosition.y < GridSizeY-1)
                    {
                        _cellSpawnAntenneEast.Add(cell);
                    }
                }
                
                if (cellClone.CellPosition.y == GridSizeY -1)
                {
                    if (cellClone.CellPosition.x > 0 && cellClone.CellPosition.x < GridSizeX-1)
                    {
                        _cellSpawnAntenneNorth.Add(cell);
                    }
                }

                if (cellClone.CellPosition.y == 0)
                {
                    if (cellClone.CellPosition.x > 0 && cellClone.CellPosition.x < GridSizeX-1)
                    {
                        _cellSpawnAntenneSouth.Add(cell);
                    }
                }
            }
        }
        
        /// <summary>
        /// Génère une grille selon le nombre indiqué en paramètre width, height
        /// </summary>
        private void GenerateGrid(int width, int height)
        {
            GameObject gridCell = new GameObject();
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    GameObject cell = Instantiate(_cellPrefab, new Vector2(i, j), Quaternion.identity);
                    cell.GetComponent<Cell>().CellPosition = new Vector2Int(i, j);
                    _grid[i, j] = cell;
                    cell.transform.SetParent(gridCell.transform, true);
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

        public void FrenzyMode()
        {
            _uiMancheTimer.faceColor = Color.red;
            foreach (GameObject player in GameManager.PlayerList)
            {
                player.GetComponent<Player>().IsSpeed = true;
            }
        }

        private void EndManche()
        {
            Camera cam = Camera.main;
            foreach (GameObject player in GameManager.PlayerList)
            {
                player.GetComponent<PlayerController>().enabled = true;
            }
            GameManager.UiLoading.SetActive(true);
        }
        
    }
}