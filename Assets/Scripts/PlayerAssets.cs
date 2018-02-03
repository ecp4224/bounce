using System.Collections;
using System.Collections.Generic;
using System;

using UnityEngine;

[Serializable]
public class PlayerAssets {

	public double giftCountdown;
	public int highScore;
	public int money = 100000;
	public int maxHealth = 1;
	public bool ads = false;
	public bool[] ballPrefabs = { true, false, false, false, false, false, false, false, false };
	public bool[] lineColors = {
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

	public bool[] achievements = {
		false, false, false,
		false, false, false, 
		false, false, false,
		false, false, false, 
		false, false, false,
		false, false, false, 
		false, false, false,
		false, false, false, 
		false, false, false,
		false, false, false
	};

	public int ballIndex = 0;
	public int colorIndex = 0;

	public float sfxVolume = 1f;
	public float musicVolume = 0.375f;
}
