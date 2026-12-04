using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/timeline_trigger.html")]
	[AddComponentMenu("Dialogue System/Trigger/Timeline Trigger")]
	public class TimelineTrigger : DialogueEventStarter
	{
		[DialogueTriggerEvent]
		public DialogueTriggerEvent trigger = DialogueTriggerEvent.OnUse;

		[Tooltip("Playable Director through which to play the timeline. If a Timeline is assigned, play it when the trigger fires.")]
		public PlayableDirector playableDirector;

		[Tooltip("If Playable Director above is unassigned, or if no asset is assigned to the Playable Director, play this Timeline asset when the trigger fires.")]
		public TimelineAsset timelineAsset;

		public Condition condition;

		[Tooltip("(Optional) Bind these GameObjects to the Timeline's tracks.")]
		public List<GameObject> bindings = new List<GameObject>();

		private bool tryingToStart;

		private bool listenForOnDestroy;

		public void OnBarkEnd(Transform actor)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnBarkEnd)
			{
				TryStart(actor);
			}
		}

		public void OnConversationEnd(Transform actor)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnConversationEnd)
			{
				TryStart(actor);
			}
		}

		public void OnSequenceEnd(Transform actor)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnSequenceEnd)
			{
				TryStart(actor);
			}
		}

		public void OnUse(Transform actor)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnUse)
			{
				TryStart(actor);
			}
		}

		public void OnUse(string message)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnUse)
			{
				TryStart(null);
			}
		}

		public void OnUse()
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnUse)
			{
				TryStart(null);
			}
		}

		public void OnTriggerEnter(Collider other)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerEnter)
			{
				TryStart(other.transform);
			}
		}

		public void OnTriggerEnter2D(Collider2D other)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerEnter)
			{
				TryStart(other.transform);
			}
		}

		public void OnTriggerExit(Collider other)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerExit)
			{
				TryStart(other.transform);
			}
		}

		public void OnTriggerExit2D(Collider2D other)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerExit)
			{
				TryStart(other.transform);
			}
		}

		public void OnCollisionEnter(Collision collision)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnCollisionEnter)
			{
				TryStart(collision.collider.transform);
			}
		}

		public void OnCollisionEnter2D(Collision2D collision)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerEnter)
			{
				TryStart(collision.collider.transform);
			}
		}

		public void OnCollisionExit(Collision collision)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerExit)
			{
				TryStart(collision.collider.transform);
			}
		}

		public void OnCollisionExit2D(Collision2D collision)
		{
			if (base.enabled && trigger == DialogueTriggerEvent.OnTriggerExit)
			{
				TryStart(collision.collider.transform);
			}
		}

		public void Awake()
		{
			if (playableDirector == null)
			{
				playableDirector = GetComponent<PlayableDirector>();
			}
			if (playableDirector == null && timelineAsset != null)
			{
				playableDirector = base.gameObject.AddComponent<PlayableDirector>();
			}
			if (playableDirector != null && playableDirector.playableAsset == null)
			{
				playableDirector.playableAsset = timelineAsset;
			}
		}

		public void Start()
		{
			if (trigger == DialogueTriggerEvent.OnStart)
			{
				StartCoroutine(StartAfterOneFrame());
			}
		}

		public void OnEnable()
		{
			listenForOnDestroy = true;
			if (trigger == DialogueTriggerEvent.OnEnable)
			{
				StartCoroutine(StartAfterOneFrame());
			}
		}

		public void OnDisable()
		{
			if (listenForOnDestroy && trigger == DialogueTriggerEvent.OnDisable)
			{
				TryStart(null);
			}
		}

		public void OnLevelWillBeUnloaded()
		{
			listenForOnDestroy = false;
		}

		public void OnApplicationQuit()
		{
			listenForOnDestroy = false;
		}

		public void OnDestroy()
		{
			if (listenForOnDestroy && trigger == DialogueTriggerEvent.OnDestroy)
			{
				TryStart(null);
			}
		}

		private IEnumerator StartAfterOneFrame()
		{
			yield return null;
			TryStart(null);
		}

		public void TryStart(Transform actor)
		{
			if (tryingToStart)
			{
				return;
			}
			tryingToStart = true;
			try
			{
				if (condition == null || condition.IsTrue(actor))
				{
					SetBindings();
					playableDirector.Play();
					DestroyIfOnce();
				}
			}
			finally
			{
				tryingToStart = false;
			}
		}

		private void SetBindings()
		{
			TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
			if (timelineAsset == null)
			{
				return;
			}
			for (int i = 0; i < bindings.Count; i++)
			{
				if (bindings[i] != null)
				{
					TrackAsset outputTrack = timelineAsset.GetOutputTrack(i);
					if (outputTrack != null)
					{
						playableDirector.SetGenericBinding(outputTrack, bindings[i]);
					}
				}
			}
		}
	}
}
