using UnityEngine;
using System.Collections;
using System.Threading;

public class WallScript : MonoBehaviour 
{
	float speed = 2;
	
	void Start () 
	{
		Destroy(gameObject, 10);
	}

	void Update () 
	{
		transform.position += transform.forward * speed * Time.deltaTime;
	}
}
