using NaughtyAttributes;
using UnityEngine;

namespace Script
{
    public class Cell : MonoBehaviour{
        public enum StateCell
        {
            neutre,
            hack,
            valid
        }
        [SerializeField]private StateCell _currentState = StateCell.neutre;
        [SerializeField]private bool _isOccuped;
        [SerializeField]private bool _isInteractible;
        [SerializeField]private Player _playerOwner;
        [SerializeField]private Player _previusPlayerOwner;
        [SerializeField]private GameObject _interactableObject;
        [SerializeField]private Vector2 _cellPosition;
        
        private SpriteRenderer _spriteRenderer;
        private Player _playerOwned;
        
        public SpriteRenderer SpriteRenderer => _spriteRenderer;
        public Vector2 CellPosition
        {
            get => _cellPosition;
            set => _cellPosition = value;
        }
        public StateCell CurrentState
        {
            get => _currentState;
            set => _currentState = value;
        }

        public bool IsOccuped {
            get => _isOccuped; set => _isOccuped = value;
        }

        public bool IsInteractable
        {
            get => _isInteractible;
        }


        void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            if (_isInteractible)
            {
                _spriteRenderer.color = _isOccuped ? Color.green : Color.aquamarine;
            }
            else
            {
                if (_currentState == StateCell.hack)
                {
                    _spriteRenderer.color = _isOccuped ? Color.green : _playerOwner.PlayerColor;
                }
                else
                {
                    _spriteRenderer.color = _isOccuped ? Color.green : Color.white;
                }
            }

            if (_interactableObject == null)
            {
                _isInteractible = false;
            }

            if (_currentState == StateCell.valid)
            {
                ValideCase();
            }
        }

        /// <summary>
        /// Hacker ou voler la case actuelle
        /// </summary>
        public void TryHackCase(Player player)
        {
            if (!player.HackedCells.Contains(this) && player != _playerOwned)
            {
                _playerOwner = player;
                player.HackedCells.Add(this);
                if (_previusPlayerOwner != _playerOwned) _previusPlayerOwner.HackedCells.Remove(this);
                _currentState = StateCell.hack;
                _previusPlayerOwner = player;
            }
        }
        
        /// <summary>
        /// Valide la case actuelle
        /// </summary>
        public void ValideCase()
        {
            _playerOwner.IncreasePlayerScore(5);
            _playerOwner.HackedCells.Remove(this);
            _playerOwner = null;
            _playerOwned = null;
            _currentState = StateCell.neutre;
        }
        
        public InteractableObject.QTEState DoInteract(InteractableObject.InputInteraction interact, Player player)
        {
            return _interactableObject.GetComponent<InteractableObject>().TryInteractQTE(interact, player);
        }

        public InteractableObject GetInteractableObject()
        {
            return _interactableObject.GetComponent<InteractableObject>();
        }
        
        [Button(enabledMode: EButtonEnableMode.Playmode)]
        public void AddInteractableObject()
        {
            _interactableObject = Instantiate(GameManager.InteractableObjectPrefab, _cellPosition, Quaternion.identity);
            _isInteractible = true;
        }
        
        [Button(enabledMode: EButtonEnableMode.Playmode)]
        public void AddAtenneObject()
        {
            _interactableObject = Instantiate(GameManager.AntennePrefab, _cellPosition, Quaternion.identity);
            _isInteractible = true;
        }
    }
}