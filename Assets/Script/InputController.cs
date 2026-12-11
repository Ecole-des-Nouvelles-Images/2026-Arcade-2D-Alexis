using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class InputController : MonoBehaviour {

    public Vector2 Move;
    [FormerlySerializedAs("IsMove")] public bool IsMoving;

    public void OnMove(InputValue value) {
        Move = value.Get<Vector2>();
        IsMoving = Move != Vector2.zero;
    }
    // use InputController.Move.x or InputController.Move.y for move
    // IsMoving is the for know if is moving or not | inputController.IsMoving
}