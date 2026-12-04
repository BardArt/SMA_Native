using System;
using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/condition_observer.html")]
	[AddComponentMenu("Dialogue System/Trigger/Condition Observer")]
	public class ConditionObserver : MonoBehaviour
	{
		[Serializable]
		public class SendMessageAction
		{
			public GameObject gameObject;

			public string message = "OnUse";

			public string parameter = string.Empty;
		}

		[Tooltip("Frequency in seconds between checks.")]
		public float frequency = 1f;

		[Tooltip("Destroy this component after the condition is true.")]
		public bool once;

		[Tooltip("Refer to this GameObject when evaluating the Condition.")]
		public GameObject observeGameObject;

		public Condition condition = new Condition();

		[Tooltip("Set this quest's state when the condition is true.")]
		public string questName = string.Empty;

		[Tooltip("Set the quest to this state when the condition is true.")]
		[QuestState]
		public QuestState questState;

		[Tooltip("Run this Lua code when the condition is true. Leave blank to skip.")]
		public string luaCode = string.Empty;

		[Tooltip("Play this sequence when the condition is true. Leave blank to skip.")]
		public string sequence = string.Empty;

		[Tooltip("Show this alert message when the condition is true. Leave blank to skip.")]
		public string alertMessage = string.Empty;

		[Tooltip("Localized text table to use for the alert message.")]
		public LocalizedTextTable localizedTextTable;

		public SendMessageAction[] sendMessages = new SendMessageAction[0];

		[HideInInspector]
		public bool useQuestNamePicker = true;

		private bool started;

		private void Start()
		{
			started = true;
			StartObserving();
		}

		private void OnEnable()
		{
			if (started)
			{
				StartObserving();
			}
		}

		private void OnDisable()
		{
			StopObserving();
		}

		private void StartObserving()
		{
			StopObserving();
			StartCoroutine(Observe());
		}

		private void StopObserving()
		{
			StopAllCoroutines();
		}

		private IEnumerator Observe()
		{
			yield return new WaitForSeconds(UnityEngine.Random.value);
			while (true)
			{
				Check();
				yield return new WaitForSeconds(frequency);
			}
		}

		public void Check()
		{
			Transform interactor = ((!(observeGameObject == null)) ? observeGameObject.transform : null);
			if (condition.IsTrue(interactor))
			{
				Fire();
			}
		}

		public void Check(GameObject gameObject)
		{
			observeGameObject = gameObject;
			Check();
		}

		public void Check(string gameObjectName)
		{
			GameObject gameObject = Tools.GameObjectHardFind(gameObjectName);
			if (gameObject != null)
			{
				observeGameObject = gameObject;
			}
			Check();
		}

		public void Fire()
		{
			if (!string.IsNullOrEmpty(questName))
			{
				QuestLog.SetQuestState(questName, questState);
			}
			if (!string.IsNullOrEmpty(luaCode))
			{
				Lua.Run(luaCode, DialogueDebug.LogInfo);
				DialogueManager.CheckAlerts();
			}
			if (!string.IsNullOrEmpty(sequence))
			{
				DialogueManager.PlaySequence(sequence);
			}
			if (!string.IsNullOrEmpty(alertMessage))
			{
				string message = alertMessage;
				if (localizedTextTable != null && localizedTextTable.ContainsField(alertMessage))
				{
					message = localizedTextTable[alertMessage];
				}
				DialogueManager.ShowAlert(message);
			}
			SendMessageAction[] array = sendMessages;
			foreach (SendMessageAction sendMessageAction in array)
			{
				if (sendMessageAction.gameObject != null && !string.IsNullOrEmpty(sendMessageAction.message))
				{
					sendMessageAction.gameObject.SendMessage(sendMessageAction.message, sendMessageAction.parameter, SendMessageOptions.DontRequireReceiver);
				}
			}
			DialogueManager.SendUpdateTracker();
			if (once)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}
}
