using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PortfolioColorMenu : MonoBehaviour {

	public GameObject portfolioBallMenu;
	public GameObject mainMenuUI;
	public GameObject achievementMenu;

	public Outline[] buttonOutlines;
	public LineManager lineManager;
	public GameObject[] buttonLocks;
	public Button[] colorButtons;

	public GameObject achievementAlertUI;
	public Text achievementAlertText;

	void Start(){
		UpdateLineColorLocks ();
		lineManager = FindObjectOfType<LineManager> ().GetComponent<LineManager> ();
		UpdateHover ();
	}
	void Update(){
		UpdateLineColorLocks ();
		lineManager = FindObjectOfType<LineManager> ().GetComponent<LineManager> ();
		UpdateHover ();

		if (achievementMenu.GetComponent<AchievementsMenu> ().numAchievements == 0) {
			achievementAlertUI.SetActive (false);
		} else {
			achievementAlertUI.SetActive (true);
		}

		if (achievementAlertText.text != achievementMenu.GetComponent<AchievementsMenu> ().numAchievements.ToString ()) {
			achievementAlertText.text = achievementMenu.GetComponent<AchievementsMenu> ().numAchievements.ToString ();
		}

		if (this.gameObject.activeSelf) {
			if (Input.GetKeyDown (KeyCode.Escape)) {
				BallMenu ();

			}
		}
	}

	public void BallMenu(){
		
		portfolioBallMenu.SetActive (true);
		this.gameObject.SetActive (false);


	}


	public void AchievementMenu(){

		achievementMenu.SetActive (true);
		this.gameObject.SetActive (false);

	}

	public void SelectPrefab(int index){
		if (GameSystem.instance.assets.lineColors [index]) {
			lineManager.linePrefab = Shop.instance.lineColors [index];
			GameSystem.instance.assets.colorIndex = index;
			UpdateHover ();
		} else {
			return;
		}


	}

	public void Back(){

		mainMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
	}

	void UpdateHover(){

		for (int i = 0; i < buttonOutlines.Length; i++) {
			if (i == GameSystem.instance.assets.colorIndex) {
				buttonOutlines [i].enabled = true;
			} else {
				buttonOutlines [i].enabled = false;
			}
		}

	}

	public void UpdateLineColorLocks(){
		if (buttonLocks != null) {
			for (int i = 0; i < buttonLocks.Length; i++) {
				if (GameSystem.instance.assets.lineColors [i]) {
					if (buttonLocks [i].activeSelf){
						buttonLocks [i].SetActive (false);
						//colorButtons [i].interactable = true;
					} 
				} else {
					//colorButtons [i].interactable = false;
				}
			}
		}
	}
}
