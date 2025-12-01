using System;
using UnityEngine;
using UnityEngine.UI;


public class Sail : MonoBehaviour
{
    [SerializeField] private Boat  _boat;
    [SerializeField] private float _rotationSpeed;

    public Vector3 Direction => transform.forward;

    private void Update ()
    {
        Steer();
    }

    private void Steer ()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            Rotate(Vector3.Cross(_boat.transform.forward, _boat.transform.up));
        }

        if (Input.GetKey(KeyCode.E))
        {
            Rotate(Vector3.Cross(_boat.transform.forward, -_boat.transform.up));
        }
    }

    private void Rotate (Vector3 direction)
    {
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), _rotationSpeed * Time.deltaTime);
    }
}
