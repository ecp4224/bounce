using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PortfolioBallMenu : MonoBehaviour {

	public GameObject mainMenu;
	public GameObject portfolioColorMenu;
	public GameObject achievementMenu;

	public Outline[] buttonOutlines;
	public GameObject[] buttonLocks;
	public Button[] poboButtons;

	public Image[] healthSlots;
	public Image[] health;

	public GameObject achievementAlertUI;
	public Text achievementAlertText;



	public static PortfolioBallMenu instance;


	void Awake(){
		instance = this;
		LoadHealth ();
	}

	void Start() {

		UpdateBallPrefabLocks ();
		UpdateHover ();
		LoadHealth ();
		
	}
	void Update() {

		UpdateBallPrefabLocks ();
		UpdateHover ();
		LoadHealth ();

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
				Back ();

			}
		}

	}

	public void ColorMenu(){
		
		portfolioColorMenu.SetActive (true);
		this.gameObject.SetActive (false);

	}

	public void AchievementMenu(){

		achievementMenu.SetActive (true);
		this.gameObject.SetActive (false);

	}

	public void SelectPrefab(int index){
	
		if (GameSystem.instance.assets.ballPrefabs [index]) {

			//set the prefab in gamemanager to the one selected
			//access shop for ball prefabs

			//GameSystem.instance.ballPrefab = Shop.instance.ballPrefabs [index];
			GameSystem.instance.assets.ballIndex = index;
			UpdateHover ();

		} else {
			return;
		}
	}

	public void Back(){
		
		mainMenu.SetActive (true);
		this.gameObject.SetActive (false);
		
	}

	void UpdateHover(){
		
		for (int i = 0; i < buttonOutlines.Length; i++) {
			if (i == GameSystem.instance.assets.ballIndex) {
				buttonOutlines [i].enabled = true;
			} else {
				buttonOutlines [i].enabled = false;
			}
		}

	}

	public void UpdateBallPrefabLocks(){
		if (buttonLocks != null){
			for (int i = 0; i < buttonLocks.Length; i++) {
				if (GameSystem.instance.assets.ballPrefabs [i]) {
					if (buttonLocks [i].activeSelf) {
						buttonLocks [i].SetActive (false);
						//poboButtons [i].interactable = true;
					} 
				} else {
					//poboButtons [i].interactable = false;
				}
			}
		}
	}

	public void LoadHealth(){

		for (int i = 0; i < GameSystem.instance.assets.maxHealth - 1; i++) {
			health [i].enabled = true;
		}
	
	}
}
