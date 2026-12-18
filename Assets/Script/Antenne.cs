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

        void Start()
        {
            EditPositionAntenne();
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
                MancheManager.AntenneList.Remove(gameObject);
                Destroy(gameObject);
            }
        }

        public void ValideAllCells(Player player)
        {
            List<Cell> cellBackEnd = new List<Cell>(player.HackedCells);
            List<Cell> cellFrontEnd = new List<Cell>(player.HackedCells);

            foreach (var cell in cellBackEnd)
            {
                cell.CurrentState = Cell.StateCell.valid;
            }
            StartCoroutine(valideCellVisu(cellFrontEnd));
            StartCoroutine(valideCell(player));
        }

        public void EditPositionAntenne()
        {
            var vector2 = _interactableObject.Visuel.transform.position;
            Debug.Log(_interactableObject.Position.x);
            if (_interactableObject.Position.x == 0)
            {
                vector2.x = vector2.x - 1f;
                _interactableObject.Visuel.transform.position = vector2;
            }else if (_interactableObject.Position.x == MancheManager.Grid.GetLength(0)-1)
            {
                vector2.x = vector2.x + 1f;
                _interactableObject.Visuel.transform.position = vector2;
            }else if (_interactableObject.Position.y == 0)
            {
                vector2.y = vector2.y - 1f;
                _interactableObject.Visuel.transform.position = vector2;
            }else if (_interactableObject.Position.y == MancheManager.Grid.GetLength(1)-1)
            {
                vector2.y = vector2.y + 1f;
                _interactableObject.Visuel.transform.position = vector2;
            }
        }

        private IEnumerator CellScore(Player player)
        {
            var cells = new List<Cell>(player.HackedCells);

            foreach (var cell in cells)
            {
                cell.CurrentState = Cell.StateCell.valid;
                yield return new WaitForSecondsRealtime(0.1f);
            }
            _interactionDone = true;
        }
        private IEnumerator valideCellVisu(List<Cell> cells)
        {
            foreach (var cell in cells)
            {
                cell.ValideCase();
                _playerOwner.IncreasePlayerScore(5);
                yield return new WaitForSecondsRealtime(0.1f);
            }
            _interactionDone = true;
        }
    }
}