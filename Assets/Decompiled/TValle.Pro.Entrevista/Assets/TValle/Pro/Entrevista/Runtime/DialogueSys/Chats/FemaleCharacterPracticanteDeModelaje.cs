using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.Pro.Entrevista.Runtime.AI.Reactores;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Modelaje;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.Chats
{
	public class FemaleCharacterPracticanteDeModelaje : CustomMonobehaviour, IFemaleCharacterPracticanteDeModelaje
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_ejecutandose;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_sessionEsPracticable;

		[ReadOnlyUI]
		[SerializeField]
		private float m_maxSessionCap;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_doConversationOnCompleted;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_completed;

		[ReadOnlyUI]
		[SerializeField]
		private string m_practiceGotoID;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_nuncaTermina;

		private CoroutineCapsule m_rutine;

		private ReactorAutoPoseOnPhotoshoot m_reactor;

		private Character m_Character;

		public bool ejecutandose => m_ejecutandose;

		public bool sessionEsPracticable => m_sessionEsPracticable;

		public bool completed => m_completed;

		public string practiceGotoID => m_practiceGotoID;

		public event Action onTermino;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			m_reactor = this.GetComponentEnRoot<ReactorAutoPoseOnPhotoshoot>();
			if (m_reactor == null)
			{
				throw new ArgumentNullException("m_reactor", "m_reactor null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!Singleton<ActividadesManager>.IsInScene || Singleton<ActividadesManager>.instance.current == null)
			{
				yield return null;
			}
			LoadMaxCap();
		}

		private void LoadMaxCap()
		{
			m_nuncaTermina = false;
			m_completed = false;
			m_ejecutandose = false;
			m_practiceGotoID = string.Empty;
			m_doConversationOnCompleted = false;
			m_sessionEsPracticable = false;
			m_maxSessionCap = 0f;
			if (!Singleton<ActividadesManager>.IsInScene)
			{
				return;
			}
			Actividad current = Singleton<ActividadesManager>.instance.current;
			if (current == null || !(current is IModelingPracticeActivity))
			{
				return;
			}
			IModelingPracticeActivity modelingPracticeActivity = (IModelingPracticeActivity)current;
			if (modelingPracticeActivity.showProgress && !(modelingPracticeActivity.maxSessionModelingExpGain <= 0f) && !string.IsNullOrWhiteSpace(modelingPracticeActivity.practiceGotoID))
			{
				m_doConversationOnCompleted = modelingPracticeActivity.conversationOnProgressCompleted;
				m_sessionEsPracticable = true;
				m_maxSessionCap = modelingPracticeActivity.maxSessionModelingExpGain;
				m_practiceGotoID = modelingPracticeActivity.practiceGotoID;
				if (modelingPracticeActivity.alwaysPractice)
				{
					m_nuncaTermina = true;
				}
			}
		}

		public void Comenzar()
		{
			if (m_completed)
			{
				Debug.LogError("ya se completo, no deberia poder vovler a intentar");
				return;
			}
			if (!m_sessionEsPracticable)
			{
				Debug.LogError("esta no es una session practicable");
				return;
			}
			if (Concluido())
			{
				Debug.LogError("ya se completo, no deberia poder vovler a intentar");
				return;
			}
			if (m_rutine != null)
			{
				Debug.LogError("ya comenzo practica, no se puede comenzar dos veces");
				m_rutine.Stop();
				OnTermino(completa: false);
			}
			m_ejecutandose = true;
			m_rutine = new CoroutineCapsule(PracticaRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = false
			});
			m_rutine.Start();
		}

		private IEnumerator PracticaRutine()
		{
			WaitForSeconds w = new WaitForSeconds(0.333f);
			yield return null;
			while (m_reactor != null && !SeFueDelGotoDePractica() && !Concluido())
			{
				if (!m_reactor.activo)
				{
					yield return new WaitForEndOfFrame();
					m_reactor.activo = true;
					m_reactor.GoNext(AutoModelingCollections.TipoDePose.deRostro, gestuar: true, MainChar.current.trasnformParaObservar);
					m_reactor.ApplyCoolDown();
				}
				yield return w;
			}
			OnTermino(Concluido());
		}

		public bool Concluido()
		{
			if (m_nuncaTermina)
			{
				return false;
			}
			return Singleton<ActividadesManager>.instance.CalculeModelingExp(m_maxSessionCap) >= m_maxSessionCap;
		}

		private bool SeFueDelGotoDePractica()
		{
			Transform animatorRootMotionTransform = m_Character.animatorRootMotionTransform;
			return !Singleton<GoToScenaManager>.instance.IsOn(m_practiceGotoID, animatorRootMotionTransform.position, animatorRootMotionTransform.rotation, null);
		}

		private IEnumerator ConversarRutine(string dialogueID)
		{
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(dialogueID);
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
		}

		private void OnTermino(bool completa)
		{
			m_rutine?.Destroy();
			m_rutine = null;
			if (m_reactor != null)
			{
				m_reactor.activo = false;
			}
			try
			{
				this.onTermino?.Invoke();
			}
			catch (Exception)
			{
				throw;
			}
			if (completa)
			{
				string text = "Practice.Oficina.End";
				if (!string.IsNullOrEmpty(text) && m_doConversationOnCompleted)
				{
					StartCoroutine(ConversarRutine(text));
				}
				m_completed = true;
			}
			m_ejecutandose = false;
		}

		public void ForzarTerminar(bool detenerPose)
		{
			m_nuncaTermina = false;
			bool completa = Concluido();
			if (m_rutine != null && m_rutine.ejecutandose)
			{
				m_rutine.Stop();
			}
			OnTermino(completa);
			if (detenerPose)
			{
				InteraccionesBasicasDeFemale componentEnRoot = m_Character.GetComponentEnRoot<InteraccionesBasicasDeFemale>();
				InteraccionDeCharacterFemenino interaccionDeCharacterFemenino = componentEnRoot.Obtener(InteraccionPrimariaName.customA.GetInteractionID());
				InteraccionDeCharacterFemenino interaccionDeCharacterFemenino2 = componentEnRoot.Obtener(InteraccionPrimariaName.customB.GetInteractionID());
				if (interaccionDeCharacterFemenino.instancia.ejecutandose)
				{
					interaccionDeCharacterFemenino.instancia.Detener();
				}
				if (interaccionDeCharacterFemenino2.instancia.ejecutandose)
				{
					interaccionDeCharacterFemenino2.instancia.Detener();
				}
			}
		}
	}
}
