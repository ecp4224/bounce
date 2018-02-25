using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Facebook.Unity;

public class MainMenu : MonoBehaviour {

	public GameObject settingsMenuUI;
	public GameObject shopMenuUI;
	public GameObject noAdButton;
	public GameObject iapMenuUI;
	public GameObject portfolioMenuUI;
	public GameObject leaderboardMenuUI;
	public GameObject claimLeaderboardUI;

	public GameObject gameModeUI;
	//public GameObject[] menuWalls;

	public GameObject gear;
    public GameObject alert;
	public ThisCantExistsPls startupAd, bannerAd;

	private int trophy;

	void Start(){

		GameSystem.instance.assets.initScore = 0;
		GameSystem.instance.canContinue = true;
		
		GameSystem.instance.isMenu = true;

//		if (GameSystem.instance.assets.facebookId > 0 && !FB.IsLoggedIn)
//        {
//			
//            DailyHighscore.GenericFacebookLogin();
//        }

		DailyHighscore.CheckReward(delegate(int trophy)
			{
				this.trophy = trophy;
			});

		if (SyncSettings.StartAd) {
			if (!GameSystem.instance.assets.ads) {
				return;
			} else {
				startupAd.LoadAd ();
				//GameSystem.instance.showedAds = true;
			}
		}

//		#if UNITY_IOS
//		if (iPhone.generation != iPhoneGeneration.iPhone4 && iPhone.generation != iPhoneGeneration.iPhone4S) {
//			if (SyncSettings.MenuAd) {
//				if (!GameSystem.instance.assets.ads)
//					return;
//				else
//					bannerAd.LoadAd ();
//			}
//		}
//		#else
		if (SyncSettings.MenuAd) {
			if (!GameSystem.instance.assets.ads)
				return;
			else
				bannerAd.LoadAd ();
		}
        //		#endif
	}

	void Update(){
		if (trophy == -1)
		{
			alert.SetActive(false);
		}
		else
		{
			alert.SetActive(true);
		}

		if (!GameSystem.instance.assets.ads) {
			if (noAdButton.activeSelf) {
				noAdButton.SetActive (false);
			}
		}
	}

	public void Play(){
		gameModeUI.SetActive(true);
		this.gameObject.SetActive(false);
//GameSystem.instance.isMenu = false;
		//SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex + 1);
	}

	public void OpenShop() {
		shopMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
	}

	public void OpenIAP() {
		iapMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
	}

	public void OpenPortfolio() {
		portfolioMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
	}

	public void OpenSettings(){
		gear.transform.rotation = Quaternion.Euler (Vector3.zero);
		settingsMenuUI.SetActive (true);
		this.gameObject.SetActive (false);

	}

	public void OpenLeaderboard(){
		if (DailyHighscore.HasDailyReward) {
			claimLeaderboardUI.SetActive (true);
			this.gameObject.SetActive (false);
		} else {
			//else
			leaderboardMenuUI.SetActive (true);
			this.gameObject.SetActive (false);
		}
	
	}
}
