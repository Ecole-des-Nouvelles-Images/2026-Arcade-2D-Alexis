using UnityEngine;

namespace Script
{
    public class Case : MonoBehaviour{
        [SerializeField]private StateCase _currentState;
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
            _currentState = new StateCase("neutre");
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
                _spriteRenderer.color = _isOccuped ? Color.green : Color.white;
            }

            if (_currentState.Name == "hack")
            {
                _spriteRenderer.color = _playerOwner.PlayerColor;
            }
        }

        /// <summary>
        /// Hacker ou voler la case actuelle
        /// </summary>
        public void TryHackCase(Player player)
        {
            if (!_isOccuped)
            {
                if (!player.HackedCases.Contains(this) && player != _playerOwned)
                {
                    _playerOwner = player;
                    player.HackedCases.Add(this);
                    if (_previusPlayerOwner != _playerOwned) _previusPlayerOwner.HackedCases.Remove(this);
                    _currentState = new StateCase("hack");
                    _previusPlayerOwner = player;
                }
            }
        }
        
        /// <summary>
        /// Valide la case actuelle
        /// </summary>
        public void ValideCase()
        {
            _playerOwner.Score += 1;
            _currentState = new StateCase("validé");
            //attend fin animation
            _currentState = new StateCase("neutre");
        }

        // logic à voir
        public void OnInteract()
        {
            // recup le gameobject à interagir
            // déclenche le QTE
        }
    }
}