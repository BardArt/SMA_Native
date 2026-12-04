using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[AddComponentMenu("Dialogue System/Trigger/Bark On Idle")]
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/bark_on_idle.html")]
	public class BarkOnIdle : BarkStarter
	{
		[Tooltip("Minimum seconds between barks.")]
		public float minSeconds = 5f;

		[Tooltip("Maximum seconds between barks.")]
		public float maxSeconds = 10f;

		[Tooltip("Target to whom bark is addressed. Leave unassigned to just bark into the air.")]
		public Transform target;

		private bool started;

		private void Start()
		{
			started = true;
			StartBarkLoop();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			StartBarkLoop();
		}

		public void StartBarkLoop()
		{
			if (started)
			{
				StopAllCoroutines();
				StartCoroutine(BarkLoop());
			}
		}

		private IEnumerator BarkLoop()
		{
			while (true)
			{
				yield return new WaitForSeconds(Random.Range(minSeconds, maxSeconds));
				if (base.enabled && (!DialogueManager.IsConversationActive || allowDuringConversations) && !DialogueTime.IsPaused)
				{
					TryBark(target);
				}
			}
		}
	}
}
