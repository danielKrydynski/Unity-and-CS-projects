using UnityEngine;
using System.Collections;

public class GuiManager : MonoBehaviour 
{
	public bool isEscaped = false;

	public DBScoreManager dbScoreManger;

	void Start ()
	{
		dbScoreManger = gameObject.GetComponent<DBScoreManager>();
	}

	void Update ()
	{
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			isEscaped = !isEscaped;
		}
	}

	void OnGUI () 
	{
		GUILayout.Label("Score: " + DBScoreManager.score.ToString());

		if (isEscaped)
		{
			/*
			if (GUILayout.Button("Clear Score"))
			{
				PlayerPrefs.DeleteAll();
				ScoreManager.score = 0;
			}
			*/
			if (GUILayout.Button("Quit"))
			{
				//PlayerPrefs.SetInt("Score", ScoreManager.score);
				//PlayerPrefs.Save();
				StartCoroutine(dbScoreManger.UploadScore());
				Application.LoadLevel("Main Menu");
			}
		}
	}
}