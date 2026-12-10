using System;
using System.Diagnostics;
using Script;
using UnityEngine;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;

public class PlayerController : MonoBehaviour
{
      private Player _player;
      private Vector2Int _gridPosition;
      private Vector2 _targetPosition;
      private bool _isMoving;
      private Case _targetCase;
      private Case _currentCase;
      [SerializeField] private bool _isSpeed;
      [SerializeField]private float _wait;
      
      private Vector2Int _heldDirection;
      private float _nextStepTime;
   
      public Vector2Int GridPosition => _gridPosition;
   
      private int GridWidth => GameManager.Grid.GetLength(0);
      private int GridHeight => GameManager.Grid.GetLength(1);
   
      private void Awake()
      {
         _player = GetComponent<Player>();
      }

      private void Start()
      {
         _targetPosition.x = _gridPosition.x;
         _targetPosition.y = _gridPosition.y;
      }

      private void Update()
      {
         if (_isSpeed)
         {
            _player.PlayerSpeed = 5;
            _wait = 0.25f;
         }
         else
         {
            _player.PlayerSpeed = 3;
            _wait = 0.5f;
         }
         _nextStepTime -= Time.deltaTime;
         
         transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _player.PlayerSpeed * Time.deltaTime); // Déplacement 
         
         _isMoving = (Vector2)transform.position != _targetPosition;
         Vector2 positionVector2 = transform.position;
         if (positionVector2 == _targetPosition)
         {
            _currentCase = GameManager.Grid[_gridPosition.x, _gridPosition.y].gameObject.GetComponent<Case>();
            _currentCase.TryHackCase(_player);
            if (!_isMoving && _heldDirection != Vector2Int.zero)
            {
               if (_nextStepTime <= 0.0f)
               {
                  TryMove(_heldDirection);
               }
            }
         }
      }
   
      private void OnMove(InputValue value)
      {
         Vector2 input = value.Get<Vector2>();
         if (input == Vector2.zero)
         {
            _heldDirection = Vector2Int.zero;
            return;
         }

         _heldDirection = Mathf.Abs(input.x) >= Mathf.Abs(input.y)
            ? new Vector2Int((int)Mathf.Sign(input.x), 0)
            : new Vector2Int(0, (int)Mathf.Sign(input.y));
      }
      
      private void TryMove(Vector2Int direction)
      {
         Vector2Int nextCell = _gridPosition + direction; 
         _targetCase = GameManager.Grid[_gridPosition.x, _gridPosition.y].gameObject.GetComponent<Case>();
         if (!IsInsideGrid(nextCell)) return;  // Empeche la sortie du player de la grille  
         if (_targetCase.IsOccuped) return;
         
         Debug.Log(_targetPosition);
         _nextStepTime = _wait;

         _gridPosition = nextCell;
         _targetPosition = GetCellPosition(_gridPosition); // player garde en mémoire si la case est valide 
      }
   
      private bool IsInsideGrid(Vector2Int cell)
      {
         return cell.x >= 0 && cell.x < GridWidth && cell.y >= 0 && cell.y < GridHeight;
      }
   
      private Vector2 GetCellPosition(Vector2Int cell)
      {
         return GameManager.Grid[cell.x, cell.y].transform.position;
      }
}








