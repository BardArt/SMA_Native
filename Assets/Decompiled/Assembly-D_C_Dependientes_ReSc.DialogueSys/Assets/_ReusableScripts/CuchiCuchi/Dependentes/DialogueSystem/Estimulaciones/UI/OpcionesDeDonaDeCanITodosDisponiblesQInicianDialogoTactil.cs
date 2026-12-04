using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Language.Lua;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.UI
{
	[Obsolete("usar la version para THS")]
	public sealed class OpcionesDeDonaDeCanITodosDisponiblesQInicianDialogoTactil : OpcionesDeDonaDeCanITodosDisponibles
	{
		public const string varNameParts = "PARTES_SELEC";

		public const string varNameMainPart = "PARTE_SELEC_MAIN";

		public const string varNameLastMainPart = "PARTE_LAST_SELEC_MAIN";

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

		protected override void OnAcceptarClicked(IUIElementoConValor boton, DonaDeInteraccionBase dona)
		{
			if (base.todosLosSelected.Count != 0)
			{
				StartConversation();
				dona.StopDrawing();
			}
		}

		protected override void OnOpccionCliked(int index, int Key, IUIElementoConValor button, DonaDeInteraccionBase dona)
		{
			base.OnOpccionCliked(index, Key, button, dona);
		}

		private void StartConversation()
		{
			if (!DialogueManager.IsConversationActive)
			{
				int[] keysSelected = base.todosLosSelected.Select((CurrentToggled item) => item.key).ToArray();
				SetVariablesCanI(keysSelected, m_tipoDeEstimuloTactil);
				SetVariables(m_Personalidad, m_tipoDeEstimuloTactil, keysSelected, 0, MainChar.current, m_owner);
				DialogueManager.Instance.StartConversation(m_conversation, MainChar.current.bodyAnimator.transform, m_owner.bodyAnimator.transform);
			}
		}

		public static void SetVariables(Personalidad personalidad, TipoDeEstimuloTactil tipoDeEstimuloTactil, IReadOnlyList<int> keysSelected, int currentIndex, Character actor, Character conversant)
		{
		}

		public static void SetLastVariables(IReadOnlyList<int> keysSelected, int lastIndex)
		{
			if (!keysSelected.ContieneIndexReadOnly(lastIndex))
			{
				throw new InvalidOperationException();
			}
			int key = keysSelected[lastIndex];
			DialogueLua.SetVariable("PARTE_LAST_SELEC_MAIN", OpcionesDeDonaDeCanITodosDisponibles.mainSelected[key]);
		}

		public static void SetVariablesCanI(IReadOnlyList<int> keysSelected, TipoDeEstimuloTactil tipoDeEstimuloTactil)
		{
			LuaTable luaTable = new LuaTable();
			for (int i = 0; i < keysSelected.Count; i++)
			{
				luaTable.AddValue(new LuaString(Convert.ToString(keysSelected[i], CultureInfo.InvariantCulture)));
			}
			DialogueLua.SetVariable("PARTE_SELEC_KEYS_CanI", luaTable);
			DialogueLua.SetVariable("PARTE_TIPOTACTIL_CanI", tipoDeEstimuloTactil.ToString());
		}

		public static IReadOnlyList<int> GetKeySelectedVariables()
		{
			return new List<int>(DialogueLua.GetVariable("PARTE_SELEC_KEYS_CanI").AsTable.luaTable.ListValues.Select((LuaValue val) => Convert.ToInt32(val.Value)));
		}

		public static TipoDeEstimuloTactil GetTipoDeEstimuloTactil()
		{
			return DialogueLua.GetVariable("PARTE_TIPOTACTIL_CanI").AsString.ToEnum(TipoDeEstimuloTactil.None);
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
