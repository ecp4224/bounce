using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using AudienceNetwork;
using UnityEngine.UI;
using UnityEngine.Analytics;
using AOT;

public class GameOver : MonoBehaviour {

	//public bool CanWatchAd = true;
	public Text moneyText;
	public Button videoAdButton;
	public float updateDuration = 1300f;
	private int startMoney;
	private int targetMoney;
	private float startTime;
	private bool playedAd = false;

	public ThisCantExistsPls GameoverAdPlacement;
	public ThisCantExistsPls RewardAdPlacement;
	public int ratePointSeperation = 150;
	public Button BackButton;
	public Button RetryButton;
	public GameObject hourGlass;

	void Start() {
		if (SyncSettings.AfterGameAd) {
			if (!GameSystem.instance.assets.ads)
				return;
			else
				GameoverAdPlacement.LoadAd ();
		}

		if (!SyncSettings.RewardAd)
		{
			videoAdButton.interactable = false;
		}
		else
		{
			videoAdButton.interactable = true;
		}

		if (!GameSystem.instance.assets.rated) {
			if (GameSystem.instance.assets.totalScore - GameSystem.instance.assets.ratedLastAsked > ratePointSeperation) 
			{
				MNRateUsPopup rateUs = new MNRateUsPopup ("Having Fun?", "You should rate us on the App Store, it helps a lot :)", "Sure!", "Nah", "Maybe later..");
				rateUs.SetAppleId (SyncSettings.AppleStoreUrl);
				rateUs.SetAndroidAppUrl (SyncSettings.PlayStoreUrl);
				rateUs.AddDeclineListener (() => { 
					Debug.Log("rate us declined");
					GameSystem.instance.assets.rated = true; //Set to true so we don't remind them
				});
				rateUs.AddRemindListener (() => { 
					Debug.Log("remind me later");
					GameSystem.instance.assets.ratedLastAsked = GameSystem.instance.assets.totalScore;
				});
				rateUs.AddRateUsListener (() => {
					GameSystem.instance.assets.rated = true;
				});
				rateUs.AddDismissListener (() => { 
					Debug.Log ("rate us dialog dismissed :(");
					GameSystem.instance.assets.ratedLastAsked = GameSystem.instance.assets.totalScore;
				});
				rateUs.Show ();
			}
		}
	}

	public void OnGameOver() {
		AnimateGold (GameManager.instance.score);
		GameSystem.instance.assets.totalScore += GameManager.instance.score;

		Analytics.CustomEvent ("GameOver", new Dictionary<string, object> () {
			{"score", GameManager.instance.score},
			{"total_score", GameSystem.instance.assets.totalScore},
			{"money",GameSystem.instance.assets.money}
		});
	}

	void AnimateGold(int amount) {
		startMoney = GameSystem.instance.assets.money;
		GameSystem.instance.assets.money += amount;
		targetMoney = GameSystem.instance.assets.money;

		//Use realtimeSinceStartup since Time.time will not move
		//when Time.scale = 0
		startTime = Time.realtimeSinceStartup;

		Debug.Log (startMoney + ", " + targetMoney);
	}

	void Update() {

		int money = (int)Money.Ease (startMoney, targetMoney, updateDuration, Time.realtimeSinceStartup - startTime);
		moneyText.text = string.Format("{0:n0}", money);

		//Use realtimeSinceStartup since Time.time will not move
		//when Time.scale = 0
		/*if (startMoney < targetMoney && Time.realtimeSinceStartup >= nextUpdate) {
			startMoney++;
			Debug.Log (startMoney);
			nextUpdate = Time.realtimeSinceStartup + updateInterval;
		}*/
	}

	public void Retry() {
		SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex);
		Time.timeScale = 1;

	}

	public void Menu() {
		GameSystem.instance.isMenu = true;
		SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex - 1);
		Time.timeScale = 1;
	}

	public void WatchAd() {

		if (playedAd)
			return;

		BackButton.enabled = false;
		RetryButton.enabled = false;
		hourGlass.SetActive (true);

		RewardAdPlacement.LoadAd (delegate {
			playedAd = true;
			videoAdButton.interactable = false;
			AnimateGold(100);
			BackButton.enabled = true;
			RetryButton.enabled = true;
			hourGlass.SetActive (false);
		}, delegate(string error) {
			MNPopup popup = new MNPopup ("Failed", "The video couldn't be loaded:\n" + error);
			popup.AddAction ("Ok", () => {Debug.Log("Ok action callback");});
			popup.AddDismissListener (() => {Debug.Log("dismiss listener");});
			popup.Show ();

			BackButton.enabled = true;
			RetryButton.enabled = true;
			hourGlass.SetActive (false);
		});
	}


	public void Close() {
		var oldscore = GameObject.FindGameObjectWithTag ("GM").GetComponent<GameManager> ().score;

		SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex);

		GameObject.FindGameObjectWithTag ("GM").GetComponent<GameManager> ().score = oldscore;
	}
}
