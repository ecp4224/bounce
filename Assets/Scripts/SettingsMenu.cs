using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsMenu : MonoBehaviour {

	public GameObject mainMenuUI;

	public void ToggleMusic(){

		//set music from 0 to 1 or from 1 to 0;
	}

	public void ToggleSfx(){

		//set sfx from 0 to 1 or from 1 to 0;
	}

	public void Back(){
	
		mainMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
	}
}
