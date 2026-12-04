using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace PixelCrushers.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/quest_log_window.html#questIndicator")]
	[AddComponentMenu("Dialogue System/Miscellaneous/Quest Indicators/Quest State Listener")]
	public class QuestStateListener : MonoBehaviour
	{
		[Serializable]
		public class QuestStateIndicatorLevel
		{
			[Tooltip("Quest state to listen for.")]
			public QuestState questState;

			[Tooltip("Conditions that must also be true.")]
			public Condition condition;

			[Tooltip("Indicator level to use when this quest state is reached.")]
			public int indicatorLevel;

			public UnityEvent onEnterState = new UnityEvent();
		}

		[Serializable]
		public class QuestEntryStateIndicatorLevel
		{
			[Tooltip("Quest entry number.")]
			public int entryNumber;

			[Tooltip("Quest entry state to listen for.")]
			public QuestState questState;

			[Tooltip("Conditions that must also be true.")]
			public Condition condition;

			[Tooltip("Indicator level to use when this quest state is reached.")]
			public int indicatorLevel;

			public UnityEvent onEnterState = new UnityEvent();
		}

		[QuestPopup(true)]
		public string questName;

		public QuestStateIndicatorLevel[] questStateIndicatorLevels = new QuestStateIndicatorLevel[0];

		public QuestEntryStateIndicatorLevel[] questEntryStateIndicatorLevels = new QuestEntryStateIndicatorLevel[0];

		private QuestStateDispatcher m_questStateDispatcher;

		private QuestStateIndicator m_questStateIndicator;

		private bool m_started;

		private void Awake()
		{
			m_questStateDispatcher = UnityEngine.Object.FindObjectOfType<QuestStateDispatcher>();
			m_questStateIndicator = GetComponent<QuestStateIndicator>();
			if (m_questStateDispatcher == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning("Dialogue System: " + base.name + ": Can't find a QuestStateDispatcher on the Dialogue Manager.", this);
				}
				base.enabled = false;
			}
		}

		private IEnumerator Start()
		{
			yield return null;
			if (base.enabled)
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log("Dialogue System: " + base.name + ": Listening for state changes to quest '" + questName + "'.", this);
				}
				m_started = true;
				m_questStateDispatcher.AddListener(this);
				UpdateIndicator();
			}
		}

		private void OnEnable()
		{
			if (m_started)
			{
				m_questStateDispatcher.AddListener(this);
			}
		}

		private void OnDisable()
		{
			if (m_questStateDispatcher != null)
			{
				m_questStateDispatcher.RemoveListener(this);
			}
		}

		public void OnChange()
		{
			UpdateIndicator();
		}

		public void UpdateIndicator()
		{
			QuestState questState = QuestLog.GetQuestState(questName);
			for (int i = 0; i < questStateIndicatorLevels.Length; i++)
			{
				QuestStateIndicatorLevel questStateIndicatorLevel = questStateIndicatorLevels[i];
				if (questState == questStateIndicatorLevel.questState && questStateIndicatorLevel.condition.IsTrue(null))
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.Log("Dialogue System: " + base.name + ": Quest '" + questName + "' changed to state " + questState.ToString() + ".", this);
					}
					if (m_questStateIndicator != null)
					{
						m_questStateIndicator.SetIndicatorLevel(this, questStateIndicatorLevel.indicatorLevel);
					}
					questStateIndicatorLevel.onEnterState.Invoke();
				}
			}
			for (int j = 0; j < questEntryStateIndicatorLevels.Length; j++)
			{
				QuestEntryStateIndicatorLevel questEntryStateIndicatorLevel = questEntryStateIndicatorLevels[j];
				QuestState questEntryState = QuestLog.GetQuestEntryState(questName, questEntryStateIndicatorLevel.entryNumber);
				if (questEntryState == questEntryStateIndicatorLevel.questState && questEntryStateIndicatorLevel.condition.IsTrue(null))
				{
					if (DialogueDebug.LogInfo)
					{
						Debug.Log("Dialogue System: " + base.name + ": Quest '" + questName + "' entry " + questEntryStateIndicatorLevel.entryNumber + " changed to state " + questEntryState.ToString() + ".", this);
					}
					if (m_questStateIndicator != null)
					{
						m_questStateIndicator.SetIndicatorLevel(this, questEntryStateIndicatorLevel.indicatorLevel);
					}
					questEntryStateIndicatorLevel.onEnterState.Invoke();
				}
			}
		}
	}
}
