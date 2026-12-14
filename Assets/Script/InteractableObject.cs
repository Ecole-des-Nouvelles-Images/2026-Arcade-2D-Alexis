using System;
using System.Collections.Generic;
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
            wrong
        }
        // les 4 interaction traduit des input du joueur
        public enum InputInteraction
        {
            interaction1,
            interaction2,
            interaction3,
            interaction4,
        }
        [SerializeField]private List<InputInteraction> QTE;
        private QTEState _currentInteractionState = QTEState.interacted;
        private int _currentInteractionStep = 0;
        [SerializeField]private int _QTENumber;
        
        public int QTENumber => _QTENumber;

        private void Awake()
        {
            for (int i = 0; i < _QTENumber; i++)
            {
                int choice = Random.Range(1, QTE.Count);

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
            // QTE.Add(InputInteraction.interaction1);
            // QTE.Add(InputInteraction.interaction3);
            // QTE.Add(InputInteraction.interaction2);
        }

        void Update()
        {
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
        /// <returns>etat du QTE</returns>
        public QTEState TryInteractQTE(InteractableObject.InputInteraction interact)
        {
            int step = _currentInteractionStep;
            if (QTE[step] == interact)
            {
                if (step == QTE.Count - 1)
                {
                    _currentInteractionState = QTEState.valided;
                    return QTEState.valided;
                }
                else
                {
                    _currentInteractionState = QTEState.interacted;
                    _currentInteractionStep++;
                    return QTEState.interacted;
                }
            }
            else
            {
                _currentInteractionStep = 0;
                return QTEState.wrong;
            }
        }
    }
}