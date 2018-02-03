using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour {

	public GameObject tutorialLine;
	public Image tutorialHoveringLine;
	public Image tutorialFingerCursor;

	// Use this for initialization
	void Start () {
		//waittime should be length of tutorial animation;
		StartCoroutine (DrawTutorialLine (1.5f));
			
	}
	
	IEnumerator DrawTutorialLine(float waitTime){
		
		yield return new WaitForSeconds (waitTime);
		tutorialHoveringLine.enabled = false;
		tutorialFingerCursor.enabled = false;
		tutorialLine.SetActive (true);
	
	}
}
