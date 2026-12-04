using UnityEngine;

public class Door_Automatic : MonoBehaviour
{
	public Animator doorAnim;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			doorAnim.SetTrigger("Open");
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			doorAnim.SetTrigger("Close");
		}
	}
}
