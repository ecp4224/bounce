using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class ShopConfirmation : MonoBehaviour {
	public GameObject IAPMenu;
	public GameObject ShopMenu;
	public GameObject MoneySubtractTextPrefab;
	public Transform MoneySubtractTextPos;
	public BallSpawner spawner;
	//public Image BuyButton;
	public int BallCost {
		get {
			return SyncSettings.BallCost;
		}
	}
	public int LineCost {
		get {
			return SyncSettings.LineCost;
		}
	}
	public int HealthCost {
		get {
			return SyncSettings.HealthCost;
		}
	}

	public void BuyBall(){
		
		//need to only randomly buy index 0-5, 6-8 will be achievables

		if (GameSystem.instance.assets.money < BallCost) {
			OpenIAPMenu ();
			return;
		} else {
			//create bool[]
			//set array values to assets
			//randomly select a false index to true
			int count = 0;
			foreach (var item in GameSystem.instance.assets.ballPrefabs) {
				if (!item) {
					count++;
					break;
				}
			}
			if (count == 0) {
				AudioManager.instance.PlaySound (AudioManager.instance.maxItem, Camera.main.transform.position,2f);


				SpawnText ("MAX");
				return;
			}

			int index = -1;
			do {
				index = Random.Range(1, GameSystem.instance.assets.ballPrefabs.Length);
			} while (GameSystem.instance.assets.ballPrefabs[index]);

			spawner.SpawnBall (index);
			AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
			GameSystem.instance.assets.ballPrefabs [index] = true;
			GameSystem.instance.assets.money -= BallCost;
			GameSystem.instance.assets.purosOwned++;
			SpawnText ("-" + string.Format("{0:n0}", BallCost));

		}



	
	}

	public void BuyHealth(){
		if (GameSystem.instance.assets.money < HealthCost) {
			OpenIAPMenu ();
			return;
		} else if (GameSystem.instance.assets.maxHealth < 4) {
			
			GameSystem.instance.assets.maxHealth++;

			SpawnText ("-" + string.Format("{0:n0}", HealthCost));
			AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
			GameSystem.instance.assets.money -= HealthCost;
		} else {
			AudioManager.instance.PlaySound (AudioManager.instance.maxItem, Camera.main.transform.position);

			SpawnText ("MAX");


		}



	}

	public void BuyColor(){


		//need to only randomly buy index 0-19, 20-24 will be achievables

		if (GameSystem.instance.assets.money < LineCost) {
			OpenIAPMenu ();
			return;
		} else {
			//create bool[]
			//set array values to assets
			//randomly select a false index to true
			int count = 0;
			foreach (var item in GameSystem.instance.assets.lineColors) {
				if (!item) {
					count++;
					break;
				}
			}
			if (count == 0) {
				AudioManager.instance.PlaySound (AudioManager.instance.maxItem, Camera.main.transform.position);


				SpawnText ("MAX");
				return;
			}

			int index = -1;
			do {
				index = Random.Range(0, GameSystem.instance.assets.lineColors.Length);
			} while (GameSystem.instance.assets.lineColors[index]);


			AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
			GameSystem.instance.assets.lineColors [index] = true;
			GameSystem.instance.assets.money -= LineCost;
			GameSystem.instance.assets.linesOwned++;
			SpawnText ("-" + string.Format("{0:n0}", LineCost));
		}

	}
	public void Back(){

		ShopMenu.SetActive (true);
		this.gameObject.SetActive (false);

	}

	private void SpawnText(string txt) {
		GameObject text = Instantiate (MoneySubtractTextPrefab, MoneySubtractTextPos) as GameObject;
		Destroy (text, 2f);
		text.GetComponent<Text> ().text = txt;
		text.transform.SetParent (this.transform);
	}

	public void OpenIAPMenu(){
		IAPMenu.SetActive (true);
		this.gameObject.SetActive (false);

	}
}
