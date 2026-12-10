using System;
using System.Diagnostics;
using Script;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
   [SerializeField] private float _speed = 5f;
   
      private Player _player;
      private Vector2Int _gridPosition;
      private Vector2 _targetPosition;
      private bool _isMoving;
      private Case _targetCase;
   
      public Vector2Int GridPosition => _gridPosition;
   
      private int GridWidth => GameManager.Grid.GetLength(0);
      private int GridHeight => GameManager.Grid.GetLength(1);
   
      private void Awake()
      {
         _player = GetComponent<Player>();
      }
   
      private void Update()
      {
         transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _speed * Time.deltaTime);
         _isMoving = (Vector2)transform.position != _targetPosition;

         Vector2 positionVector2 = transform.position;
         if (positionVector2 == _targetPosition)
         {
            _targetCase.TryHackCase(_player);
         }
      }
   
      private void OnMove(InputValue value)
      {
         if (_isMoving) return;
   
         Vector2 input = value.Get<Vector2>();
         if (input == Vector2.zero) return;
   
         Vector2Int direction = Mathf.Abs(input.x) >= Mathf.Abs(input.y)
            ? new Vector2Int((int)Mathf.Sign(input.x), 0)
            : new Vector2Int(0, (int)Mathf.Sign(input.y));
   
         Vector2Int nextCell = _gridPosition + direction;
         _targetCase = GameManager.Grid[nextCell.x, nextCell.y].gameObject.GetComponent<Case>();
         
         // Vérification avant déplacement
         if (!IsInsideGrid(nextCell)) return;
         if (_targetCase.IsOccuped) return;
   
         _gridPosition = nextCell;
         _targetPosition = GetCellPosition(_gridPosition);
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
