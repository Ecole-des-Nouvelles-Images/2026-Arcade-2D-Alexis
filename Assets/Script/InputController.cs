using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class InputController : MonoBehaviour {

    public Vector2 Move;
    public Vector2Int HeldDirection;
    public Trigger MovingBuffer; 
    [FormerlySerializedAs("IsMove")] public bool IsMoving;

    public void OnMove(InputValue value) {
        Move = value.Get<Vector2>();
        IsMoving = Move != Vector2.zero;
        if (Move != Vector2.zero)
        {
            HeldDirection = Mathf.Abs(Move.x) >= Mathf.Abs(Move.y)
                ? new Vector2Int((int)Mathf.Sign(Move.x), 0)
                : new Vector2Int(0, (int)Mathf.Sign(Move.y));
            IsMoving = true;
        }
        else
        {
            IsMoving = false;
            HeldDirection = Vector2Int.zero;
        }
        MovingBuffer.Launch();
    }
    // use InputController.Move.x or InputController.Move.y for move
    // IsMoving is the for know if is moving or not | inputController.IsMoving
}