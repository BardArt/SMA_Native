using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.Pro.Entrevista.Runtime.AI.Reactores.Emociones;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.Chats
{
	public class FemaleCharacterRelajanteMasajeable : CustomMonobehaviour, IFemaleCharacterRelajanteMasajeable
	{
		[ReadOnlyUI]
		[SerializeField]
		private RelajanteMasajeableTipo m_ejecutandose;

		private CoroutineCapsule m_rutine;

		private ReactorMassageRelajante m_reactor;

		public event Action<RelajanteMasajeableTipo> onTermino;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_reactor = this.GetComponentEnRoot<ReactorMassageRelajante>();
			if (m_reactor == null)
			{
				throw new ArgumentNullException("m_reactor", "m_reactor null reference.");
			}
		}

		public void ComenzarEn(RelajanteMasajeableTipo tipo)
		{
			if (m_rutine != null)
			{
				Debug.LogError("Dos masajes tratasndo de suceder al tiempo, se detendra el anterior");
				m_rutine.Stop();
				OnTermino(m_ejecutandose);
			}
			m_ejecutandose = tipo;
			m_rutine = new CoroutineCapsule(MasajeRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = false
			});
			m_rutine.Start();
		}

		private IEnumerator MasajeRutine()
		{
			while (m_reactor != null && CurrentTiempo() < 30f)
			{
				yield return null;
			}
			OnTermino(m_ejecutandose);
		}

		private float CurrentTiempo()
		{
			switch (m_ejecutandose)
			{
			case RelajanteMasajeableTipo.None:
				Debug.LogError("No se puede saber el tiempo del masaje relajante");
				return float.MaxValue;
			case RelajanteMasajeableTipo.hombros:
				if (m_reactor != null)
				{
					m_reactor.activoEnHombros = true;
					return m_reactor.hombrosDuracionScore;
				}
				Debug.LogError("m_reactor fue destruido");
				return float.MaxValue;
			case RelajanteMasajeableTipo.pies:
				if (m_reactor != null)
				{
					m_reactor.activoEnPies = true;
					return m_reactor.piesDuracionScore;
				}
				Debug.LogError("m_reactor fue destruido");
				return float.MaxValue;
			default:
				throw new ArgumentOutOfRangeException(m_ejecutandose.ToString());
			}
		}

		private IEnumerator ConversarMasajeRutine(string dialogueID)
		{
			ActividadesManager actividadesManager = Singleton<ActividadesManager>.instance;
			string conversation = AsyncSingleton<DialoguesForActivities>.instance.GetConversationID(dialogueID);
			while (DialogueManager.IsConversationActive || !actividadesManager.current.mainNonPlayerCharacter.TrySerConversarzado(actividadesManager.current.mainPlayerCharacter, conversation))
			{
				yield return null;
			}
		}

		private void OnTermino(RelajanteMasajeableTipo termino)
		{
			m_rutine.Destroy();
			m_rutine = null;
			string text;
			switch (termino)
			{
			case RelajanteMasajeableTipo.None:
				text = string.Empty;
				break;
			case RelajanteMasajeableTipo.hombros:
				text = "Office.MassageShoulder.End";
				if (m_reactor != null)
				{
					m_reactor.activoEnHombros = false;
				}
				break;
			case RelajanteMasajeableTipo.pies:
				text = "Office.MassageFeet.End";
				if (m_reactor != null)
				{
					m_reactor.activoEnPies = false;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(termino.ToString());
			}
			try
			{
				this.onTermino?.Invoke(m_ejecutandose);
			}
			catch (Exception)
			{
				throw;
			}
			if (!string.IsNullOrEmpty(text))
			{
				StartCoroutine(ConversarMasajeRutine(text));
			}
			m_ejecutandose = RelajanteMasajeableTipo.None;
		}
	}
}
