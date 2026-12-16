using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Script
{
    public class Antenne : MonoBehaviour
    {
        private InteractableObject _interactableObject;
        private Player _playerInteracte;
        private bool _interactionDone;
        void Awake()
        {
            _interactableObject = GetComponent<InteractableObject>();
        }
        private void Update()
        {
            _playerInteracte = _interactableObject.PlayerInteracte;
            if (_interactableObject.CurrentInteractionState != InteractableObject.QTEState.interacted)
            {
                if (_interactableObject.CurrentInteractionState == InteractableObject.QTEState.valided)
                {
                    _interactableObject.CurrentInteractionState = InteractableObject.QTEState.finish;
                    ValideAllCells(_playerInteracte);
                }
                else if (_interactableObject.CurrentInteractionState == InteractableObject.QTEState.wrong)
                {
                    _playerInteracte.StunPlayer(2f);
                }
            }
            
            if (_interactionDone)
            {
                Destroy(gameObject);
            }
        }

        public void ValideAllCells(Player player)
        {
            StartCoroutine(valideCell(player));
        }

        private IEnumerator valideCell(Player player)
        {
            var cells = new List<Cell>(player.HackedCells);

            foreach (var cell in cells)
            {
                cell.CurrentState = Cell.StateCell.valid;
                yield return new WaitForSecondsRealtime(0.1f);
                Debug.Log(player.HackedCells.Count);
            }
            _interactionDone = true;
        }
    }
}