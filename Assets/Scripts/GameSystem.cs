using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSystem : MonoBehaviour {
	public static GameSystem instance;

	//other objects that don't destroyOnLoad()
	//or "static" objects
	public Purchaser iap;
	public GameAssets assets;
	public float rewardAdRetry = 45 * 60; //45 minutes * 60 seconds

	public bool canContinue;

	public bool isMenu = true;
	public bool showedAds = false;

	//public GameObject ballPrefab;
	//TODO Remove

	void Awake() {
		if (instance == null) {
			instance = this;
			DontDestroyOnLoad (gameObject);
		} else {
			Destroy (gameObject);
		}

		assets = GetComponent<GameAssets> ();
		iap = GetComponent<Purchaser> ();
	}

	// Use this for initialization
	void Start () {
		//ballPrefab = Shop.instance.ballPrefabs [this.assets.ballIndex];
		LineManager.instance.linePrefab = Shop.instance.lineColors [this.assets.colorIndex];
	}
}
