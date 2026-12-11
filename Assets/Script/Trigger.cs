using System;
using UnityEngine;

[Serializable]
public struct Trigger
{
    [SerializeField] private float _endTime;
    private const float Duration = 0.5f;

    public bool Value => Time.time < _endTime;
    
    public void Launch()
    {
        _endTime = Time.time + Duration;
    }

    public void Stop() {
        _endTime = Time.time;
    }
}

[Serializable]
public struct Trigger<T>
{
    [SerializeField] private float _endTime;
    private const float Duration = 0.5f;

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