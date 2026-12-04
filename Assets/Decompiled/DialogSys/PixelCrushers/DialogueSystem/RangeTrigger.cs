using UnityEngine;
using UnityEngine.Events;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/range_trigger.html")]
	[AddComponentMenu("Dialogue System/Actor/Range Trigger")]
	public class RangeTrigger : MonoBehaviour
	{
		[Tooltip("These conditions must be true for the Range Trigger to affect GameObjects and components and invoke events")]
		public Condition condition;

		[Tooltip("Activate these GameObjects on trigger enter, deactivate them on trigger exit")]
		public GameObject[] gameObjects;

		[Tooltip("Enable these components on trigger enter, disable them on trigger exit")]
		public Component[] components;

		public UnityEvent onEnter = new UnityEvent();

		public UnityEvent onExit = new UnityEvent();

		public void OnTriggerEnter(Collider other)
		{
			if (condition.IsTrue(other.transform))
			{
				SetTargets(value: true);
			}
		}

		public void OnTriggerExit(Collider other)
		{
			if (condition.IsTrue(other.transform))
			{
				SetTargets(value: false);
			}
		}

		public void OnTriggerEnter2D(Collider2D other)
		{
			if (condition.IsTrue(other.transform))
			{
				SetTargets(value: true);
			}
		}

		public void OnTriggerExit2D(Collider2D other)
		{
			if (condition.IsTrue(other.transform))
			{
				SetTargets(value: false);
			}
		}

		private void SetTargets(bool value)
		{
			GameObject[] array = gameObjects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value);
			}
			Component[] array2 = components;
			foreach (Component component in array2)
			{
				if (component is Collider)
				{
					(component as Collider).enabled = value;
				}
				else if (component is Renderer)
				{
					(component as Renderer).enabled = value;
				}
				else if (component is Animation)
				{
					(component as Animation).enabled = value;
				}
				else if (component is Animator)
				{
					(component as Animator).enabled = value;
				}
				else if (component is Behaviour)
				{
					(component as Behaviour).enabled = value;
				}
				else if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Internal error - Range Trigger doesn't know how to handle {1} of type {2}", new object[3]
					{
						"Dialogue System",
						component,
						component.GetType().Name
					}));
				}
			}
			if (value)
			{
				onEnter.Invoke();
			}
			else
			{
				onExit.Invoke();
			}
		}
	}
}
