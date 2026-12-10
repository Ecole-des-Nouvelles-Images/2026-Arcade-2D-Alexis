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
      private Vector2Int _heldDirection;
      private float _nextStepTime;
      private bool _isMoving;
   
      public Vector2Int GridPosition => _gridPosition;
   
      private int GridWidth => GameManager.Grid.GetLength(0); // Lecture de la taille de la grille 
      private int GridHeight => GameManager.Grid.GetLength(1);
   
      private void Awake()
      {
         _player = GetComponent<Player>();
      }
   
      private void Update()
      {
         _nextStepTime -= Time.deltaTime;
         transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _player.PlayerSpeed * Time.deltaTime); // Déplacement 
          bool wasMoving = _isMoving;
         _isMoving = (Vector2)transform.position != _targetPosition;
         if (wasMoving && _isMoving)
         {
            _nextStepTime = 10f;
            Debug.Log(wasMoving);
         }
         else
         {
            _nextStepTime = 0f;
            Debug.Log("not moving");
         }
         if (!_isMoving && _heldDirection != Vector2Int.zero)
         {
            if (_nextStepTime <= 0.0f)
            {
               TryMove(_heldDirection);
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
         if (!IsInsideGrid(nextCell)) return;  // Empeche la sortie du player de la grille  
   
         _gridPosition = nextCell;
         _targetPosition = GetCellPosition(_gridPosition); // player garde en mémoire si la case est valide 
      }
      
      private bool IsInsideGrid(Vector2Int cell)
      {
         return cell.x >= 0 && cell.x < GridWidth && cell.y >= 0 && cell.y < GridHeight; // Donne la bonne direction a l'input
      }
   
      private Vector2 GetCellPosition(Vector2Int cell)
      {
         return GameManager.Grid[cell.x, cell.y].transform.position; // Recupere la grille dans le GameManager
      }
}
