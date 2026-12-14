using System;
using UnityEngine;

[Serializable]
public struct Trigger<T>
{
    [SerializeField] private float _endTime;
    private const float Duration = 0.1f;

    private T _value;
    public T Value => Time.time < _endTime ? _value : default;
    
    public void Launch(T value)
    {
        _value = value;
        _endTime = Time.time + Duration;
    }

    public void Stop() {
        _value = default;
        _endTime = Time.time;
    }
}