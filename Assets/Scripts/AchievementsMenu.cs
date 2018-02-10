using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AchievementsMenu : MonoBehaviour {



	public int numAchievements {
		get {
			int canClaimCount = 0;

			long[] currentAssets = {
				GameSystem.instance.assets.totalScore,
				GameSystem.instance.assets.purosOwned,
				GameSystem.instance.assets.totalBounce,
				GameSystem.instance.assets.linesOwned,
				GameSystem.instance.assets.linesDrawn,
				GameSystem.instance.assets.giftsOpened
			};

			int achievementCount = achievements.Length;

			//for each panel
			for (int i = 0; i < currentAssets.Length; i++) {
				long asset = currentAssets [i];
				int index = i * 4;

				acGroup = new Achievement[] {
					achievements [index],
					achievements [index + 1],
					achievements [index + 2],
					achievements [index + 3]
				};

				//Find all achievements you can unlock
				for (int inx = 0; inx < 4; inx++) {

					Achievement curr = acGroup [inx];
					bool unlocked = GameSystem.instance.assets.achievements [index + inx];

					if (asset >= curr.requirement) {
						if (!unlocked) {
							canClaimCount++;
						}
					}
				}
			}

			return canClaimCount;
		}
	}
	public GameObject portfolioUI;
	public GameObject mainMenuUI;

	//public Achievement[] achievements;
	public Achievement[] achievements {
		get {
			return AchievementManager.instance.achievement;
		}
	}

	public Button[] claimButtons;

	public Text[] achievementStats;
	public Text[] achievementDesc;

	public Image[] trophyImages;
	public Color[] trophyColors;

	public Achievement[] acGroup;


	void Start(){
		LoadAchievements ();
	
	}

	void Update() {
		if (this.gameObject.activeSelf) {
			LoadAchievements ();
		}
		if (this.gameObject.activeSelf) {
			if (Input.GetKeyDown (KeyCode.Escape)) {
				OpenPortfolio ();

			}
		}
	}

	public void OpenPortfolio(){

		portfolioUI.SetActive (true);
		this.gameObject.SetActive (false);
	}

	public void Home(){
		mainMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
	}

	void FallBackHealth ()
	{
		if (GameSystem.instance.assets.maxHealth < 4) {
			GameSystem.instance.assets.maxHealth++;
			AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
		} else {
			Debug.Log ("Exhausted all unlocks..");
		}
	}

	void FallBackPuro ()
	{
		int count = 0;
		foreach (var item in GameSystem.instance.assets.ballPrefabs) {
			if (!item) {
				count++;
				break;
			}
		}
		if (count == 0) {
			FallBackHealth (); //If the player has all the puros, then give them health
			return;
		}

		int index = -1;
		do {
			index = Random.Range(0, GameSystem.instance.assets.ballPrefabs.Length);
		} while (GameSystem.instance.assets.ballPrefabs[index]);

		GameSystem.instance.assets.ballPrefabs [index] = true;
		GameSystem.instance.assets.purosOwned++;
		AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
	}

	void FallBackLineColor ()
	{
		int count = 0;
		foreach (var item in GameSystem.instance.assets.lineColors) {
			if (!item) {
				count++;
				break;
			}
		}
		if (count == 0) {
			FallBackPuro (); //If the player has all the lines, give them a puro
			return;
		}

		int index = -1;
		do {
			index = Random.Range(0, GameSystem.instance.assets.lineColors.Length);
		} while (GameSystem.instance.assets.lineColors[index]);

		GameSystem.instance.assets.lineColors [index] = true;
		GameSystem.instance.assets.linesOwned++;
		AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
	}

	public void Claim(int i) {
		long[] currentAssets = {
			GameSystem.instance.assets.totalScore,
			GameSystem.instance.assets.purosOwned,
			GameSystem.instance.assets.totalBounce,
			GameSystem.instance.assets.linesOwned,
			GameSystem.instance.assets.linesDrawn,
			GameSystem.instance.assets.giftsOpened
		};

		long asset = currentAssets [i];
		int index = i * 4;

		acGroup = new Achievement[] {
			achievements [index],
			achievements [index + 1],
			achievements [index + 2],
			achievements [index + 3]
		};

		//ONLY USE TO CHECK
		bool[] unlockedGroup = new bool[] {
			GameSystem.instance.assets.achievements [index],
			GameSystem.instance.assets.achievements [index + 1],
			GameSystem.instance.assets.achievements [index + 2],
			GameSystem.instance.assets.achievements [index + 3],
		};

		if (!unlockedGroup [0] && acGroup [0].requirement <= asset) {
			//Can unlock
			Achievement next = acGroup[0];
			GameSystem.instance.assets.achievements [index] = true;
			claimButtons [i].interactable = false;

			switch (next.rewardType) {
			case Achievement.RewardType.Money:
				GameSystem.instance.assets.money += next.reward;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
				break;
			case Achievement.RewardType.LineColor:
				int lineReward = next.reward;
				if (GameSystem.instance.assets.lineColors [lineReward]) {
					FallBackLineColor (); //If we already have this line color, then pick a random one
					break;
				}

				GameSystem.instance.assets.lineColors [lineReward] = true;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
				break;
			}
		} else if (!unlockedGroup[1] && acGroup [1].requirement <= asset) {
			//Can unlock
			Achievement next = acGroup[1];
			GameSystem.instance.assets.achievements [index + 1] = true;
			claimButtons [i].interactable = false;

			switch (next.rewardType) {
			case Achievement.RewardType.Money:
				GameSystem.instance.assets.money += next.reward;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
				break;
			case Achievement.RewardType.LineColor:
				int lineReward = next.reward;
				if (GameSystem.instance.assets.lineColors [lineReward]) {
					FallBackLineColor (); //If we already have this line color, then pick a random one
					break;
				}

				GameSystem.instance.assets.lineColors [lineReward] = true;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
				break;
			}
		} else if (!unlockedGroup[2] && acGroup [2].requirement <= asset) {
			//Can unlock
			Achievement next = acGroup[2];
			GameSystem.instance.assets.achievements [index + 2] = true;
			claimButtons [i].interactable = false;

			switch (next.rewardType) {
			case Achievement.RewardType.Money:
				GameSystem.instance.assets.money += next.reward;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
				break;
			case Achievement.RewardType.LineColor:
				int lineReward = next.reward;
				if (GameSystem.instance.assets.lineColors [lineReward]) {
					FallBackLineColor (); //If we already have this line color, then pick a random one
					break;
				}

				GameSystem.instance.assets.lineColors [lineReward] = true;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
				break;
			}
		} else if (!unlockedGroup[3] && acGroup [3].requirement <= asset) {
			//Can unlock
			Achievement next = acGroup[3];
			GameSystem.instance.assets.achievements [index + 3] = true;
			claimButtons [i].interactable = false;

			switch (next.rewardType) {
			case Achievement.RewardType.Money:
				GameSystem.instance.assets.money += next.reward;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
				break;
			case Achievement.RewardType.LineColor:
				int lineReward = next.reward;
				if (GameSystem.instance.assets.lineColors [lineReward]) {
					FallBackLineColor (); //If we already have this line color, then pick a random one
					break;
				}

				GameSystem.instance.assets.lineColors [lineReward] = true;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
				break;
			}
		}

		/*Achievement next = acGroup [0];
		for (int inx = 0; inx < 4; inx++) {
			Achievement curr = acGroup [inx];
			if (curr.unlocked)
				continue;

			if (asset >= curr.requirement) {
				if (inx + 1 < 4) {
					next = acGroup [inx];
					break;
				}
			}
		}
		if (next != null && !next.unlocked) {
			if (asset >= next.requirement) {
				next.unlocked = true;
				claimButtons [i].interactable = false;

				switch (next.rewardType) {
				case Achievement.RewardType.Money:
					GameSystem.instance.assets.money += next.reward;
					AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
					break;
				case Achievement.RewardType.LineColor:
					int lineReward = next.reward;
					if (GameSystem.instance.assets.lineColors [lineReward]) {
						FallBackLineColor (); //If we already have this line color, then pick a random one
						break;
					}

					GameSystem.instance.assets.lineColors [lineReward] = true;
					AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
					break;
				}
			}
		}*/
	}

	public void LoadAchievements(){
		long[] currentAssets = {
			GameSystem.instance.assets.totalScore,
			GameSystem.instance.assets.purosOwned,
			GameSystem.instance.assets.totalBounce,
			GameSystem.instance.assets.linesOwned,
			GameSystem.instance.assets.linesDrawn,
			GameSystem.instance.assets.giftsOpened
		};

		int achievementCount = achievements.Length;

		for (int i = 0; i < currentAssets.Length; i++) {
			long asset = currentAssets [i];
			int index = i * 4;

			acGroup = new Achievement[] {
				achievements [index],
				achievements [index + 1],
				achievements [index + 2],
				achievements [index + 3]
			};


			//claimButtons [i].interactable = false;

			Achievement next = acGroup [0];
			for (int inx = 0; inx < 4; inx++) {
				
				Achievement curr = acGroup [inx];
				bool unlocked = GameSystem.instance.assets.achievements [index + inx];


				if (asset >= curr.requirement) {
					if (!unlocked) {
						claimButtons [i].interactable = true;
						break;
					}
					if (inx + 1 < 4) {
						next = acGroup [inx + 1];
					}
					trophyImages [i].color = trophyColors [inx];
				}
			}

			achievementDesc [i].text = next.description;
			achievementStats [i].text = string.Format ("{0:n0}", asset) + "/" + string.Format ("{0:n0}", next.requirement);
		}
	}
}
