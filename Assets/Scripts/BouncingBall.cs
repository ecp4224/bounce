using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncingBall : MonoBehaviour {

	public Rigidbody2D rigidbody;
	public float bounceForce;

	void Start(){
		this.rigidbody.AddForce (new Vector2 (0, -bounceForce));
	}

	void Update(){
	
	}

	void OnTriggerEnter2D(Collider2D other){

		if (other.CompareTag ("Wall")) {
			GameManager.instance.gameOver = true;
		}

		if (other.CompareTag ("Line")) {
			Debug.Log ("Line Hit!");
			GameManager.instance.score++;
			Destroy (other.gameObject, 0.1f);
			Debug.Log ("Score: " + GameManager.instance.score);

			if (GameManager.instance.score % 5 == 0) {
				Instantiate (this.gameObject, GameManager.instance.ballSpawnPosition.position, Quaternion.identity);
			}
		}
	}
}
