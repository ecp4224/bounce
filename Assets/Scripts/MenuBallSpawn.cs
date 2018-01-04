using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuBallSpawn : MonoBehaviour {

	public GameObject[] ballSpawns;
	public GameObject menuBallPrefab;
	private int numBalls = 0;

	// Use this for initialization
	void Start () {
		
		int prng = (int)Random.Range (0f, ballSpawns.Length - 1);
		Instantiate (menuBallPrefab, ballSpawns [prng].transform.position, Quaternion.identity);
		numBalls++;

		StartCoroutine (spawnBall (2f));
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	IEnumerator spawnBall(float waitTime){

		Debug.Log ("spawnBall start");
		yield return new WaitForSeconds (waitTime);
		int prng = (int)Random.Range (0f, ballSpawns.Length - 1);

		Instantiate (menuBallPrefab, ballSpawns [prng].transform.position, Quaternion.identity);
		numBalls++;

		if (numBalls < ballSpawns.Length)
			StartCoroutine (spawnBall (2f));
		
	}
}
