using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LeaderboardClaim : MonoBehaviour {
	public GameObject[] rewardUIArray;
	public int[] rewardAmounts;
	public GameObject mainMenuUI;
	public GameObject LeaderboardMenuUI;
	public int rewardAmount;

	void Update(){
		if (this.gameObject.activeSelf) {
			if (DailyHighscore.HasDailyReward) {
				if (DailyHighscore.Placement <= 4) {
					if (!rewardUIArray [DailyHighscore.Placement - 1].activeSelf) {
						rewardUIArray [DailyHighscore.Placement - 1].SetActive (true);
						rewardAmount = rewardAmounts [DailyHighscore.Placement - 1];
					}
				} else {
					//ignore?
				}
			}
		}

		DailyHighscore.ClaimReward ();
	}

	public void Home(){

		mainMenuUI.SetActive (true);
		this.gameObject.SetActive (false);

		GameSystem.instance.assets.money += rewardAmount;
		AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
		rewardUIArray.ToList ().ForEach (g => g.SetActive (false));
	
	}
	public void OpenLeaderboardMenu(){

		LeaderboardMenuUI.SetActive (true);
		this.gameObject.SetActive (false);

		GameSystem.instance.assets.money += rewardAmount;
		AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
		rewardUIArray.ToList ().ForEach (g => g.SetActive (false));
	}
}
