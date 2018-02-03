using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour {

	public Text scoreText;
	public Text highScoreText;
	public Text gameOverScoreText;

	public Color initCol;

	public static Score instance;

	void Awake(){
		instance = this;
	}

	// Use this for initialization
	void Start () {

		scoreText.text = "0";
		gameOverScoreText.text = "0";

		initCol = highScoreText.color;
		//highScoreText.text = GameManager.instance.assets.playerAssets.highScore.ToString ();

	}
	
	// Update is called once per frame
	void Update () {
		if (!GameManager.instance.gameOver) {
			scoreText.text = GameManager.instance.score.ToString ();
		}
	}
}
