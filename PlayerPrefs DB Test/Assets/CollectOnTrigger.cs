using UnityEngine;
using System.Collections;

public class CollectOnTrigger : MonoBehaviour 
{
	public int scoreValue = 10;

	void OnTriggerEnter (Collider other)
	{
		DBScoreManager.score += scoreValue;
		Destroy(gameObject);
	}
}