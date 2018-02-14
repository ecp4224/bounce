using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Continue : MonoBehaviour {

	//load ad at beginning
	//if loading is gucci, show continue


	public ThisCantExistsPls RewardAdPlacement;
	public GameObject GameoverUI;
	public Button YesButton;
	public Button NoButton;
	public GameObject ReadyButton;
	public Text countdownText;
	float countdownLength = 10;
	public bool buttonPressed=false;

	void Awake(){
		countdownText.text = countdownLength.ToString ();
		buttonPressed = false;
	}


	void Update(){
		if (this.gameObject.activeSelf) {
			if (!buttonPressed) {
				if (countdownLength > 0) {
					countdownLength -= Time.unscaledDeltaTime;
					countdownText.text = Mathf.Round (countdownLength).ToString ();
				} else {
					GameOver ();
				}
			}
		}
	}

	public void Reset() {
		buttonPressed = true;
		WatchAd ();
	}

	public void GameOver(){
		GameManager.instance.gameOver = true;
		GameoverUI.SetActive (true);
		this.gameObject.SetActive (false);
		GameoverUI.GetComponent<GameOver>().OnGameOver();
	
	}

	public void Ready() {
		Time.timeScale = 1;
		GameSystem.instance.assets.initScore = GameManager.instance.score;
		YesButton.interactable=true;
		NoButton.interactable=true;
		SceneManager.LoadScene (SceneManager.GetActiveScene ().buildIndex);
	}

	public void WatchAd() {

//		if (playedAd)
//			return;

//		BackButton.enabled = false;
//		RetryButton.enabled = false;
//		hourGlass.SetActive (true);
		YesButton.interactable=false;
		NoButton.interactable=false;

		this.RewardAdPlacement.Play (delegate {
			//			playedAd = true;
			//			videoAdButton.interactable = false;
			//			AnimateGold(100);
			//			BackButton.enabled = true;
			//			RetryButton.enabled = true;
			//			hourGlass.SetActive (false);
			ReadyButton.SetActive(true);
			countdownText.gameObject.SetActive(false);
		});

		/*this.RewardAdPlacement.LoadAd (
			null, //OnLoaded
			delegate(string error) {
				MNPopup popup = new MNPopup ("Failed", "The video couldn't be loaded:\n" + error);
				popup.AddAction ("Ok", () => {Debug.Log("Ok action callback");});
				popup.AddDismissListener (() => {Debug.Log("dismiss listener");});
				popup.Show ();
				YesButton.interactable=true;
				NoButton.interactable=true;
				GameOver();
				//			BackButton.enabled = true;
				//			RetryButton.enabled = true;
				//			hourGlass.SetActive (false);
			},
			delegate {
	//			playedAd = true;
	//			videoAdButton.interactable = false;
	//			AnimateGold(100);
	//			BackButton.enabled = true;
	//			RetryButton.enabled = true;
	//			hourGlass.SetActive (false);
				ReadyButton.SetActive(true);
				countdownText.gameObject.SetActive(false);


			}
		);*/
	}
}
