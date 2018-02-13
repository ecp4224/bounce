using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour {

	public GameObject settingsMenuUI;
	public GameObject shopMenuUI;
	public GameObject noAdButton;
	public GameObject iapMenuUI;
	public GameObject portfolioMenuUI;
	public GameObject leaderboardMenuUI;
	//public GameObject[] menuWalls;

	public GameObject gear;
    public GameObject alert;
	public ThisCantExistsPls startupAd, bannerAd;

	void Start(){
		GameSystem.instance.isMenu = true;

        if (GameSystem.instance.assets.facebookId > 0)
        {
            DailyHighscore.GenericFacebookLogin();
        }

		/*DailyHighscore.CheckReward(delegate(int trophy)
			{
				if (trophy != -1)
				{
					alert.SetActive(true);
				}
				else
				{
					alert.SetActive(false);
				}
			});*/

		if (SyncSettings.StartAd && !GameSystem.instance.showedAds) {
			if (!GameSystem.instance.assets.ads) {
				return;
			} else {
				startupAd.LoadAd ();
				GameSystem.instance.showedAds = true;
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
		if (!GameSystem.instance.assets.ads) {
			if (noAdButton.activeSelf) {
				noAdButton.SetActive (false);
			}
		}
	}

	public void Play(){
		
		GameSystem.instance.isMenu = false;
		GetComponent<ThisCantExistsPls> ().CancelLoad ();
		SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex + 1);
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
		leaderboardMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
	
	}
}
