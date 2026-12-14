using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour {

    public Trigger<Vector2Int> MoveTrigger;

    [SerializeField] private float _deadzone = 0.3f;

    // Direction actuellement maintenue (clavier/manette). Vaut zero quand tout est relache.
    public Vector2Int HeldDirection { get; private set; }

    // Derniere valeur brute recue, pour savoir quel axe vient de changer.
    private Vector2 _previousMove;

    public void OnMove(InputValue value) {
        Vector2 move = value.Get<Vector2>();

        // garde en mémoire la valeur précédente et n'execute pas la suite si non changé
        if (move == _previousMove)
            return;

        Vector2Int direction = ToDirection(move, _previousMove);
        _previousMove = move;

        // Nouvelle direction : on la bufferise pour ne pas perdre un tap
        // effectue pendant un deplacement.
        if (direction != Vector2Int.zero && direction != HeldDirection)
            MoveTrigger.Launch(direction);

        HeldDirection = direction;
    }

    private Vector2Int ToDirection(Vector2 move, Vector2 previousMove) {
        if (move == Vector2.zero)
            return Vector2Int.zero;

        float x = Mathf.Abs(move.x);
        float y = Mathf.Abs(move.y);

        // Empèche la diagonal en comparant la "force" des axe du input
        if (x > y) return new Vector2Int((int)Mathf.Sign(move.x), 0);
        if (y > x) return new Vector2Int(0, (int)Mathf.Sign(move.y));
        
        float deltaX = x - Mathf.Abs(previousMove.x);
        float deltaY = y - Mathf.Abs(previousMove.y);

        // choix de l'axe
        return deltaY > deltaX
            ? new Vector2Int(0, (int)Mathf.Sign(move.y))
            : new Vector2Int((int)Mathf.Sign(move.x), 0);
    }
}
