using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.UI;

public class IAPMenu : MonoBehaviour {

	public GameObject MoneyAddTextPrefab;
	public Transform MoneyAddTextPos;
	public GameObject tooltip;
	public GameObject openGiftUI;
	public ShopMenu shopMenu;
	public float timeOut = 5f;
	public int[] Amounts = new int[] {
		3000,
		16500,
		33000
	};
	public ThisCantExistsPls BannerAd;
	public GameObject[] HourGlasses = new GameObject[0];
	public GameObject removeAdHourGlass;
	public GameObject removeAdsButton;

	void Start()
	{
		if (Application.platform == RuntimePlatform.Android)
		{
			tooltip.SetActive(GameSystem.instance.assets.ads);
			removeAdsButton.SetActive(false); //Not on iphone
		}
		else
		{
			removeAdsButton.SetActive(GameSystem.instance.assets.ads);
			tooltip.SetActive(false); //Not on android
		}
	}

	void Update() {
		if (Application.platform == RuntimePlatform.Android) {
			tooltip.SetActive (GameSystem.instance.assets.ads);
			removeAdsButton.SetActive (false); //Not on iphone
		} else {
			removeAdsButton.SetActive (GameSystem.instance.assets.ads);
			tooltip.SetActive (false); //Not on android
		}
		if (this.gameObject.activeSelf) {
			if (Input.GetKeyDown (KeyCode.Escape)) {
				shopMenu.CashBack ();

			}
		}

	}

	private Dictionary<int, GameObject> asyncCache = new Dictionary<int, GameObject> ();
	public void BuyCoins(int index)
	{
		int amount = Amounts [index];
		GameObject hourGlass = HourGlasses [index];

		if (hourGlass.activeSelf)
			return;

		if (asyncCache.ContainsKey (amount)) {
			asyncCache.Remove (amount);
		}
		asyncCache.Add(amount, hourGlass);

		hourGlass.SetActive (true);
		GameSystem.instance.iap.BuyCoins (amount, BoughtCoins, OnCoinsFail);
	}
	public void RemoveAds(){

		if (removeAdHourGlass.activeSelf) {
			return;
		}

		//process purchase and remove ads ;-;
		removeAdHourGlass.SetActive (true);

		GameSystem.instance.iap.BuyRemoveAds (RemovedAds, OnAdsFail);
	}

	private void SpawnText(string txt) {
		GameObject text = Instantiate (MoneyAddTextPrefab,MoneyAddTextPos) as GameObject;
		Destroy (text, 2f);
		text.GetComponent<Text> ().text = txt;
		text.transform.SetParent (this.transform);
	}

	PurchaseProcessingResult BoughtCoins(Product product) 
	{
		//The 3rd index is the amount
		//bounce_buy_coins_##
		int amount = int.Parse(product.definition.id.Split('_')[3]);

		if (asyncCache.ContainsKey (amount)) {
			var hourglass = asyncCache [amount];

			if (hourglass != null) {
				hourglass.SetActive (false);
			}
			asyncCache.Remove (amount);
		}

		#if UNITY_ANDROID
		GameSystem.instance.assets.ads = false;
		Destroy (BannerAd);
		#endif

		AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);
		GameSystem.instance.assets.money += amount;
		SpawnText ("+" + string.Format("{0:n0}", amount));

		return PurchaseProcessingResult.Complete;
	}

	PurchaseProcessingResult RemovedAds(Product product) {
		GameSystem.instance.assets.ads = false;
		Destroy (BannerAd);
		removeAdHourGlass.SetActive (false);
		removeAdsButton.SetActive (false);


		return PurchaseProcessingResult.Complete;
	}

	void OnAdsFail(Product product) {
		removeAdHourGlass.SetActive (false);
	}

	void OnCoinsFail(Product product) {
		//The 3rd index is the amount
		//bounce_buy_coins_##
		int amount = int.Parse(product.definition.id.Split('_')[3]);

		var hourglass = asyncCache[amount];

		if (hourglass != null) {
			hourglass.SetActive (false);
		}
	}

	public void ClaimGift(){
		if (GameSystem.instance.assets.CanClaim) {
			openGiftUI.SetActive (true);
			this.gameObject.SetActive (false);
		}
	}
}
