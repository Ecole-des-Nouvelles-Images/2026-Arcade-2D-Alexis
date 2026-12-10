using System;
using System.Collections.Generic;
using Script;
using UnityEngine;

public class Player :  MonoBehaviour
{
    [SerializeField] Color _playerColor;
    private bool _isReady;
    private bool _isStun;
    private int _score;
    private Vector2 _targetPosition;
    private List<Case> _hackedCases;
    [SerializeField]private float _playerSpeed;
    public float PlayerSpeed
    {
        get => _playerSpeed;
        set => _playerSpeed = value;
    }
    
    public Color PlayerColor => _playerColor;

    public int Score
    {
        get => _score;
        set
        {
            _score = value;
        }
    }

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = _playerColor;
    }
}
