using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsMenu : MonoBehaviour {

	public GameObject mainMenuUI;
	public GameObject[] soundUI;
	public GameObject[] musicUI;
	public GameObject restoreButton;

	public AudioSource music;
	public AudioManager audio;
	public GameAssets assets;

	public Rotate2D gear;


	private bool IsMusicOff {
		get {
			return audio.musicVolume == 0f;
		}
	}
	private bool IsSfxOff {
		get {
			return audio.sfxVolume == 0f;
		}
	}

	void Start() {
		if (Application.platform == RuntimePlatform.Android) {
			restoreButton.SetActive (false);
		} else {
			restoreButton.SetActive (true); //Not on android
		}

		audio = AudioManager.instance;
		assets = GameSystem.instance.assets;
		music = audio.source;

		if (IsMusicOff) {
			musicUI [0].SetActive (false);
			musicUI [1].SetActive (true);
		} else {
			musicUI [0].SetActive (true);
			musicUI [1].SetActive (false);
		}

		if (IsSfxOff) {
			soundUI [0].SetActive (false);
			soundUI [1].SetActive (true);
		} else {
			soundUI [0].SetActive (true);
			soundUI [1].SetActive (false);
		}
	}

	void Update() {
		if (IsMusicOff) {
			musicUI [0].SetActive (false);
			musicUI [1].SetActive (true);
		} else {
			musicUI [0].SetActive (true);
			musicUI [1].SetActive (false);
		}

		if (IsSfxOff) {
			soundUI [0].SetActive (false);
			soundUI [1].SetActive (true);
		} else {
			soundUI [0].SetActive (true);
			soundUI [1].SetActive (false);
		}

		if (this.gameObject.activeSelf) {
			if (Input.GetKeyDown (KeyCode.Escape)) {
				Back ();

			}
		}
	}

	public void ToggleMusic(){

		//set music from 0 to 1 or from 1 to 0;
		/*if (musicUI [0].activeSelf) {
			musicUI [0].SetActive (false);
			musicUI [1].SetActive (true);
		} else {
			musicUI [0].SetActive (true);
			musicUI [1].SetActive (false);
		}*/

		audio.musicVolume = IsMusicOff ? audio.defaultMusicVolume : 0f;
	}

	public void ToggleSfx(){

		//set sfx from 0 to 1 or from 1 to 0;



		audio.sfxVolume = IsSfxOff ? audio.defaultSfxVolume : 0f;
	}

	public void Back(){
	
		mainMenuUI.SetActive (true);
		this.gameObject.SetActive (false);
	}

	public void RestorePurchases(){
		GameSystem.instance.iap.RestorePurchases ();
	
	}
}
