using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Language.Lua;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.UI
{
	public sealed class OpcionesDeTHSDonaDeCanIDisponiblesQInicianDialogoTactil : OpcionesDeTHSDonaDeCanIDisponibles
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

		private void StartConversation()
		{
			if (!DialogueManager.IsConversationActive)
			{
				SetVariablesCanI(base.selectedKeys, m_tipoDeEstimuloTactil);
				SetVariables(m_Personalidad, m_tipoDeEstimuloTactil, base.selectedKeys, 0, MainChar.current, m_owner);
				m_owner.TrySerConversarzado(MainChar.current, m_conversation);
			}
		}

		protected override void OnUserAceptar(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			if (base.selected.Count != 0)
			{
				StartConversation();
				sender.StopDrawing();
			}
		}

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
		}

		protected override void OnUserGoBack(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
		}

		protected override void OnLoadedItems(LoaderDeTHSDona caller)
		{
		}

		public static void SetVariables(Personalidad personalidad, TipoDeEstimuloTactil tipoDeEstimuloTactil, IReadOnlyList<int> keysSelected, int currentIndex, Character actor, Character conversant)
		{
			Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
			Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta2 = personalidad.ObtenerTipoDeRespuestaSegunPersonalidadYEmociones();
			string value = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.nombre, tipoDeRespuesta, DireccionDeEstimulo.recibida, tipoDeEstimuloTactil, obtenerPrimero: true);
			string value2 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.nombre, tipoDeRespuesta2, DireccionDeEstimulo.recibida, tipoDeEstimuloTactil, obtenerPrimero: true);
			string value3 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.pasado, tipoDeRespuesta, DireccionDeEstimulo.recibida, tipoDeEstimuloTactil, obtenerPrimero: true);
			string value4 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.pasado, tipoDeRespuesta2, DireccionDeEstimulo.recibida, tipoDeEstimuloTactil, obtenerPrimero: true);
			string value5 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.presente, tipoDeRespuesta, DireccionDeEstimulo.recibida, tipoDeEstimuloTactil, obtenerPrimero: true);
			string value6 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.presente, tipoDeRespuesta2, DireccionDeEstimulo.recibida, tipoDeEstimuloTactil, obtenerPrimero: true);
			string value7 = ObtenerDialogosUtil.ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion.conjugada, tipoDeRespuesta2, DireccionDeEstimulo.recibida, tipoDeEstimuloTactil, obtenerPrimero: true);
			DialogueLua.SetVariable("TipoDeEstimulo", 1);
			DialogueLua.SetVariable("TipoDeEstimuloEspecifico", (int)tipoDeEstimuloTactil);
			DialogueLua.SetVariable("toHeroNombreDeAccion", value);
			DialogueLua.SetVariable("toHeroinaNombreDeAccion", value2);
			DialogueLua.SetVariable("toHeroNombreDeAccionPasado", value3);
			DialogueLua.SetVariable("toHeroinaNombreDeAccionPasado", value4);
			DialogueLua.SetVariable("toHeroNombreDeAccionPresente", value5);
			DialogueLua.SetVariable("toHeroinaNombreDeAccionPresente", value6);
			DialogueLua.SetVariable("toHeroinaNombreDeAccionesConjugado", value7);
			int key = keysSelected[currentIndex];
			DialogueLua.SetVariable("PARTE_SELEC_MAIN", OpcionesDeTHSDonaDeCanIDisponibles.mainSelectedTactiles[key]);
			LuaTable luaTable = new LuaTable();
			for (int i = 0; i < OpcionesDeTHSDonaDeCanIDisponibles.allSelectedTactiles[key].Length; i++)
			{
				luaTable.AddValue(new LuaString(Convert.ToString(OpcionesDeTHSDonaDeCanIDisponibles.allSelectedTactiles[key][i], CultureInfo.InvariantCulture)));
			}
			DialogueLua.SetVariable("PARTES_SELEC", luaTable);
			Singleton<DialogueSystemCharacterIDVariables>.instance.ForceToSetActorsVariables(actor, conversant);
		}

		public static void SetLastVariables(IReadOnlyList<int> keysSelected, int lastIndex)
		{
			if (!keysSelected.ContieneIndexReadOnly(lastIndex))
			{
				throw new InvalidOperationException();
			}
			int key = keysSelected[lastIndex];
			DialogueLua.SetVariable("PARTE_LAST_SELEC_MAIN", OpcionesDeTHSDonaDeCanIDisponibles.mainSelectedTactiles[key]);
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
