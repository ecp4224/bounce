using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class GameManager : MonoBehaviour
{

    public static int health = 1;

    //private GameObject ballPrefab;
    //private GameObject collisionBallPrefab;
    public Transform ballSpawnPosition;
    //public Transform collisionTestSpawn;
    public GameObject gameOverUI;
	public GameObject continueUI;
	public bool isContinueReady = false;
	public ThisCantExistsPls RewardVideo;
	public ThisCantExistsPls BannerAd;

    public Text gameOverText;

    public static GameManager instance;
    public GameSystem system;

    [Obsolete("Use GameSystem instead")]
    public GameAssets assets
    {
        get
        {
            return system.assets;
        }
    }
    public bool ballHasSpawned = true;

    [HideInInspector]
    public bool gameOver = false;

    public int scoreInc = 1;
    public int score = 0;
	//public int initScore =0;
    public int ballCount = 0;
    public int spawnBallEvery = 10;
    public bool isMenu;


    private int nextScoreSpawn;
    private float lastScoreChange;

    //private BannerView bannerView;

    //private int nextSpawn = 10;
    //private int oldScore = 0;

    void Awake()
    {
		score = GameSystem.instance.assets.initScore;
        instance = this;
		lastScoreChange = Time.time;
    }
  

    void Start()
    {
		if (SyncSettings.InGameAd && GameSystem.instance.assets.ads)
        {
			BannerAd.LoadAd();
        }

		DailyHighscore.PostBackgroundJob (delegate {
			if (SyncSettings.RewardAd && GameSystem.instance.assets.ShouldTryRewardLoad && GameSystem.instance.canContinue) {
				RewardVideo.LoadAd (ContinueReady, ContinueFail, null);
			}
		});

		nextScoreSpawn = spawnBallEvery + score;

        health = GameSystem.instance.assets.maxHealth;
        //Debug.Log (health);
        system = GameSystem.instance;
        //ballPrefab = GameSystem.instance.ballPrefab;

        SpawnBall();

        //TODO
        //Instantiate (collisionBallPrefab, collisionTestSpawn.position, Quaternion.identity);	
    }

	void ContinueFail (string obj)
	{
		Debug.Log (obj);
		GameSystem.instance.assets.lastRewardFail = DateTime.Now.Ticks;
	}

	void ContinueReady ()
	{
		isContinueReady = true;
	}

	void Update()
	{
		if (Time.time - lastScoreChange >= 6f)
		{
			ballCount = 0;
			lastScoreChange = Time.time;
			SpawnBall();
		}
	}

    /// <summary>
    /// Only invoked when the score's value change.
    /// </summary>
    /// <param name="oldScore">Old score.</param>
    public void OnScoreChange()
    {
        if (score >= nextScoreSpawn && score > 0)
        {
            SpawnBall();
            nextScoreSpawn += spawnBallEvery * scoreInc;
        }
        lastScoreChange = Time.time;

        //if (score % spawnBallEvery == 0 && score > 0) {
        //	SpawnBall ();
        //}
    }

    public void SpawnBall()
    {
		//Debug.Log ("SpawnBall");
		Instantiate (Shop.instance.ballPrefabs [GameSystem.instance.assets.ballIndex], ballSpawnPosition.position, Quaternion.identity);
        //Instantiate (collisionBallPrefab, collisionTestSpawn.position, Quaternion.identity);	
        ballCount++;
        //ballCount++;
    }

    public void LoseHealth()
    {

        //ball will be flown off the screen;
        ballCount--;

        //health ui section
        for (int i = HealthUI.instance.healthIcons.Length - 1; i >= 0; i--)
        {
            if (HealthUI.instance.healthIcons[i].activeSelf)
            {
                HealthUI.instance.healthIcons[i].SetActive(false);
                HealthUI.instance.emptyHealthIcons[i].SetActive(true);
                break;
            }
        }
        //end health ui

        DamageIndicator.instance.IndicateDamage();
        health--;
        if (health < 1)
        {
            EndGame();
        }
        else
        {
            StartCoroutine(SpawnBall(0.5f));
        }

    }

    public void EndGame()
    {

        if (gameOver)
            return;

        if (assets.highScore <= score)
        {
            assets.highScore = score;
            gameOverText.text = "HIGHSCORE!";
            DailyHighscore.SubmitScore(score);

            //Debug.Log ("highscore " + score);

        }
        else
            gameOverText.text = "GAME OVER";

        //gameOver = true;

        Score.instance.gameOverScoreText.text = Score.instance.scoreText.text;
        Score.instance.highScoreText.text = "Best: " + GameSystem.instance.assets.highScore.ToString();

        if (GameManager.instance.score >= GameSystem.instance.assets.highScore)
            Score.instance.highScoreText.color = Color.white;
        else
            Score.instance.highScoreText.color = Score.instance.initCol;

		if (GameSystem.instance.canContinue && SyncSettings.RewardAd && isContinueReady) {
			continueUI.SetActive (true);
			GameSystem.instance.canContinue = false;
		} else {
			GameManager.instance.gameOver = true;
			gameOverUI.SetActive (true);
			gameOverUI.GetComponent<GameOver> ().OnGameOver ();
			//GameSystem.instance.assets.canContinue = true;
		}
        //gameOverUI.GetComponent<GameOver>().OnGameOver();
        Time.timeScale = 0;
    }

    public void ClashBall(GameObject ball1, GameObject ball2, FlatFX flatfx, Vector2 pos)
    {

        //Debug.Log ("hi");

        //Particle effects for exploding
        //flatfx.AddEffect (ball1.transform.position, 2);

        scoreInc++;
        score += 5;
        OnScoreChange();
        ballCount -= 2;

        if (ballCount <= 0)
        {
            SpawnBall();
        }
    }

    IEnumerator SpawnBall(float waitTime)
    {

        yield return new WaitForSeconds(waitTime);
        Instantiate(Shop.instance.ballPrefabs[GameSystem.instance.assets.ballIndex], ballSpawnPosition.position, Quaternion.identity);
        ballCount++;

    }


}

