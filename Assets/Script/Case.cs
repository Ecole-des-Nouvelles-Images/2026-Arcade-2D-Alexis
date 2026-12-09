using UnityEngine;

namespace Script
{
    public class Case : MonoBehaviour{
        [SerializeField]private StateCase _etat;
        [SerializeField]private bool _isOccuped;
        [SerializeField]private bool _isInteractible;
        
        private SpriteRenderer _spriteRenderer;
        public SpriteRenderer SpriteRenderer => _spriteRenderer;
        

        void Awake()
        {
            _etat = new StateCase("neutre");
            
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
        }
    }
}