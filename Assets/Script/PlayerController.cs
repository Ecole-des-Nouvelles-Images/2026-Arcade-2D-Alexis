using System;
using Script;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
   public enum State
   {
      Idle,
      Moving,
      Hacking
   }
   
   private Player _player;
   private Vector2Int _gridPosition;
   private Vector2 _targetPosition;
   private Case _targetCase;
   private Case _currentCase;
   [SerializeField] private bool _isSpeed;
   [SerializeField]private float _wait;
   
   private float _nextStepTime;
   private InputController _inputController;
   private State _currentState = State.Idle;

   public Vector2Int GridPosition => _gridPosition;
   public Case CurrentCase => GameManager.Grid[_gridPosition.x, _gridPosition.y].gameObject.GetComponent<Case>();
   
   private int GridWidth => GameManager.Grid.GetLength(0);
   private int GridHeight => GameManager.Grid.GetLength(1);

   private void Awake()
   {
      _player = GetComponent<Player>();
      _inputController = GetComponent<InputController>();
      
   }

   private void Start()
   {
      _targetPosition.x = _gridPosition.x;
      _targetPosition.y = _gridPosition.y;
   }

   private void Update()
   {
      _nextStepTime -= Time.deltaTime;
      // State
      switch (_currentState)
      {
         case State.Idle:
            IdleState();
            break;
         case State.Moving:
            MovingState();
            break;
         case State.Hacking:
            HackingState();
            break;
         default:
            throw new ArgumentOutOfRangeException();
      }
      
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

      // Si le trigger de mouvement est différent de zero donc en utilisation je passe en moving
      if (_currentState == State.Idle && _inputController.MoveTrigger.Value != Vector2Int.zero)
      {
         _currentState = State.Moving;
      }
      // Si ma position est la même que la position ciblé j'ai fini mon mouvement
      if (_currentState == State.Moving && (Vector2) transform.position == _targetPosition)
      {
         _currentState = State.Hacking;
      }
      // Si je suis sur une case qui est déja hacké je repasse en Idle
      if (_currentState == State.Hacking)
      {
         if (_nextStepTime <= 0.0f)
         {
            _currentState = State.Idle;
         }
      }
      
      //Debug.Log(_currentState);
   }

   private void IdleState()
   {
      Vector2Int nextCell = _gridPosition + _inputController.MoveTrigger.Value;
      Debug.Log(nextCell);
      if (!IsInsideGrid(nextCell)) _targetPosition = _gridPosition;
      else
      {
         if (nextCell != Vector2Int.zero)
         {
            _gridPosition = nextCell;
            _targetPosition = GetCellPosition(_gridPosition);
            _nextStepTime = _wait;
         }
      }
   }

   private void MovingState()
   {
      transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _player.PlayerSpeed * Time.deltaTime);
      _inputController.MoveTrigger.Stop();
   }

   private void HackingState()
   {
      
   }
   
   /*private void Update()
   {     
      if (_inputController.MovingBuffer.Value && _inputController.HeldDirection != Vector2Int.zero)
      {
         _heldDirection = _inputController.HeldDirection;
      }
   
      
      transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _player.PlayerSpeed * Time.deltaTime); // Déplacement 
      
      _isMoving = (Vector2)transform.position != _targetPosition;
      Vector2 positionVector2 = transform.position;
      if (positionVector2 == _targetPosition)
      {
         if (_inputController.Move == Vector2.zero && _heldDirection == Vector2Int.zero)
         {
            return;
         }
         _currentCase = GameManager.Grid[_gridPosition.x, _gridPosition.y].gameObject.GetComponent<Case>();
         _currentCase.TryHackCase(_player);
         if (!_isMoving && _heldDirection != Vector2Int.zero)
         {
            if (_nextStepTime <= 0.0f)
            {
               TryMove(_heldDirection);
               if (_inputController.Move == Vector2.zero)
               {
                  _heldDirection = Vector2Int.zero;
               }
            }
         }
      }
   }
   
   private void TryMove(Vector2Int direction)
   {
      Vector2Int nextCell = _gridPosition + direction; 
      _targetCase = GameManager.Grid[_gridPosition.x, _gridPosition.y].gameObject.GetComponent<Case>();
      if (!IsInsideGrid(nextCell)) return;  // Empeche la sortie du player de la grille  
      if (_targetCase.IsOccuped) return;

      _nextStepTime = _wait;
      _inputController.MovingBuffer.Stop();

      _gridPosition = nextCell;
      _targetPosition = GetCellPosition(_gridPosition); // player garde en mémoire si la case est valide 
   }*/
   
   private bool IsInsideGrid(Vector2Int cell)
   {
      return cell.x >= 0 && cell.x < GridWidth && cell.y >= 0 && cell.y < GridHeight;
   }

   private Vector2 GetCellPosition(Vector2Int cell)
   {
      return GameManager.Grid[cell.x, cell.y].transform.position;
   }
}