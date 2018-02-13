using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineManager : MonoBehaviour {

	public GameObject linePrefab;
	public GameObject hoveringLinePrefab;

	Line activeLine;
	Line hoveringLine;

	GameObject hoverLine;

	Vector2 drawPos;
	public static LineManager instance;

	void Awake(){
		instance = this;
	}

	void Update(){

		#if UNITY_STANDALONE
		if (Input.GetMouseButtonDown (0)) {
			
			GameObject line = Instantiate (linePrefab);
			activeLine = line.GetComponent<Line> ();

			hoverLine = Instantiate (hoveringLinePrefab);
			hoveringLine = hoverLine.GetComponent<Line> ();

			drawPos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
			activeLine.UpdateLine (drawPos);
		
		}

		if (Input.GetMouseButtonUp (0)) {

			if(activeLine!=null){
			drawPos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
			activeLine.UpdateLine (drawPos);
			}

			Destroy(hoverLine);
			GameSystem.instance.assets.linesDrawn++;

			activeLine = null;
			hoveringLine = null;
		}


		if (hoveringLine != null) {
			
			drawPos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
			hoveringLine.UpdateLine (drawPos);

		}
		if (Input.GetMouseButton(0) && hoveringLine==null){
			activeLine = null;
		}

		#endif
		  
		#if UNITY_IOS

		//start new touch code

		if(Input.touchCount>0){
			if(Input.GetTouch(0).phase == TouchPhase.Began){
				
				GameObject line = Instantiate (linePrefab);
				activeLine = line.GetComponent<Line> ();

				hoverLine = Instantiate (hoveringLinePrefab);
				hoveringLine = hoverLine.GetComponent<Line> ();

				drawPos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
				activeLine.UpdateLine (drawPos);

			}
		}

		if(Input.touchCount<1){
			if(activeLine!=null){
				drawPos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
				activeLine.UpdateLine (drawPos);
				GameSystem.instance.assets.linesDrawn++;

				//Destroy(hoverLine);

				activeLine = null;
				//hoveringLine = null;
			}

			//If nothing is touching the screen
			//and there's still a hover line
			//even if there isn't an activeLine (??)
			if (hoverLine != null) {
				Destroy(hoverLine);
				hoverLine = null;
			}
		}

		if (hoveringLine != null) {
			drawPos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
			hoveringLine.UpdateLine (drawPos);
		}

		if (Input.touchCount>0 && hoveringLine==null){
			activeLine = null;
		}

		//Debug.Log("Is Touching: ");

		#endif

		#if UNITY_ANDROID

		if(Input.touchCount>0){
		if(Input.GetTouch(0).phase == TouchPhase.Began){

		GameObject line = Instantiate (linePrefab);
		activeLine = line.GetComponent<Line> ();

		hoverLine = Instantiate (hoveringLinePrefab);
		hoveringLine = hoverLine.GetComponent<Line> ();

		drawPos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
		activeLine.UpdateLine (drawPos);

		}
		}

		if(Input.touchCount<1){
		if(activeLine!=null){
		drawPos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
		activeLine.UpdateLine (drawPos);
		GameSystem.instance.assets.linesDrawn++;

		Destroy(hoverLine);

		activeLine = null;
		hoveringLine = null;
		}
		}

		if (hoveringLine != null) {
		drawPos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
		hoveringLine.UpdateLine (drawPos);
		}

		if (Input.touchCount>0 && hoveringLine==null){
		activeLine = null;
		}

		//ßDebug.Log("Is Touching: ");


		#endif
	}
}
