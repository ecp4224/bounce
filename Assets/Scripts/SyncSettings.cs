using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SyncSettings : MonoBehaviour {
	public static SyncSettings instance;

	public int DefaultLineCost = 2000;
	public int DefaultBallCost = 4000;
	public int DefaultHealthCost = 10000;
	public int DefaultBallChance = 5;
	public string DefaultServerUrl = "http://neptr.edkek.io:8090";
	public string DefaultPlayStoreUrl = "https://play.google.com/store/apps/details?id=com.kpegames18.bouncy";
	public string DefaultAppleStoreUrl = "itms-apps://itunes.apple.com/us/app/quick-bounce/id1343382950?mt=8";
	public bool DefaultMenuAd = false;
	public bool DefaultStartAd = true;
	public bool DefaultAfterGameAd = false;
	public bool DefaultInGameAd = false;
	public bool DefaultRewardAd = false;
	public static int LineCost{ get; private set; }
	public static int BallChance {get; private set; }
	public static int BallCost{ get; private set; }
	public static int HealthCost{ get; private set; }
	public static bool MenuAd { get; private set; }
	public static bool StartAd { get; private set; }
	public static bool InGameAd { get; private set; }
	public static bool AfterGameAd { get; private set; }
	public static string ServerUrl { get; private set; }
	public static bool RewardAd { get; private set; }
	public static string AppleStoreUrl { get; private set; }
	public static string PlayStoreUrl { get; private set; }

	void Awake() {
		if (instance == null) {
			instance = this;
			DontDestroyOnLoad (gameObject);
			SetDefaults ();
		} else {
			Destroy (gameObject);
		}
	}

	void SetDefaults() {
		LineCost = DefaultLineCost;
		BallCost = DefaultBallCost;
		HealthCost = DefaultHealthCost;
		MenuAd = DefaultMenuAd;
		StartAd = DefaultStartAd;
		AfterGameAd = DefaultAfterGameAd;
		BallChance = DefaultBallChance;
		ServerUrl = DefaultServerUrl;
		RewardAd = DefaultRewardAd;
		AppleStoreUrl = DefaultAppleStoreUrl;
		PlayStoreUrl = DefaultPlayStoreUrl;
	}

	void Start () {
		

		RemoteSettings.Updated += 
			new RemoteSettings.UpdatedEventHandler(HandleRemoteUpdate);
	}

	private void HandleRemoteUpdate(){
		LineCost 
		= RemoteSettings.GetInt ("LineCost", DefaultLineCost);
		BallCost
		= RemoteSettings.GetInt ("BallCost", DefaultBallCost);
		HealthCost
		= RemoteSettings.GetInt ("HealthCost", DefaultHealthCost);
		MenuAd
		= RemoteSettings.GetBool ("MenuAd", DefaultMenuAd);
		StartAd
		= RemoteSettings.GetBool ("StartAd", DefaultStartAd);
		AfterGameAd
		= RemoteSettings.GetBool ("AfterGameAd", DefaultAfterGameAd);
		BallChance
		= RemoteSettings.GetInt ("BallChance", DefaultBallChance);
		InGameAd
		= RemoteSettings.GetBool ("InGameAd", DefaultInGameAd);
		DefaultServerUrl
		= RemoteSettings.GetString ("ServerUrl", DefaultServerUrl);
		RewardAd
		= RemoteSettings.GetBool("RewardAd", DefaultRewardAd);
		PlayStoreUrl
		= RemoteSettings.GetString ("PlayStoreUrl", DefaultPlayStoreUrl);
		AppleStoreUrl
		= RemoteSettings.GetString ("AppleStoreUrl", DefaultAppleStoreUrl);
	}
}
