using System;
using Script;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
   public enum State
   {
      Idle,
      Moving,
      Hacking, 
      OnQTE
   }
   private Player _player;
   private Vector2Int _gridPosition;
   private Vector2 _targetPosition;
   private Cell _targetCase;
   private Cell _previusCell;
   private Cell _currentCase;
   [SerializeField] private bool _isSpeed;
   [SerializeField] private float _wait;
   
   private float _nextStepTime;
   private InputController _inputController;
   private State _currentState = State.Hacking;

   public Vector2Int GridPosition => _gridPosition;
   public Cell CurrentCase => GameManager.Grid[_gridPosition.x, _gridPosition.y].gameObject.GetComponent<Cell>();

   // Direction maintenue en priorite, sinon le buffer du dernier input.
   private Vector2Int MoveDirection =>
      _inputController.HeldDirection != Vector2Int.zero // si la direction != 0
         ? _inputController.HeldDirection // alors ça veut dire qu'il est déjà en mouvement (Direction maintenue)
         : _inputController.MoveTrigger.Value; // sinon ça veut dire qu'il peut prendre un nouvelle input
   
   private int GridWidth => GameManager.Grid.GetLength(0);
   private int GridHeight => GameManager.Grid.GetLength(1);

   private void Awake()
   {
      _player = GetComponent<Player>();
      _inputController = GetComponent<InputController>();
   }

   private void Start()
   {
      // tempo mais permet de spawn les players sur le point de spawn (défini dans la class player)
      _targetPosition.x = _player.SpawnX;
      _targetPosition.y = _player.SpawnY;
      _gridPosition = new Vector2Int(_player.SpawnX, _player.SpawnY);
      transform.position = _targetPosition;
      _targetCase = GetCellObj(_gridPosition);
   }

   private void FixedUpdate()
   {
      _nextStepTime -= Time.deltaTime;

      if (_isSpeed)
      {
         _player.PlayerSpeed = 5;
         _wait = 0.25f;
      }
      else
      {
         _player.PlayerSpeed = 4;
         _wait = 0.5f;
      }

      // 
      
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
         case State.OnQTE:
            break;
         default:
            throw new ArgumentOutOfRangeException();
      }
      
      // Si ma position est la même que la position ciblé j'ai fini mon mouvement
      if (_currentState == State.Moving && (Vector2) transform.position == _targetPosition)
      {
         _currentState = State.Hacking;
      }
      // Si je suis sur une case qui est déja hacké je repasse en Idle
      if (_currentState == State.Hacking && _nextStepTime <= 0.0f)
      {
         _currentState = State.Idle;
      }
      Debug.Log(_currentState);
   }

   /// <summary>
   /// State du joueur en Idle (calcul du prochain mouvement)
   /// </summary>
   private void IdleState()
   {
      // On attend la fin du temps de pause entre deux cases.
      if (_nextStepTime > 0.0f) return;

      // Calcul de la futur position
      _previusCell = _currentCase;
      Vector2Int direction = MoveDirection;
      if (direction == Vector2Int.zero) return;
      Vector2Int nextCell = _gridPosition + direction;

      // Verification du statu de la case target
      if (!IsInsideGrid(nextCell)) return;
      _targetCase = GetCellObj(nextCell);
      if (_targetCase.IsOccuped)return;

      // On change la position du joueur et on passe en state moving
      _previusCell.IsOccuped = false;
      _targetCase.IsOccuped = true;
      _gridPosition = nextCell;
      _targetPosition = GetCellPosition(_gridPosition);
      _nextStepTime = _wait;
      _currentState = State.Moving;

      // Consome l'action du buffer
      _inputController.MoveTrigger.Stop();
   }

   /// <summary>
   /// State du joueur en déplacement
   /// </summary>
   private void MovingState()
   {
      transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _player.PlayerSpeed * Time.deltaTime);
   }

   /// <summary>
   /// State du joueur en train de hacker une case
   /// </summary>
   private void HackingState()
   {
      _currentCase = _targetCase;
      _currentCase.TryHackCase(_player);
   }
   
   private bool IsInsideGrid(Vector2Int cell)
   {
      return cell.x >= 0 && cell.x < GridWidth && cell.y >= 0 && cell.y < GridHeight;
   }

   private Cell GetCellObj(Vector2Int cell)
   {
      return GameManager.Grid[cell.x, cell.y].gameObject.GetComponent<Cell>();
   }

   private Vector2 GetCellPosition(Vector2Int cell)
   {
      return GameManager.Grid[cell.x, cell.y].transform.position;
   }

   /// <summary>
   /// Switch le state du player selon le retour de l'interaction
   /// </summary>
   /// <param name="state">interaction retourné par InteractionObject</param>
   public void SwitchInteractionState(InteractableObject.QTEState state)
   {
      switch (state)
      {
         case InteractableObject.QTEState.valided:
            _currentState = State.Idle;
            break;
         case InteractableObject.QTEState.interacted:
            _currentState = State.OnQTE;
            break;
         case InteractableObject.QTEState.wrong:
            _currentState = State.Idle; // futur state "stun"
            break;
      }
   }
   
   // Convertion des input de la manette/clavier en interaction 1/2/3/4
   // Créer une interaction avec la case si il est interagissable
   public void OnInteractOne()
   {
      if (_currentCase.IsInteractable) SwitchInteractionState(_currentCase.DoInteract(InteractableObject.InputInteraction.interaction1));
   }
   public void OnInteractTwo()
   {
      if (_currentCase.IsInteractable) SwitchInteractionState(_currentCase.DoInteract(InteractableObject.InputInteraction.interaction2));
   }
   public void OnInteractThree()
   {
      if (_currentCase.IsInteractable) SwitchInteractionState(_currentCase.DoInteract(InteractableObject.InputInteraction.interaction3));
   }
   public void OnInteractFour()
   {
      if (_currentCase.IsInteractable) SwitchInteractionState(_currentCase.DoInteract(InteractableObject.InputInteraction.interaction4));
   }
}