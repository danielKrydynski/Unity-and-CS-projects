using UnityEngine;
using System.Collections;

public class ScoreManager : MonoBehaviour 
{
	public static int score = 0;

	void Start () 
	{
		if (PlayerPrefs.HasKey("Score"))
		{
			score = PlayerPrefs.GetInt("Score");
		}
		else
		{
			score = 0;
		}
	}
}