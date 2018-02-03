using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RemoteText : MonoBehaviour {

	public string setting;
	public Text text;
	public int defaultValue;

	// Use this for initialization
	void Start () {
		text = GetComponent<Text>();

		RemoteSettings.Updated += 
			new RemoteSettings.UpdatedEventHandler(HandleRemoteUpdate);
	}
	
	private void HandleRemoteUpdate() {
		int value = RemoteSettings.GetInt (setting, defaultValue);
		text.text = string.Format ("{0:n0}", value);
	}
}
