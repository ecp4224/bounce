using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate2D : MonoBehaviour {

	public float rotateSpeed;
	
	// Update is called once per frame
	void Update () {

		this.gameObject.transform.Rotate (new Vector3 (0, 0, rotateSpeed) * Time.deltaTime);

	}
}
