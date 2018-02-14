using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AudienceNetwork;
using System;

public class ThisCantExistsPls : MonoBehaviour {

	public enum AddType { RewardVideo, Fullscreen, Banner }

	public string iosPlacementId;
	public string androidPlacementId;
	public string webPlacementId;
	public bool StartOnLoad = true;
	public bool Played = false;
	public AddType AdType;

	private Action loaded, watchedAd;
	private Action<string> fail;

	private bool IsLoading = false;
	private bool Canceled = false;

	private InterstitialAd interstitialAd;
	private AdView adView;
	private RewardedVideoAd rewardedVideoAd;

	void Awake ()
	{
		Canceled = false;
	}

	public void LoadAd(Action action = null, Action<string> fail = null, Action watchedVideo = null) 
	{
		#if UNITY_IOS
		string placementId = iosPlacementId;
		#elif UNITY_ANDROID
		string placementId = androidPlacementId;
		#else
		string placementId = webPlacementId;
		#endif

		if (action != null)
			this.loaded = action;
		if (fail != null)
			this.fail = fail;
		if (watchedAd != null)
			this.watchedAd = watchedAd;



		switch (AdType) {	
		case AddType.Banner:
			LoadBanner (placementId);
			break;
		case AddType.Fullscreen:
			LoadFullscreen (placementId);
			break;
		case AddType.RewardVideo:
			LoadRewardVideo (placementId);
			break;
		}
	}

		public void Play(Action watched = null) {
		if (Played)
			return;

		if (watched != null)
			this.watchedAd = watched;

		switch (AdType) {	
		case AddType.Banner:
			double height = AudienceNetwork.Utility.AdUtility.convert (Screen.height);
			this.adView.Show (height + 50);
			Played = true;
		break;
		case AddType.Fullscreen:
			this.interstitialAd.Show ();
			Played = true;
		break;
		case AddType.RewardVideo:
			this.rewardedVideoAd.Show ();
		break;
		}
	}

	private void LoadRewardVideo(string placementId) {
		if (IsLoading)
			return;

		IsLoading = true;
		// Create the rewarded video unit with a placement ID (generate your own on the Facebook app settings).
		// Use different ID for each ad placement in your app.
		RewardedVideoAd rewardedVideoAd = new RewardedVideoAd (placementId);
		this.rewardedVideoAd = rewardedVideoAd;
		this.rewardedVideoAd.Register (this.gameObject);

		// Set delegates to get notified on changes or when the user interacts with the ad.
		this.rewardedVideoAd.RewardedVideoAdDidLoad = (delegate() {
			if (Canceled)
				return;	
			Debug.Log ("RewardedVideo ad loaded.");

			if (StartOnLoad) {
				this.rewardedVideoAd.Show();
			}

			IsLoading = false;

			if (loaded != null)
				loaded ();
		});
		rewardedVideoAd.RewardedVideoAdDidFailWithError = (delegate(string error) {
			Debug.Log ("RewardedVideo ad failed to load with error: " + error);
			IsLoading = false;
			if (fail != null)
				fail(error);
		});
		rewardedVideoAd.RewardedVideoAdWillLogImpression = (delegate() {
			Debug.Log ("RewardedVideo ad logged impression.");
		});
		rewardedVideoAd.RewardedVideoAdDidClick = (delegate() {
			Debug.Log ("RewardedVideo ad clicked.");
		});
		rewardedVideoAd.RewardedVideoAdComplete = delegate() {

			Played = true;
			if(watchedAd!=null)
				watchedAd();
		};

		// Initiate the request to load the ad.
		this.rewardedVideoAd.LoadAd ();
	}

	private void LoadBanner(string placementId) {
		if (IsLoading)
			return;

		IsLoading = true;

		AdView adView = new AdView (placementId, AdSize.BANNER_HEIGHT_50);
		this.adView = adView;
		this.adView.Register (this.gameObject);

		// Set delegates to get notified on changes or when the user interacts with the ad.
		this.adView.AdViewDidLoad = (delegate() {
			if (Canceled)
				return;	

			Debug.Log ("Ad view loaded.");

			IsLoading = false;

			if (StartOnLoad) {
				double height = AudienceNetwork.Utility.AdUtility.convert(Screen.height);
				this.adView.Show (height + 50);
				Played = true;
			}
			if (loaded != null)
				loaded();
		});
		adView.AdViewDidFailWithError = (delegate(string error) {
			Debug.Log ("Ad view failed to load with error: " + error);
			IsLoading = false;
			if (fail != null)
				fail(error);
		});
		adView.AdViewWillLogImpression = (delegate() {
			Debug.Log ("Ad view logged impression.");
		});
		adView.AdViewDidClick = (delegate() {
			Debug.Log ("Ad view clicked.");
		});

		// Initiate a request to load an ad.
		adView.LoadAd ();
	}

	public void CancelLoad ()
	{
		Canceled = true;
	}

	private void LoadFullscreen(string placementId) {
		if (IsLoading)
			return;

		IsLoading = true;

		// Create the interstitial unit with a placement ID (generate your own on the Facebook app settings).
		// Use different ID for each ad placement in your app.
		InterstitialAd interstitialAd = new InterstitialAd (placementId);
		this.interstitialAd = interstitialAd;
		this.interstitialAd.Register (this.gameObject);

		// Set delegates to get notified on changes or when the user interacts with the ad.
		this.interstitialAd.InterstitialAdDidLoad = (delegate() {
			if (Canceled)
				return;	

			Debug.Log ("Interstitial ad loaded.");
			IsLoading = false;
			//double height = AudienceNetwork.Utility.AdUtility.convert(Screen.height);
			if (StartOnLoad) {
				this.interstitialAd.Show ();
				Played = true;
			}
			if (loaded != null)
				loaded();
		});
		interstitialAd.InterstitialAdDidFailWithError = (delegate(string error) {
			Debug.Log ("Interstitial ad failed to load with error: " + error);
			IsLoading = false;
			if (fail != null)
				fail(error);
		});
		interstitialAd.InterstitialAdWillLogImpression = (delegate() {
			Debug.Log ("Interstitial ad logged impression.");
		});
		interstitialAd.InterstitialAdDidClick = (delegate() {
			Debug.Log ("Interstitial ad clicked.");
		});

		// Initiate the request to load the ad.
		this.interstitialAd.LoadAd ();
	}

	void OnDestroy ()
	{
		// Dispose of banner ad when the scene is destroyed
		if (this.adView) {
			this.adView.Dispose ();
			Debug.Log ("adView was destroyed!");
		}

		if (this.interstitialAd) {
			this.interstitialAd.Dispose ();
			Debug.Log ("interstitialAd was destroyed!");
		}

		if (this.rewardedVideoAd) {
			this.rewardedVideoAd.Dispose ();
			Debug.Log ("rewardedVideoAd was destroyed!");
		}
	}
}
