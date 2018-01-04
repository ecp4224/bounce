using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour {

	public GameObject ballPrefab;
	public Transform ballSpawnPosition;
	public GameObject gameOverUI;

	public static GameManager instance;
	public bool ballHasSpawned = true;

	[HideInInspector]
	public bool gameOver = false;

	public int score = 0;

	void Awake(){
		instance = this;
		Instantiate (ballPrefab, ballSpawnPosition.position, Quaternion.identity);
	}

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {

		if (gameOver) {
			EndGame ();
		}

	}

	void EndGame(){
		
		gameOver = true;
		gameOverUI.SetActive (true);

	}


}

