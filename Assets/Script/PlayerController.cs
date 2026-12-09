using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
   [SerializeField] private float _speed = 5f;
   [SerializeField] private float _cellSize = 1f;
   
   private bool _canMove = true;
   private Vector2 _targetPosition;
   
   private void Start()
   {
      _targetPosition = transform.position;
   }
   
   private void Update()
   {
      transform.position = Vector2.MoveTowards(transform.position, _targetPosition, _speed * Time.deltaTime);
      _canMove = (Vector2)transform.position != _targetPosition;
   }
   
   private void OnMove(InputValue value)
   {
      if (_canMove) return;
      
      Vector2 input = value.Get<Vector2>();
      if (input == Vector2.zero) return;

      if (input.x != 0) input.y = 0;

      _targetPosition += input * _cellSize;
   }
}
