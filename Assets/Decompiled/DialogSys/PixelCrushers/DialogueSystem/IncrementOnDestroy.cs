using UnityEngine;
using UnityEngine.Events;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/increment_on_destroy.html")]
	[AddComponentMenu("Dialogue System/Actor/Increment On Destroy")]
	public class IncrementOnDestroy : MonoBehaviour
	{
		public enum IncrementOn
		{
			Destroy,
			Disable
		}

		[Tooltip("Increment on Destroy or Disable.")]
		public IncrementOn incrementOn;

		[Tooltip("Increment this Dialogue System variable.")]
		public string variable = string.Empty;

		[Tooltip("Increment the variable by this amount. Use a negative value to decrement.")]
		public int increment = 1;

		[Tooltip("After incrementing, ensure that the variable is at least this value.")]
		public int min;

		[Tooltip("After incrementing, ensure that the variable is no more than this value.")]
		public int max = 100;

		[Tooltip("Optional alert message to show when incrementing.")]
		public string alertMessage = string.Empty;

		[Tooltip("Duration to show alert, or 0 to use default duration.")]
		public float alertDuration;

		[Tooltip("If set, only increment if the conditions are true.")]
		public Condition condition = new Condition();

		public UnityEvent onIncrement = new UnityEvent();

		private bool listenForOnDestroy;

		protected string ActualVariableName
		{
			get
			{
				if (!string.IsNullOrEmpty(variable))
				{
					return variable;
				}
				return OverrideActorName.GetInternalName(base.transform);
			}
		}

		public void OnEnable()
		{
			listenForOnDestroy = true;
			PersistentDataManager.RegisterPersistentData(base.gameObject);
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
			if (incrementOn == IncrementOn.Destroy)
			{
				TryIncrement();
			}
		}

		public void OnDisable()
		{
			PersistentDataManager.UnregisterPersistentData(base.gameObject);
			if (incrementOn == IncrementOn.Disable)
			{
				TryIncrement();
			}
		}

		public void TryIncrement()
		{
			if (!Application.isPlaying || DialogueManager.Instance == null || DialogueManager.DatabaseManager == null || DialogueManager.MasterDatabase == null || !listenForOnDestroy || !condition.IsTrue(null))
			{
				return;
			}
			int num = Mathf.Clamp(DialogueLua.GetVariable(ActualVariableName).AsInt + increment, min, max);
			DialogueLua.SetVariable(ActualVariableName, num);
			DialogueManager.SendUpdateTracker();
			if (!string.IsNullOrEmpty(alertMessage) && !(DialogueManager.Instance == null))
			{
				if (Mathf.Approximately(0f, alertDuration))
				{
					DialogueManager.ShowAlert(alertMessage);
				}
				else
				{
					DialogueManager.ShowAlert(alertMessage, alertDuration);
				}
			}
			onIncrement.Invoke();
		}
	}
}
