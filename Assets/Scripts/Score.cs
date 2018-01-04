using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour {

	public Text scoreText;
	public Text gameOverScoreText;

	// Use this for initialization
	void Start () {

		scoreText.text = "0";
		gameOverScoreText.text = "0";

	}
	
	// Update is called once per frame
	void Update () {

		if (!GameManager.instance.gameOver) {
			scoreText.text = GameManager.instance.score.ToString ();
			gameOverScoreText.text = scoreText.text;
		}

	}
}
