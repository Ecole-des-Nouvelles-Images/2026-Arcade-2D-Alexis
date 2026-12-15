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
        void Awake()
        {
            _interactableObject = GetComponent<InteractableObject>();
        }
        private void Update()
        {
            _playerInteracte = _interactableObject.PlayerInteracte;
            if (_interactableObject.CurrentInteractionState == InteractableObject.QTEState.valided)
            {
                _interactableObject.CurrentInteractionState = InteractableObject.QTEState.idle;
                ValideAllCells(_playerInteracte);
            }
        }

        public void ValideAllCells(Player player)
        {
            Debug.Log(player.HackedCells.Count);
            if (player.HackedCells.Count >= 1)
            {
                foreach (var cell in player.HackedCells)
                {
                    Debug.Log(player.HackedCells.Count);
                    StartCoroutine(valideCell(cell));
                }
            }
            else
            {
                Destroy(gameObject);
            }
            
        }

        private IEnumerator valideCell(Cell cell)
        {
            cell.CurrentState = Cell.StateCell.valid;
            yield return new WaitForSecondsRealtime(5f);
        }
        
    }
}