using Script;
using UnityEngine;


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
      private InputController _inputController;
   
      public Vector2Int GridPosition => _gridPosition;
   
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
         if (_inputController.IsMoving)
         {
            _heldDirection = _inputController.HeldDirection;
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
         _nextStepTime -= Time.deltaTime;
         
         transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _player.PlayerSpeed * Time.deltaTime); // Déplacement 
         
         _isMoving = (Vector2)transform.position != _targetPosition;
         Vector2 positionVector2 = transform.position;
         if (positionVector2 == _targetPosition)
         {
            if (_currentCase == null)
            {
               EnterCase();
            }
            if (_inputController.Move == Vector2.zero && !_isMoving)
            {
               _heldDirection = Vector2Int.zero;
               return;
            }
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
      
      private void TryMove(Vector2Int direction)
      {
         Vector2Int nextCell = _gridPosition + direction; 
         if (!IsInsideGrid(nextCell)) return; // Empeche la sortie du player de la grille 
         
         _targetCase = GetCase(nextCell);
         if (_targetCase.IsOccuped) return;

         _nextStepTime = _wait;

         ExitCase();

         _gridPosition = nextCell;
         _targetPosition = GetCellPosition(_gridPosition); // player garde en mémoire si la case est valide 
      }

      private void EnterCase()
      {
         _currentCase = GetCase(_gridPosition); // garde la mémoire de la case actuelle 
         _currentCase.TryHackCase(_player); // Hack case
         _currentCase.IsOccuped = true; // case occupé
      }

      private void ExitCase()
      {
         if (_currentCase ==null) return;
         _currentCase.IsOccuped = false;
         _currentCase = null;
      }
   
      private bool IsInsideGrid(Vector2Int cell)
      {
         return cell.x >= 0 && cell.x < GridWidth && cell.y >= 0 && cell.y < GridHeight;
      }
   
      private Vector2 GetCellPosition(Vector2Int cell)
      {
         return GameManager.Grid[cell.x, cell.y].transform.position;
      }

      private Case GetCase(Vector2Int cell)
      {
         return GameManager.Grid[cell.x, cell.y].gameObject.GetComponent<Case>();
      }
      
}








