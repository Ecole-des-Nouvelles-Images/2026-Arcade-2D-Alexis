using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Script
{
    public class InteractableObject : MonoBehaviour
    {
        // etat actuel du QTE / ce qu'il renvoie au joueur
        public enum QTEState
        {
            valided,
            interacted,
            wrong,
            idle,
            finish,
            stoped // à voir pour quand le joueur en cours du QTE ce fait stun par
                   // un autre joueur -> reset le QTE et expluse l'autre joueur
        }
        // les 4 interaction traduit des input du joueur
        public enum InputInteraction
        {
            interaction1,
            interaction2,
            interaction3,
            interaction4,
        }
        [SerializeField] private List<InputInteraction> QTE;
        [SerializeField] private Collider2D _triggerZone;
        [SerializeField] private Canvas _uiCanvas;
        [SerializeField] private int _QTENumber;
        [SerializeField] private GameObject _visuel;
        [SerializeField] private int _score;
        private Vector2 _position;
        private Player _playerInteracte;
        private SpriteRenderer _spriteRenderer;
        private List<Player> _playerInTriggerZone;
        private QTEState _currentInteractionState = QTEState.interacted;
        private TextMeshProUGUI _uiText;
        public QTEState CurrentInteractionState
        {
            get => _currentInteractionState;
            set => _currentInteractionState = value;
        }
        public Vector2 Position
        {
            get => _position;
            set => _position = value;
        }
        public Player PlayerInteracte {
            get => _playerInteracte;
        }
        public GameObject Visuel => _visuel;

        private void Awake()
        {
            _playerInTriggerZone = new List<Player>();
            _uiText = _uiCanvas.GetComponentInChildren<TextMeshProUGUI>();
            _spriteRenderer = _visuel.GetComponent<SpriteRenderer>();
            newRandomizedQTE();
        }

        private void OnTriggerEnter2D(Collider2D other) {
            if (other.CompareTag("Player")) {
                _playerInTriggerZone.Add(other.gameObject.GetComponent<Player>());
            }
        }

        private void OnTriggerExit2D(Collider2D other) {
            if (other.CompareTag("Player")) {
                _playerInTriggerZone.Remove(other.gameObject.GetComponent<Player>());
            }
        }

        void Update() {
            if (_playerInTriggerZone.Count > 0) {
                _uiCanvas.enabled = true;
            }else {
                _uiCanvas.enabled = false;
            }
            
            // Je garde ça au cas ou mais sur on va s'en servir
            switch (_currentInteractionState)
            {
                case QTEState.valided:
                    break;
                case QTEState.interacted:
                    break;
                case QTEState.wrong:
                    break;
            }
        }

        /// <summary>
        /// Prend l'input du joueur et tente de réaliser le QTE en parcourant la liste QTE
        /// - Retourne interacted si on realise juste un input correct
        /// - Retourne valided si le QTE est terminé
        /// - Retourne wrong si l'input est mauvé
        /// </summary>
        /// <param name="interact">input d'entré du joueur (interaction 1/2/3/4)</param>
        /// <param name="player">player qui fait le QTE</param>
        /// <returns>etat du QTE</returns>
        public QTEState TryInteractQTE(InteractableObject.InputInteraction interact, Player player)
        {
            if (QTE.Count != 0 && _currentInteractionState != QTEState.finish)
            {
                if (QTE[0] == interact)
                {
                    if (0 == QTE.Count - 1)
                    {
                        _currentInteractionState = QTEState.valided;
                        _playerInteracte = player;
                        player.IncreasePlayerScore(_score);
                        QTE.RemoveAt(0);
                        _uiText.text = SetTextUi();
                        _spriteRenderer.color = Color.red;
                        return QTEState.valided;
                    }
                    else
                    {
                        Debug.Log("interacted");
                        _playerInteracte = player;
                        _currentInteractionState = QTEState.interacted;
                        QTE.RemoveAt(0);
                        _uiText.text = SetTextUi();
                        return QTEState.interacted;
                    }
                }
                else
                {
                    Debug.Log("wrong");
                    _playerInteracte = player;
                    _currentInteractionState = QTEState.wrong;
                    newRandomizedQTE();
                    _uiText.text = SetTextUi();
                    return QTEState.wrong;
                }
            }
            else
            {
                return QTEState.idle;
            }
        }
        
        /// <summary>
        /// Update le text à afficher pour le QTE
        /// </summary>
        /// <returns>Text à afficher</returns>
        private string SetTextUi()
        {
            string text = "";
            foreach (var input in QTE)
            {
                switch (input)
                {
                    case InputInteraction.interaction1:
                        text += " X";
                        break;
                    case  InputInteraction.interaction2:
                        text += " Y";
                        break;
                    case  InputInteraction.interaction3:
                        text += " B";
                        break;
                    case  InputInteraction.interaction4:
                        text += " A";
                        break;
                }
            }
            return text;
        }

        /// <summary>
        /// Recrer une liste d'input aléatoire pour le QTE
        /// </summary>
        public void newRandomizedQTE()
        {
            if (QTE.Count != 0)
            {
                QTE.Clear();
            }
            for (int i = 0; i < _QTENumber; i++)
            {
                int choice = Random.Range(1, 4);
                switch (choice)
                {
                    case 1:
                        QTE.Add(InputInteraction.interaction1);
                        break;
                    case 2:
                        QTE.Add(InputInteraction.interaction2);
                        break;
                    case 3:
                        QTE.Add(InputInteraction.interaction3);
                        break;
                    case 4:
                        QTE.Add(InputInteraction.interaction4);
                        break;
                }
            }
            _uiText.text = SetTextUi();
        }
    }
}