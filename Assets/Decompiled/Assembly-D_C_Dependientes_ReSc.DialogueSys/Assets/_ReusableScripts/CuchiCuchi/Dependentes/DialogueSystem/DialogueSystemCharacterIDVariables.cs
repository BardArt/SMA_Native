using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[RequireComponent(typeof(DialogueSystemEvents))]
	public class DialogueSystemCharacterIDVariables : Singleton<DialogueSystemCharacterIDVariables>
	{
		public const string actorIDVarName = "ActorID";

		public const string conversantIDVarName = "ConversantID";

		public const string actorFirstNameVarName = "ActorFirst";

		public const string conversantFirstNameVarName = "ConversantFirst";

		public const string actorNameVarName = "Actor";

		public const string conversantNameVarName = "Conversant";

		public const string actorFirstNameDialogue = "[lua( Variable[\"ActorFirst\"] )]";

		public const string conversantFirstNameDialogue = "[lua( Variable[\"ConversantFirst\"] )]";

		public const string actorNameDialogue = "[lua( Variable[\"Actor\"] )]";

		public const string conversantNameDialogue = "[lua( Variable[\"Conversant\"] )]";

		[ReadOnlyUI]
		[SerializeField]
		private bool m_esperandoLiberarFastForward;

		private Coroutine m_esperarLiberarFastForwardCoroutine;

		private DialogueSystemEvents m_DialogueSystemEvents;

		[ReadOnlyUI]
		[SerializeField]
		private string m_lastActorID;

		[ReadOnlyUI]
		[SerializeField]
		private string m_lastConversantID;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_enConversacion;

		[ReadOnlyUI]
		[SerializeField]
		private Character m_actor;

		[ReadOnlyUI]
		[SerializeField]
		private Character m_conversant;

		public bool esperandoLiberarFastForward => m_esperandoLiberarFastForward;

		public DialogueSystemEvents dialogueSystemEvents => m_DialogueSystemEvents;

		public bool enConversacion => m_enConversacion;

		public Character actor => m_actor;

		public Character conversant => m_conversant;

		public string lastActorID => m_lastActorID;

		public string lastConversantID => m_lastConversantID;

		protected override void DoAwake()
		{
			base.DoAwake();
			m_DialogueSystemEvents?.conversationEvents?.onConversationEnd.AddListener(OnConversationEnd);
			m_DialogueSystemEvents?.conversationEvents?.onConversationStart.AddListener(OnConversationStart);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			m_DialogueSystemEvents?.conversationEvents?.onConversationEnd.RemoveListener(OnConversationEnd);
			m_DialogueSystemEvents?.conversationEvents?.onConversationStart.RemoveListener(OnConversationStart);
		}

		public void ForceToSetActorsVariables(ICharacterUnico actor, ICharacterUnico conversant)
		{
			m_lastActorID = null;
			m_lastConversantID = null;
			if (actor != null)
			{
				m_lastActorID = actor.ID_Unico.ToString();
				DialogueLua.SetVariable("ActorID", m_lastActorID);
				DialogueLua.SetVariable("ActorFirst", actor.nombre);
			}
			if (conversant != null)
			{
				m_lastConversantID = conversant.ID_Unico.ToString();
				DialogueLua.SetVariable("ConversantID", m_lastConversantID);
				DialogueLua.SetVariable("ConversantFirst", conversant.nombre);
			}
		}

		private IEnumerator EsperarLiberarFastForwardRutine()
		{
			while (Singleton<GeneralInputProxy>.instance.dialogueSystem.acciones.FastForward.IsPressed())
			{
				yield return null;
			}
			m_esperandoLiberarFastForward = false;
			m_esperarLiberarFastForwardCoroutine = null;
		}

		public void OnConversationStart(Transform actor)
		{
			OnConversationEnd(actor);
			m_enConversacion = true;
			if (Singleton<GeneralInputProxy>.instance.dialogueSystem.acciones.FastForward.IsPressed())
			{
				m_esperandoLiberarFastForward = true;
				if (m_esperarLiberarFastForwardCoroutine == null)
				{
					m_esperarLiberarFastForwardCoroutine = StartCoroutine(EsperarLiberarFastForwardRutine());
				}
			}
			Transform currentActor = DialogueManager.CurrentActor;
			Transform currentConversant = DialogueManager.CurrentConversant;
			m_actor = currentActor.GetComponentEnRoot<Character>();
			if ((bool)m_actor)
			{
				DialogueLua.SetVariable("ActorID", m_actor.ID_Unico.ToString());
				DialogueLua.SetVariable("ActorFirst", m_actor.nombre);
			}
			m_conversant = currentConversant.GetComponentEnRoot<Character>();
			if ((bool)m_conversant)
			{
				DialogueLua.SetVariable("ConversantID", m_conversant.ID_Unico.ToString());
				DialogueLua.SetVariable("ConversantFirst", m_conversant.nombre);
			}
		}

		public void OnConversationEnd(Transform actor)
		{
			m_esperandoLiberarFastForward = false;
			if (m_esperarLiberarFastForwardCoroutine != null)
			{
				StopCoroutine(m_esperarLiberarFastForwardCoroutine);
				m_esperarLiberarFastForwardCoroutine = null;
			}
			m_enConversacion = false;
			m_actor = null;
			m_conversant = null;
			DialogueLua.SetVariable("ActorID", null);
			DialogueLua.SetVariable("ActorFirst", null);
			DialogueLua.SetVariable("ConversantID", null);
			DialogueLua.SetVariable("ConversantFirst", null);
		}

		protected override void Initiating()
		{
			base.Initiating();
			esGlobal = false;
		}

		protected override void InitData(bool esEditorTime)
		{
			m_DialogueSystemEvents = GetComponent<DialogueSystemEvents>();
		}
	}
}
