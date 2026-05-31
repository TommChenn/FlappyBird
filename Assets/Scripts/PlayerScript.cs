using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour 
{		
	public static int score = 0;
	public Text scoreText;
	void Update () 
	{
		if (Input.GetMouseButtonDown(0))
		{
			GetComponent<Rigidbody>().velocity = new Vector3(0, 6, 0);
			GetComponent<AudioSource>().Play();
		}
		scoreText.text = "Score : " + score.ToString();
	}

    private void OnTriggerExit(Collider other)
    {
        score++;
    }

    private void OnCollisionEnter(Collision collision)
    {
		SceneManager.LoadScene("Result");
    }
}
