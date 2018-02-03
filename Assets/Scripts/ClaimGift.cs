using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClaimGift : MonoBehaviour {

	public GameObject mainMenuUI;

	public GameObject giftBox;
	public GameObject homeButton;

	public Image[] puroSprites;
	public BallSpawner spawner;
	public GameObject coinSack;

	public Text amount;

	public FlatFX flatfx;
	public Vector2 flatfxPos;

	public bool CanClaim {
		get {
			return GameSystem.instance.assets.CanClaim;
		}
	}

	// Use this for initialization
	void Start () {
		flatfx = GameObject.Find("FlatFX").GetComponent<FlatFX>();

	}


	public void Back(){

		foreach (Image im in puroSprites) {
			if(im.enabled)
				im.enabled = false;
		}
		if (coinSack.activeSelf)
			coinSack.SetActive (false);

		if (amount.gameObject.activeSelf)
			amount.gameObject.SetActive(false);


		mainMenuUI.SetActive (true);
		homeButton.SetActive (false);
		this.gameObject.SetActive (false);
	}

	public IEnumerator IClaimGift(float waitTime){

		yield return new WaitForSeconds (waitTime);
		flatfx.AddEffect (flatfxPos, 4);
		homeButton.SetActive (true);
		giftBox.SetActive (false);
		//Destroy (giftBox);
		Debug.Log (GameSystem.instance.assets.giftsOpened);
		if (GameSystem.instance.assets.giftsOpened == 0) {
			if (GameSystem.instance.assets.purosOwned == 9) {


				int prng = (int)Random.Range (100, 1000);
				GameSystem.instance.assets.money += prng;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);


				coinSack.gameObject.SetActive (true);
				amount.text = prng.ToString ();
				amount.gameObject.SetActive (true);

			} else {
				int prng = Random.Range (1, GameSystem.instance.assets.ballPrefabs.Length);

				while (GameSystem.instance.assets.ballPrefabs [prng] == true) {
					prng = Random.Range (1, GameSystem.instance.assets.ballPrefabs.Length);
				}

				GameSystem.instance.assets.ballPrefabs [prng] = true;
				GameSystem.instance.assets.purosOwned++;

				puroSprites [prng - 1].enabled = true;
				AudioManager.instance.PlaySound (AudioManager.instance.giftSound, Camera.main.transform.position);

				spawner.SpawnBall (prng);

			}
		} else {
			var chance = Random.Range (0f, 101f);
			Debug.Log (chance + " <= " + SyncSettings.BallChance);
			if (chance <= SyncSettings.BallChance) {
				int prng = Random.Range (1, GameSystem.instance.assets.ballPrefabs.Length);

				while (GameSystem.instance.assets.ballPrefabs [prng] == true) {
					prng = Random.Range (1, GameSystem.instance.assets.ballPrefabs.Length);
				}

				GameSystem.instance.assets.ballPrefabs [prng] = true;
				GameSystem.instance.assets.purosOwned++;

				puroSprites [prng - 1].enabled = true;
				AudioManager.instance.PlaySound (AudioManager.instance.giftSound, Camera.main.transform.position);

				spawner.SpawnBall (prng);
			} else {
				Debug.Log ("got money");

				int prng = (int)Random.Range (100, 1000);
				GameSystem.instance.assets.money += prng;
				AudioManager.instance.PlaySound (AudioManager.instance.buyItem, Camera.main.transform.position);

				coinSack.gameObject.SetActive (true);
				amount.text = prng.ToString ();
				amount.gameObject.SetActive (true);
			}
		}

		GameSystem.instance.assets.giftsOpened++;

		GameSystem.instance.assets.lastOpen = System.DateTime.Now.Ticks;
	}

	public void ClaimGiftButton(){
		if (CanClaim) {
			
			giftBox.SetActive (true); //Make sure it's visible before we start
			StartCoroutine (IClaimGift (3.5f));
		} else {
			Debug.Log ("Cant claim");
		}
	}

}
