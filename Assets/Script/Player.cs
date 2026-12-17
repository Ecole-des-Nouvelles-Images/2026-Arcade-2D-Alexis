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
    [SerializeField] private bool _isStun;
    private SpriteRenderer _spriteRenderer;
    private bool _isSpeed;
    private bool _isReady;
    private Vector2 _targetPosition;
    private List<Cell> _hackedCells;
    [SerializeField]private float _playerSpeed;
    public float PlayerSpeed {
        get => _playerSpeed; set => _playerSpeed = value;
    }

    public bool IsStun
    {
        get => _isStun;
    }

    public List<Cell> HackedCells {
        get => _hackedCells; set => _hackedCells = value;
    } public int Score {
        get => _score;
    }

    public bool IsSpeed
    {
        get => _isSpeed;
        set => _isSpeed = value;
    }

    public Color PlayerColor
    {
        get => _playerColor;
        set => _playerColor = value;
    }
    public int SpawnX
    {
        get => _spawnX;
        set => _spawnX = value;
    }
    public int SpawnY
    {
        get => _spawnY;
        set => _spawnY = value;
    }
    public bool IsReady
    {
        get => _isReady;
        set => _isReady = value;
    }
    public Sprite Skin
    {
        set => _spriteRenderer.sprite = value;
    }

    private void Awake()
    {
        _hackedCells = new List<Cell>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.color = _playerColor;
    }

    public void StunPlayer(float time)
    {
        Debug.Log(_isStun);
        StartCoroutine(Stun(time));
    }

    private void Update()
    {
        _cellNumber = HackedCells.Count;

        if (_isStun)
        {
            _spriteRenderer.color = Desaturate(_playerColor, 0.5f);
        }
        else
        {
            _spriteRenderer.color = _playerColor;
        }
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
    public Color Desaturate(Color color, float amount) 
    {
        Color.RGBToHSV(color, out float h, out float s, out float v);
        s = Mathf.Clamp01(s * (1f - amount));
        return Color.HSVToRGB(h, s, v);
    }

    public IEnumerator  Stun(float time)
    {
        _isStun = true;
        yield return new WaitForSeconds(time);
        _isStun = false;
    }
}
