using System;
using System.Collections.Generic;
using Script;
using UnityEngine;

public class Player :  MonoBehaviour
{
    [SerializeField] Color _playerColor;
    [SerializeField] int _caseNumber;
    private bool _isReady;
    private bool _isStun;
    private int _score;
    private Vector2 _targetPosition;
    private List<Case> _hackedCases;
    [SerializeField]private float _playerSpeed;
    public float PlayerSpeed {
        get => _playerSpeed; set => _playerSpeed = value;
    }
    public List<Case> HackedCases {
        get => _hackedCases; set => _hackedCases = value;
    } public int Score {
        get => _score; set => _score = value;
    }
    public Color PlayerColor => _playerColor;

    private void Awake()
    {
        _hackedCases = new List<Case>();
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = _playerColor;
    }

    private void Update()
    {
        Debug.Log("Nombre de case obtenu : "+HackedCases.Count);
        _caseNumber = HackedCases.Count;
    }
}
