using System.Collections;
using System.Collections.Generic;
using Script;
using TMPro;
using UnityEngine;

public class Player :  MonoBehaviour
{
    [SerializeField] Color _playerColor;
    [SerializeField] private int _spawnX;
    [SerializeField] private int _spawnY;
    [SerializeField] private int _score;
    [SerializeField] int _cellNumber;
    private bool _isReady;
    private bool _isStun;
    private Vector2 _targetPosition;
    private List<Cell> _hackedCells;
    [SerializeField]private float _playerSpeed;
    public float PlayerSpeed {
        get => _playerSpeed; set => _playerSpeed = value;
    }
    public List<Cell> HackedCells {
        get => _hackedCells; set => _hackedCells = value;
    } public int Score {
        get => _score;
    }
    public Color PlayerColor => _playerColor;
    public int SpawnX => _spawnX;
    public int SpawnY => _spawnY;

    private void Awake()
    {
        _hackedCells = new List<Cell>();
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = _playerColor;
    }

    private void Update()
    {
        _cellNumber = HackedCells.Count;
    }
    /// <summary>
    /// Augment le score du joueur
    /// </summary>
    /// <param name="score">Nombre à ajouter au score</param>
    public void IncreasePlayerScore(int score){
        _score += score;
    }
    /// <summary>
    /// Baisse le score du joueur
    /// </summary>
    /// <param name="score">Nombre à retirer au score</param>
    public void DecreasePlayerScore(int score){
        if (_score > score && _score - score >= 0)
        {
            _score -= score;
        }
    }
}
