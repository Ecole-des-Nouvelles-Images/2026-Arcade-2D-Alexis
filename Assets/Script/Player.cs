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
    
    public Color PlayerColor => _playerColor;

    public int Score
    {
        get => _score;
        set
        {
            _score = value;
        }
    }
}
