using System;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.UI
{
	[Obsolete("usar la version para THS")]
	public sealed class OpcionesDeDonaDeCanIDisponiblesQInicianDialogoTactil : OpcionesDeDonaDeCanIDisponibles
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversation;

		private Character m_owner;

		private Personalidad m_Personalidad;

		[SerializeField]
		private TipoDeEstimuloTactil m_tipoDeEstimuloTactil;

		public override int TipoID => (int)m_tipoDeEstimuloTactil;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_owner = this.GetComponentEnRoot<Character>();
			m_Personalidad = m_owner.GetComponentInChildren<Personalidad>();
			if (m_owner == null)
			{
				throw new ArgumentNullException("m_owner", "m_owner null reference.");
			}
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override void OnOpccionCliked(int index, int Key, IUIElementoConValor button, DonaDeInteraccionBase dona)
		{
			base.OnOpccionCliked(index, Key, button, dona);
			StartConversation();
			dona.StopDrawing();
		}

		private void StartConversation()
		{
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Debug: Start Conversation",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			StartConversation();
		}
	}
}
