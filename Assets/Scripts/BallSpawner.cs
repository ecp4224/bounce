using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallSpawner : MonoBehaviour {

	public GameObject[] ballSpawns;
	public float defaultSpawnTime = 2f;

	private float spawnTime;
	private int ballIndex = 0;
	private bool[] didSpawn;

	// Use this for initialization
	void Start () {
		spawnTime = defaultSpawnTime;
		didSpawn = new bool[GameSystem.instance.assets.ballPrefabs.Length];
	}
	
	// Update is called once per frame
	void Update () {
		spawnTime -= Time.deltaTime;

		if (spawnTime <= 0f && ballIndex < GameSystem.instance.assets.ballPrefabs.Length) {
			if (GameSystem.instance.assets.ballPrefabs [ballIndex]) {
				SpawnBall (ballIndex);
			}
			spawnTime = 2f;
			ballIndex++;
		}
	}

	public void SpawnBall(int index) {
		if (didSpawn [index])
			return;

		didSpawn [index] = true;
		int prng = (int)Random.Range (0f, ballSpawns.Length - 1);
		Instantiate (Shop.instance.ballPrefabs [index], ballSpawns[prng].transform.position, ballSpawns[prng].transform.rotation);
	}

	/*IEnumerator spawnBall(float waitTime, int i = 0){
		if (i >= GameSystem.instance.assets.ballPrefabs.Length)
			yield return new WaitForSeconds (0);

//		Debug.Log ("spawnBall start");

		yield return new WaitForSeconds (waitTime);

		int prng = (int)Random.Range (0f, ballSpawns.Length - 1);

		if (GameSystem.instance.assets.ballPrefabs [i]) {
			Instantiate (Shop.instance.ballPrefabs [i], ballSpawns [prng].transform.position, Quaternion.Euler(new Vector3(45f,45f,45f)));
		}
		yield return StartCoroutine (spawnBall (2f, i + 1));	
	}*/
}
