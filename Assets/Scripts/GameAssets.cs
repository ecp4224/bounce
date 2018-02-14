using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using System;

[Serializable]
public class GameAssets : MonoBehaviour {
	[Obsolete()]
	public Achievement[] achievement {
		get {
			return AchievementManager.instance.achievement;
		}
		set {
			AchievementManager.instance.achievement = value;
		}
	}

	public TimeSpan TimeSinceLastOpen {
		get {
			DateTime time = DateTime.Now;
			DateTime lastOpen = new DateTime (this.lastOpen);

			TimeSpan timeSinceLastOpen = time - lastOpen;

			return timeSinceLastOpen;
		}
	}

	public bool CanClaim {
		get {
			return TimeSinceLastOpen > GiftTimeout;
		}
	}
	public TimeSpan GiftTimeout {
		get {
			return TimeSpan.FromSeconds (giftTimeout);
		}
	}
	public bool ShouldTryRewardLoad {
		get {
			DateTime time = DateTime.Now;
			DateTime lastTry = new DateTime (this.lastRewardFail);

			TimeSpan timeSinceLastFail = time - lastTry;

			return timeSinceLastFail > TimeSpan.FromSeconds (GameSystem.instance.rewardAdRetry);
		}
	}
	public int giftTimeout = 24 * 60 * 60 * 60;

	public bool rated = false;
	public long ratedLastAsked;

	//public TimeSpan giftLockout = TimeSpan.FromHours(24f);
	public long lastOpen;
    public long facebookId;
	public int highScore;
	public int money = 1000;
	public int maxHealth = 1;
	public long totalScore;
	public long linesDrawn;
	public long totalBounce;
	public int giftsOpened;
	public int purosOwned;
	public int linesOwned;
	public long lastRewardFail;
	public int initScore = 0;
	public bool ads = false;
	public bool[] ballPrefabs = { true, false, false, false, false, false, false, false, false };
	public bool[] lineColors = {
		true,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false,
		false
	};
	public bool[] achievements = {
		false, false, false, false, 
		false, false, false, false, 
		false, false, false, false, 
		false, false, false, false,
		false, false, false, false,
		false, false, false, false
	};

	public int ballIndex = 0;
	public int colorIndex = 0;

	public float sfxVolume = 1f;
	public float musicVolume = 0.375f;
	public float saveTimeout = 1f;

	private string highScorePath;
	private EzSaverLoader saverLoader;
	private float saveTime;

	void Awake() {
		//highScorePath = Application.persistentDataPath + "/highscore.json";
		//LoadHighscore ();
		saverLoader = GetComponent<EzSaverLoader> ();

		if (saverLoader == null)
			return;
		
		saverLoader.Load ();
	}

	void Start() {
		
		if (saverLoader == null)
			return;
		
		saveTime = Time.time + saveTimeout;
		saverLoader.Load ();
	}
	
	// Update is called once per frame
	void Update () {

		if (GameSystem.instance.isMenu || GameManager.instance.gameOver) {
			if (Time.time >= saveTime) {
				
				if (saverLoader == null)
					return;
				
				saverLoader.Save ();
				//AchievementManager.instance.SaveAssets ();
				saveTime = Time.time + saveTimeout;
			}
		}

	}
}
