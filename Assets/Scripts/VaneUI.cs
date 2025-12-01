using System;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class VaneUI : MonoBehaviour
{
    [SerializeField] private Wind _wind;

    private RectTransform _transform;

    private void Awake ()
    {
        _transform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        _transform.rotation = Quaternion.Euler(0, 0, -_wind.Angle);
    }
}
