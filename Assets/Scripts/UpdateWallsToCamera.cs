using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateWallsToCamera : MonoBehaviour {

	public GameObject top;
	public GameObject bottom;
	public GameObject left;
	public GameObject right;


	// Use this for initialization
	void Start () {

		UpdateWalls ();

	}
	
	void UpdateWalls(){
		
		top.transform.position = new Vector3 (top.transform.position.x, Camera.main.orthographicSize +0.15f, top.transform.position.z);
		bottom.transform.position = new Vector3 (bottom.transform.position.x, -Camera.main.orthographicSize-0.15f, top.transform.position.z);

		float width = (Camera.main.orthographicSize) * Camera.main.aspect;

		right.transform.position = new Vector3 (9.85f - width, right.transform.position.y, right.transform.position.z);
		left.transform.position = new Vector3 (10.15f + width, left.transform.position.y, left.transform.position.z);

	}
}
