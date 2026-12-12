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
        
        private SpriteRenderer _spriteRenderer;
        private Player _playerOwned;
        
        public SpriteRenderer SpriteRenderer => _spriteRenderer;
        public bool IsOccuped {
            get => _isOccuped; set => _isOccuped = value;
        }


        void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Update()
        {
            if (_isInteractible)
            {
                _spriteRenderer.color = _isOccuped ? Color.green : Color.red;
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
            _currentState = StateCell.valid;
            //attend fin animation
            _currentState = StateCell.neutre;
        }

        // logic à voir
        public void OnInteract()
        {
            // recup le gameobject à interagir
            // déclenche le QTE
        }
    }
}