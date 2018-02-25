using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameModeSelection : MonoBehaviour
{

	public GameObject mainMenuUI;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void OriginalGame()
	{
		GameSystem.instance.isMenu = false;
		SceneManager.LoadScene (1);
	}

	public void TestGame()
	{
		GameSystem.instance.isMenu = false;
		SceneManager.LoadScene (2);
	}

	public void MainMenu()
	{
		mainMenuUI.SetActive(true);
		this.gameObject.SetActive(false);
	}
}
