using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuBall: MonoBehaviour {

	public Rigidbody2D rigidbody;
	public float bounceForce;

	// Use this for initialization
	void Start () {

		int prng = (int)Random.Range (0, 3);

		if (prng == 0) {
			this.rigidbody.AddForce (new Vector2 (bounceForce, bounceForce));
		} else if (prng == 1) {
			this.rigidbody.AddForce (new Vector2 (-bounceForce, bounceForce));
		} else if (prng == 2) {
			this.rigidbody.AddForce (new Vector2 (bounceForce, -bounceForce));
		} else if (prng == 3) {
			this.rigidbody.AddForce (new Vector2 (-bounceForce, -bounceForce));
		}

	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
