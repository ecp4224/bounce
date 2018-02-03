using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageIndicator : MonoBehaviour {

	//TODO: Add soundfx for damage indicator
	public GameObject damageIndiciatorUI;
	public static DamageIndicator instance;

	void Awake(){
		instance = this;
	}

	public void IndicateDamage(){

		damageIndiciatorUI.SetActive (true);
		StartCoroutine (SetUIFalse (0.5f, damageIndiciatorUI));
	}

	IEnumerator SetUIFalse(float waitTime,GameObject ui){
		
		yield return new WaitForSeconds (waitTime);
		ui.SetActive (false);

	}
}
