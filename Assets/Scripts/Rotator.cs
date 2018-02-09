using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode()]
public class Rotator : MonoBehaviour {
	public Vector3 StateOneRotation;
	public Vector3 StateTwoRotation;
	public float duration;

	private float startTime;
	private Vector3 start, end;
	private int state;


	// Use this for initialization
	void Start () {
		NextState ();
	}
	
	// Update is called once per frame
	void Update () {
		float x = Money.Ease (start.x, end.y, duration, Time.realtimeSinceStartup - startTime);
		float y = Money.Ease (start.y, end.y, duration, Time.realtimeSinceStartup - startTime);
		float z = Money.Ease (start.z, end.z, duration, Time.realtimeSinceStartup - startTime);

		transform.rotation = Quaternion.Euler (x, y, z);

		if (x == end.x && y == end.y && z == end.z) {
			NextState ();
		}
	}

	void NextState() {
		if (state == 0) {
			StartStateTransation (StateOneRotation, StateTwoRotation);
			state++;
		} else {
			StartStateTransation (StateTwoRotation, StateOneRotation);
			state = 0;
		}
	}

	void StartStateTransation(Vector3 start, Vector3 end) {
		startTime = Time.realtimeSinceStartup;
		this.start = start;
		this.end = end;
	}
}
