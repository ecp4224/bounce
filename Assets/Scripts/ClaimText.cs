using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(Text))]
public class ClaimText : MonoBehaviour {
	public Color claimColor;
	public Color timedColor;
	public Text claimText;
	public GameAssets assets {
		get {
			return GameSystem.instance.assets;
		}
	}

	public TimeSpan TimeLeft {
		get {
			return GameSystem.instance.assets.GiftTimeout - GameSystem.instance.assets.TimeSinceLastOpen;
		}
	}

	// Use this for initialization
	void Start () {
		claimText = GetComponent<Text> ();
	}
	
	// Update is called once per frame
	void Update () {
		if (assets.CanClaim) {
			claimText.color = claimColor;
			claimText.text = "CLAIM";
		} else {
			claimText.color = timedColor;
			claimText.text = String.Format ("{0:00}:{1:00}:{2:00}",TimeLeft.TotalHours, TimeLeft.Minutes, TimeLeft.Seconds); 
		}
	}
}
