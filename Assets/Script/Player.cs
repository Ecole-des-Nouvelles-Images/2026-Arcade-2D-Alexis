using UnityEngine;

public class Player :  MonoBehaviour
{
    private Color _color;
    private bool _isReady;
    private Vector2 _targetPosition = new Vector2 (0,0);
    
    public Vector2 TargetPosition => _targetPosition;
}
