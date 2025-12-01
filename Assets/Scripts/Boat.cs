using System;
using UnityEngine;

public class Boat : MonoBehaviour
{
	[SerializeField] private Wind  _wind;
	[SerializeField] private Sail  _sail;
	[SerializeField] private float _steeringSpeed;

	private void Update ()
	{
		Steer();

		float windDotVector = Vector3.Dot(_wind.Direction, _sail.Direction);
		float sailDotVector = Vector3.Dot(_sail.Direction, transform.forward);

		float dotVector = windDotVector * sailDotVector;

		if (dotVector > 0)
		{
			transform.Translate(transform.forward * (Time.deltaTime * dotVector));
		}
	}

	private void Steer ()
	{
		Vector3 input = new Vector3(0, Input.GetAxisRaw("Horizontal"), 0);

		transform.Rotate(input * (_steeringSpeed * Time.deltaTime));
	}
}
