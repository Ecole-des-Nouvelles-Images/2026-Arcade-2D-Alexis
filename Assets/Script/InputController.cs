using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour {

    public Trigger<Vector2Int> MoveTrigger;

    public void OnMove(InputValue value) {        
        //Debug.Log("OnMove" +  MoveTrigger.Value);
        Vector2 move = value.Get<Vector2>();
        Vector2Int normalizedMove = Mathf.Abs(move.x) >= Mathf.Abs(move.y)
            ? new Vector2Int((int)Mathf.Sign(move.x), 0)
            : new Vector2Int(0, (int)Mathf.Sign(move.y));
        MoveTrigger.Launch(normalizedMove);
    }
}