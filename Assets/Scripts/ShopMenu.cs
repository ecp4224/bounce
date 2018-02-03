using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;

public class ShopMenu : MonoBehaviour {

	public GameObject mainMenuUI;
	public GameObject cashMenuUI;
	public GameObject openGiftUI;
	//public GameObject MoneyAddTextPrefab;
	//public Transform MoneyAddTextPos;
	public GameObject[] PurchaseableUI;
	public int[] Costs;



	void Update(){



		//take out later
		if(Input.GetKeyDown(KeyCode.Space)){
			GameSystem.instance.assets.ballPrefabs = new bool[]{ true, false, false, false, false, false, false, false, false };
			GameSystem.instance.assets.lineColors = new bool[] {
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
		}
	}

	public void Back() {

		mainMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
		cashMenuUI.SetActive (false);
	}

	public void CashBack() {
		this.gameObject.SetActive (true);
		cashMenuUI.SetActive (false);
	}

	public void CashShop() {
		this.gameObject.SetActive (false);
		cashMenuUI.SetActive (true);
	}





	/*public void Buy(int itemIndex){
		//Purchase health
//		if (GameSystem.instance.assets.money < Costs[itemIndex]) {
//			//not enough moneys
//			PurchaseableUI[itemIndex].GetComponent<ShopConfirmation>().BuyButton.color = Color.gray;
//		} else {
//			PurchaseableUI[itemIndex].GetComponent<ShopConfirmation>().BuyButton.color = Color.green;
//		}

		PurchaseableUI[itemIndex].SetActive(true);
		this.gameObject.SetActive (false);

		if (itemIndex == 0) {
			

		} else if (itemIndex == 1) {
			//Purchase random ball prefab
			if (GameSystem.instance.assets.money <= 1000) {
				//not enough moneys
				PurchaseableUI[1].GetComponent<ShopConfirmation>().BuyButton.color = Color.gray;
			} else {
				PurchaseableUI[1].GetComponent<ShopConfirmation>().BuyButton.color = Color.green;
			}
			PurchaseableUI[1].SetActive(true);
			this.gameObject.SetActive (false);


		} else if (itemIndex == 2) {
			if (GameSystem.instance.assets.money <= 100) {
				//not enough moneys
				PurchaseableUI[2].GetComponent<ShopConfirmation>().BuyButton.color = Color.gray;
			} else {
				PurchaseableUI[2].GetComponent<ShopConfirmation>().BuyButton.color = Color.green;
			}
			//Purchase random color
			PurchaseableUI[2].SetActive(true);
			this.gameObject.SetActive (false);


		}

	}*/

	public void ClaimGift(){
		if (GameSystem.instance.assets.CanClaim) {
			openGiftUI.SetActive (true);
			this.gameObject.SetActive (false);
		}
	}
}
