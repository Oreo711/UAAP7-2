using UnityEngine;

public class Wind : MonoBehaviour
{
    [Range(0, 360)] [SerializeField] private float _angle = 0;

    public Vector3 Direction => Quaternion.Euler(0, _angle, 0) * Vector3.forward;
    public float Angle => _angle;
}
