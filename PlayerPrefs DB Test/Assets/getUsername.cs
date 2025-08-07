using UnityEngine;
using System.Collections;

public class getUsername : MonoBehaviour {
		
		public string stringToEdit = "Hello World";
	public int playerSelect = 1;
	
	void Start ()
	{
		if(PlayerPrefs.HasKey("Player Name"))
		{
			stringToEdit = PlayerPrefs.GetString("Player Name");
		}
	}
		void OnGUI() {
			stringToEdit = GUI.TextField(new Rect(10, 10, 200, 20), stringToEdit, 25);
			
		if (GUI.Button (new Rect (10, 40, 100, 20), "submit"))
		{
			PlayerPrefs.SetString("Player Name", stringToEdit);
			Application.LoadLevel("Level1");
		}
	}
}