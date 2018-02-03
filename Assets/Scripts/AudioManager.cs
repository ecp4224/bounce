using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour {
	public AudioClip menuTheme;
	public GameAssets assets;
	public AudioSource source;

	public float defaultSfxVolume;
	public float defaultMusicVolume;

	public AudioClip maxItem;
	public AudioClip buyItem;
	public AudioClip ballBounce;
	public AudioClip giftSound;
	AudioSource[] musicSources;
	int activeMusicSourceIndex;

	public static AudioManager instance;

	public float sfxVolume {
		get {
			return assets.sfxVolume;
		}
		set {
			assets.sfxVolume = value;
		}
	}
	public float musicVolume {
		get {
			return assets.musicVolume;
		}
		set {
			assets.musicVolume = value;

			source.volume = value;
		}
	}

	void Awake(){
		if (instance == null) {
			instance = this;

//			musicSources = new AudioSource[2];
//			for (int i = 0; i < 2; i++) {
//				GameObject newMusicSource = new GameObject ("Music source " + (i + 1));
//				musicSources [i] = newMusicSource.AddComponent<AudioSource> ();
//				newMusicSource.transform.parent = transform;
//			}
			DontDestroyOnLoad (gameObject);
		} else {
			Destroy (gameObject);
		}
	}

	void Start() {
		assets = GetComponent<GameAssets>();
		source = GetComponent<AudioSource> ();
		source.volume = assets.musicVolume;


		//PlayMusic (menuTheme, 2);
	}

	public void PlayMusic(AudioClip clip, float fadeDuration = 1){
		activeMusicSourceIndex = 1 - activeMusicSourceIndex;
		musicSources [activeMusicSourceIndex].clip = clip;
		musicSources [activeMusicSourceIndex].Play ();

		StartCoroutine (AnimateMusicCrossfade (fadeDuration));
	}
	public void PlaySound(AudioClip clip, Vector3 pos, float volume = 1f){
		AudioSource.PlayClipAtPoint (clip, pos, sfxVolume * volume);
	}

	IEnumerator AnimateMusicCrossfade(float duration){
		float percent = 0;

		while (percent < 1) {
			percent += Time.deltaTime * 1 / duration;
			musicSources [activeMusicSourceIndex].volume = Mathf.Lerp (0, musicVolume, percent);
			musicSources [1 - activeMusicSourceIndex].volume = Mathf.Lerp (musicVolume, 0, percent);
			yield return null;

		}
	}
}
