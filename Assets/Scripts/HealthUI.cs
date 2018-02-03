using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthUI : MonoBehaviour {

	public GameObject[] healthIcons;
	public GameObject[] emptyHealthIcons;

	public static HealthUI instance;

	void Awake(){
		instance = this;
	}

	void Start(){
		SetHealthUI ();
	}

	void SetHealthUI(){
		//if maxhealth = 1, no icons
		//if maxhealth = 2, index 0 only
		//if maxhealth = 3, index 0 and 1 icons
		//if maxhealth = 4, index 0 1 2
		for (int i = 0; i < GameSystem.instance.assets.maxHealth - 1; i++) {
			healthIcons [i].SetActive (true);
		}
	}
}
