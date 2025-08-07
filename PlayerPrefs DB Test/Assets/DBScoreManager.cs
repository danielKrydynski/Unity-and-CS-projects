using UnityEngine;
using System.Collections;

public class DBScoreManager : MonoBehaviour 
{
	public static int score = 0;
	public string playerName = "Timmy";

	[SerializeField] // This makes a private variable show up in the editor's inspector window
	private string url = "https://quasar.missouristate.edu/~jcp545/widgets/submit-score.php";

	public IEnumerator UploadScore () 
	{
		Debug.Log("Upload Score");

		// Create a Web Form
		WWWForm form = new WWWForm ();
		form.AddField("playerName", playerName, System.Text.Encoding.UTF8);
		form.AddField("score", score.ToString(), System.Text.Encoding.UTF8);

		// Send Web Request
		WWW www = new WWW (url, form);
		yield return www;
	}
}