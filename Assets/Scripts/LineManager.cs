using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineManager : MonoBehaviour {

	public GameObject linePrefab;
	//public GameObject hoveringLinePrefab;

	Line activeLine;
	//Line hoveringLine;

	Vector2 mousePos;

	void Update(){

		#if UNITY_STANDALONE
		if (Input.GetMouseButtonDown (0)) {
			
			GameObject line = Instantiate (linePrefab);
			activeLine = line.GetComponent<Line> ();
		
		}

		if (Input.GetMouseButtonUp (0)) {
			activeLine = null;
		}


		if (activeLine != null) {
			mousePos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
			activeLine.UpdateLine (mousePos);

		}
		#endif
		  
		#if UNITY_IOS
		if (Input.touchCount > 0 && Input.GetTouch (0).phase == TouchPhase.Moved) {
		
			GameObject line = Instantiate (linePrefab);
			activeLine = line.GetComponent<Line> ();

		}

		if (Input.GetTouch (0).phase == TouchPhase.Ended) {

			activeLine = null;
		}

		if (activeLine != null) {
			mousePos = Input.GetTouch (0).position;
		}
		#endif
	}
}
