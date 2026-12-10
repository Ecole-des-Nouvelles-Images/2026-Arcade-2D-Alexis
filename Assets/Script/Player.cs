using System.Collections.Generic;
using Script;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Color _playerColor;
    private bool _isReady;
    private bool _isStun;
    private int _score;
    private List<Case> _hackedCases; 
    private float _playerSpeed = 5f;
    
    
    public Color PlayerColor => _playerColor;
    

    public float PlayerSpeed
    {
        get => _playerSpeed;
        set => _playerSpeed = value;
    }

    public int Score
    {
        get => _score;
        set
        {
            _score = value;
        }
    }
}
