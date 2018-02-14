using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Linq;

public class AchievementManager : MonoBehaviour {

	//public AchievementHolder holder;
	private string highScorePath;

	public static AchievementManager instance;

	public Achievement[] achievement {
		get {
			return defaultAchievements;
		} set {
			defaultAchievements = value;
		}
	}

	public Achievement[] defaultAchievements;

	void Awake() {
		if (instance == null) {
			instance = this;
			DontDestroyOnLoad (gameObject);
		} else {
			Destroy (gameObject);
			return; //Stop execution
		}


		highScorePath = Application.persistentDataPath + "/achievement.json";
		//LoadHighscore ();
	}

	[System.Obsolete("AchievementManager no longer saves")]
	public void SaveAssets(){
		//string json = JsonUtility.ToJson (holder);
		//File.WriteAllText (highScorePath, json);

		//Debug.Log (highScorePath + "\n" + json);
	}

	public class AchievementHolder {
		public Achievement[] arr;

		public AchievementHolder(Achievement[] defaults) {
			arr = defaults;
		}
	}
}
