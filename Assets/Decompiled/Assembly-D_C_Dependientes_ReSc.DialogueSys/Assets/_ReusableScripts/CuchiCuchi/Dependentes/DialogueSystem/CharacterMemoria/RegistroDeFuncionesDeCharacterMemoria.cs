using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Language.Lua;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.CharacterMemoria
{
	public class RegistroDeFuncionesDeCharacterMemoria : CustomMonobehaviour
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("ConversantConoceAlMainChatacter", this, GetType().GetMethod("ConversantConoceAlMainChatacter"));
			Lua.RegisterFunction("CantidadDeOrgasmosEnSession", this, GetType().GetMethod("CantidadDeOrgasmosEnSession"));
			Lua.RegisterFunction("DatoRegistradoEnSessionToActor", this, GetType().GetMethod("DatoRegistradoEnSessionToActor"));
			Lua.RegisterFunction("RegistrarDatoEnSessionToActor", this, GetType().GetMethod("RegistrarDatoEnSessionToActor"));
			Lua.RegisterFunction("DatoRegistradoEnSession", this, GetType().GetMethod("DatoRegistradoEnSession"));
			Lua.RegisterFunction("RegistrarDatoEnSession", this, GetType().GetMethod("RegistrarDatoEnSession"));
			Lua.RegisterFunction("CantidadDeDatoRegistradoEnSession", this, GetType().GetMethod("CantidadDeDatoRegistradoEnSession"));
			Lua.RegisterFunction("RegistrarCantidadAddDeDatoEnSession", this, GetType().GetMethod("RegistrarCantidadAddDeDatoEnSession"));
			Lua.RegisterFunction("TochedByMainEnSession", this, GetType().GetMethod("TochedByMainEnSession"));
			Lua.RegisterFunction("CaressByMainEnSession", this, GetType().GetMethod("CaressByMainEnSession"));
			Lua.RegisterFunction("LookedAtByMainEnSession", this, GetType().GetMethod("LookedAtByMainEnSession"));
			Lua.RegisterFunction("PenetratedByMainEnSession", this, GetType().GetMethod("PenetratedByMainEnSession"));
			Lua.RegisterFunction("CaressByMainEnSessionANY", this, GetType().GetMethod("CaressByMainEnSessionANY"));
			Lua.RegisterFunction("EstimuladoByMainEnSession", this, GetType().GetMethod("EstimuladoByMainEnSession"));
			Lua.RegisterFunction("EstimuladoByMainEnSessionANY", this, GetType().GetMethod("EstimuladoByMainEnSessionANY"));
			Lua.RegisterFunction("CurrentConversantFotografiadaEnSession", this, GetType().GetMethod("CurrentConversantFotografiadaEnSession"));
			Lua.RegisterFunction("CurrentConversantAcariciadaEnSession", this, GetType().GetMethod("CurrentConversantAcariciadaEnSession"));
			Lua.RegisterFunction("CurrentConversantSolicitadaCambiarDePoseEnSession", this, GetType().GetMethod("CurrentConversantSolicitadaCambiarDePoseEnSession"));
			Lua.RegisterFunction("CurrentConversantSolicitadaMoverBoneEnSession", this, GetType().GetMethod("CurrentConversantSolicitadaMoverBoneEnSession"));
			Lua.RegisterFunction("CurrentConversantCambiadaDePoseEnSession", this, GetType().GetMethod("CurrentConversantCambiadaDePoseEnSession"));
			Lua.RegisterFunction("CurrentConversantManipuladaBoneEnSession", this, GetType().GetMethod("CurrentConversantManipuladaBoneEnSession"));
			Lua.RegisterFunction("CurrentConversantSolicitadaDesvestirEnSession", this, GetType().GetMethod("CurrentConversantSolicitadaDesvestirEnSession"));
			Lua.RegisterFunction("CurrentConversantDesvestidaEnSession", this, GetType().GetMethod("CurrentConversantDesvestidaEnSession"));
			Lua.RegisterFunction("YaConversadoEnSession", this, GetType().GetMethod("YaConversadoEnSession"));
			Lua.RegisterFunction("RegistrarConversadoEnSession", this, GetType().GetMethod("RegistrarConversadoEnSession"));
			Lua.RegisterFunction("ConversantFueAsustada", this, GetType().GetMethod("ConversantFueAsustada"));
			Lua.RegisterFunction("ConversantFueEnojada", this, GetType().GetMethod("ConversantFueEnojada"));
			Lua.RegisterFunction("ConversantFueAdolorida", this, GetType().GetMethod("ConversantFueAdolorida"));
			Lua.RegisterFunction("ConversantFueDecepcionada", this, GetType().GetMethod("ConversantFueDecepcionada"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("ConversantConoceAlMainChatacter");
			Lua.UnregisterFunction("CantidadDeOrgasmosEnSession");
			Lua.UnregisterFunction("DatoRegistradoEnSessionToActor");
			Lua.UnregisterFunction("RegistrarDatoEnSessionToActor");
			Lua.UnregisterFunction("DatoRegistradoEnSession");
			Lua.UnregisterFunction("RegistrarDatoEnSession");
			Lua.UnregisterFunction("CantidadDeDatoRegistradoEnSession");
			Lua.UnregisterFunction("RegistrarCantidadAddDeDatoEnSession");
			Lua.UnregisterFunction("TochedByMainEnSession");
			Lua.UnregisterFunction("CaressByMainEnSession");
			Lua.UnregisterFunction("LookedAtByMainEnSession");
			Lua.UnregisterFunction("PenetratedByMainEnSession");
			Lua.UnregisterFunction("CaressByMainEnSessionANY");
			Lua.UnregisterFunction("EstimuladoByMainEnSession");
			Lua.UnregisterFunction("EstimuladoByMainEnSessionANY");
			Lua.UnregisterFunction("CurrentConversantFotografiadaEnSession");
			Lua.UnregisterFunction("CurrentConversantAcariciadaEnSession");
			Lua.UnregisterFunction("CurrentConversantSolicitadaCambiarDePoseEnSession");
			Lua.UnregisterFunction("CurrentConversantSolicitadaMoverBoneEnSession");
			Lua.UnregisterFunction("CurrentConversantCambiadaDePoseEnSession");
			Lua.UnregisterFunction("CurrentConversantManipuladaBoneEnSession");
			Lua.UnregisterFunction("CurrentConversantSolicitadaDesvestirEnSession");
			Lua.UnregisterFunction("CurrentConversantDesvestidaEnSession");
			Lua.UnregisterFunction("YaConversadoEnSession");
			Lua.UnregisterFunction("RegistrarConversadoEnSession");
			Lua.UnregisterFunction("ConversantFueAsustada");
			Lua.UnregisterFunction("ConversantFueEnojada");
			Lua.UnregisterFunction("ConversantFueAdolorida");
			Lua.UnregisterFunction("ConversantFueDecepcionada");
		}

		public static MemoriaDeCharacterGeneralPermanente ObtenerMemoriaDeCharacterGeneralPermanente(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<MemoriaDeCharacterGeneralPermanente>();
		}

		public static MemoriaDeCharacterGeneralTemporal ObtenerMemoriaDeCharacterGeneralTemporal(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<MemoriaDeCharacterGeneralTemporal>();
		}

		public static MemoriaDeCharacterGeneralTemporal ObtenerMemoriaGeneralTemporalDeConversant()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<MemoriaDeCharacterGeneralTemporal>();
		}

		public static MemoriaDeIntereaccionesDeCharacter ObtenerMemoriaIntereaccionesDeConversant()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<MemoriaDeIntereaccionesDeCharacter>();
		}

		public static MemoriaDeIntereaccionesDeCharacter ObtenerMemoriaIntereacciones(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<MemoriaDeIntereaccionesDeCharacter>();
		}

		public bool ConversantFueAsustada()
		{
			try
			{
				return CantidadDeDatoRegistradoEnSession(DialogueLua.GetVariable("ConversantID").AsString, DialogueLua.GetVariable("MiedoOportunidad").AsString) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantFueEnojada()
		{
			try
			{
				return CantidadDeDatoRegistradoEnSession(DialogueLua.GetVariable("ConversantID").AsString, DialogueLua.GetVariable("RabiaOportunidad").AsString) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantFueAdolorida()
		{
			try
			{
				return CantidadDeDatoRegistradoEnSession(DialogueLua.GetVariable("ConversantID").AsString, DialogueLua.GetVariable("DolorOportunidad").AsString) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool ConversantFueDecepcionada()
		{
			try
			{
				return CantidadDeDatoRegistradoEnSession(DialogueLua.GetVariable("ConversantID").AsString, DialogueLua.GetVariable("DecepOportunidad").AsString) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public static bool DatoHaSidoRegistradoEnSession(string IDCharacter, string childKey, string dataKey)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(ObtenerMemoriaDeCharacterGeneralTemporal(IDCharacter), childKey, dataKey);
		}

		public static bool CharacterConoceAlMainChatacterStatic(string IDCharacter)
		{
			return ObtenerMemoriaDeCharacterGeneralPermanente(IDCharacter).ConoceACurrentMainCharacter();
		}

		public bool ConversantConoceAlMainChatacter()
		{
			try
			{
				return CharacterConoceAlMainChatacterStatic(DialogueLua.GetVariable("ConversantID").AsString);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool YaConversadoEnSession(string conversacionName)
		{
			try
			{
				return MemoriaDeCharacterBase.LeerInt(ObtenerMemoriaDeCharacterGeneralTemporal(DialogueLua.GetVariable("ConversantID").AsString), "Conversaciones_" + conversacionName, DialogueLua.GetVariable("ActorID").AsString, 0) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegistrarConversadoEnSession(string conversacionName)
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarCantidadPlus(ObtenerMemoriaDeCharacterGeneralTemporal(DialogueLua.GetVariable("ConversantID").AsString), "Conversaciones_" + conversacionName, DialogueLua.GetVariable("ActorID").AsString, 1);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public int CantidadDeOrgasmosEnSession(string id)
		{
			try
			{
				return ObtenerMemoriaIntereacciones(id).CantidadDeOrgasmosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0;
			}
		}

		public static bool DatoRegistradoEnSessionStatic(string IDCharacter, string idData)
		{
			return MemoriaDeCharacterBase.CantidadFueRegistrada(ObtenerMemoriaDeCharacterGeneralTemporal(IDCharacter), idData, idData);
		}

		public static void RegistrarDatoEnSessionStatic(string IDCharacter, string idData)
		{
			MemoriaDeCharacterBase.RegistrarCantidadPlus(ObtenerMemoriaDeCharacterGeneralTemporal(IDCharacter), idData, idData);
		}

		public bool DatoRegistradoEnSessionToActor(string idData)
		{
			try
			{
				return DatoRegistradoEnSessionStatic(DialogueLua.GetVariable("ActorID").AsString, idData);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegistrarDatoEnSessionToActor(string idData)
		{
			try
			{
				RegistrarDatoEnSessionStatic(DialogueLua.GetVariable("ActorID").AsString, idData);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DatoRegistradoEnSession(string IDCharacter, string idData)
		{
			try
			{
				return DatoRegistradoEnSessionStatic(IDCharacter, idData);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegistrarDatoEnSession(string IDCharacter, string idData)
		{
			try
			{
				RegistrarDatoEnSessionStatic(IDCharacter, idData);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public int CantidadDeDatoRegistradoEnSession(string IDCharacter, string idData)
		{
			try
			{
				return MemoriaDeCharacterBase.CantidadRegistrada(ObtenerMemoriaDeCharacterGeneralTemporal(IDCharacter), idData, idData);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0;
			}
		}

		public void RegistrarCantidadAddDeDatoEnSession(string IDCharacter, string idData, float cantidadAdd)
		{
			try
			{
				MemoriaDeCharacterBase.RegistrarCantidadPlus(ObtenerMemoriaDeCharacterGeneralTemporal(IDCharacter), idData, idData, Mathf.RoundToInt(cantidadAdd));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool TochedByMainEnSession(string IDCharacter)
		{
			try
			{
				MemoriaDeIntereaccionesDeCharacter memoriaDeIntereaccionesDeCharacter = ObtenerMemoriaIntereacciones(IDCharacter);
				return memoriaDeIntereaccionesDeCharacter.CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.caress) + memoriaDeIntereaccionesDeCharacter.CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.kiss) + memoriaDeIntereaccionesDeCharacter.CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.hump) + memoriaDeIntereaccionesDeCharacter.CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.poke) + memoriaDeIntereaccionesDeCharacter.CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.dryhump) + memoriaDeIntereaccionesDeCharacter.CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.lick) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CaressByMainEnSession(string IDCharacter)
		{
			try
			{
				return ObtenerMemoriaIntereacciones(IDCharacter).CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.caress) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CaressByMainEnSessionANY(string IDCharacter, LuaTable partes)
		{
			try
			{
				if (partes.Length == 0)
				{
					return false;
				}
				MemoriaDeIntereaccionesDeCharacter memoriaDeIntereaccionesDeCharacter = ObtenerMemoriaIntereacciones(IDCharacter);
				foreach (LuaValue listValue in partes.ListValues)
				{
					if (listValue.Value.ToString().TryObtenerParteDelCuerpoHumano(out var r))
					{
						SensitiveBodyPart part = r.GetPart();
						if (memoriaDeIntereaccionesDeCharacter.CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.caress, part) > 0)
						{
							return true;
						}
					}
				}
				return false;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool LookedAtByMainEnSession(string IDCharacter)
		{
			try
			{
				return ObtenerMemoriaIntereacciones(IDCharacter).CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.lookAt) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool PenetratedByMainEnSession(string IDCharacter)
		{
			try
			{
				return ObtenerMemoriaIntereacciones(IDCharacter).CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.penetration) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		[Obsolete("", true)]
		public bool PenetratedByMainPorParteEnSession(string IDCharacter, string parteQuePuedeEstimular)
		{
			return false;
		}

		public bool EstimuladoByMainEnSession()
		{
			try
			{
				string lastConversantID = Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID;
				float asFloat = DialogueLua.GetVariable("TipoDeEstimulo").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsFloat;
				int tipoDeEstimulo = Convert.ToInt32(asFloat);
				int subtipo = Convert.ToInt32(asFloat2);
				InterationReceivedType interationReceivedType_Recibida = ((TipoDeEstimulo)tipoDeEstimulo).GetInterationReceivedType_Recibida(subtipo);
				return ObtenerMemoriaIntereacciones(lastConversantID).CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, interationReceivedType_Recibida) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EstimuladoByMainEnSessionANY(LuaTable partes)
		{
			try
			{
				if (partes.Length == 0)
				{
					return false;
				}
				string lastConversantID = Singleton<DialogueSystemCharacterIDVariables>.instance.lastConversantID;
				float asFloat = DialogueLua.GetVariable("TipoDeEstimulo").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("TipoDeEstimuloEspecifico").AsFloat;
				int tipoDeEstimulo = Convert.ToInt32(asFloat);
				int subtipo = Convert.ToInt32(asFloat2);
				InterationReceivedType interationReceivedType_Recibida = ((TipoDeEstimulo)tipoDeEstimulo).GetInterationReceivedType_Recibida(subtipo);
				MemoriaDeIntereaccionesDeCharacter memoriaDeIntereaccionesDeCharacter = ObtenerMemoriaIntereacciones(lastConversantID);
				foreach (LuaValue listValue in partes.ListValues)
				{
					if (listValue.Value.ToString().TryObtenerParteDelCuerpoHumano(out var r) && memoriaDeIntereaccionesDeCharacter.CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, interationReceivedType_Recibida, r.GetPart()) > 0)
					{
						return true;
					}
				}
				return false;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CurrentConversantFotografiadaEnSession()
		{
			try
			{
				return ObtenerMemoriaIntereaccionesDeConversant().CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.photoshoot) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CurrentConversantAcariciadaEnSession()
		{
			try
			{
				return ObtenerMemoriaIntereaccionesDeConversant().CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.caress) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CurrentConversantSolicitadaCambiarDePoseEnSession()
		{
			try
			{
				return ObtenerMemoriaIntereaccionesDeConversant().CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.askToPose) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CurrentConversantSolicitadaMoverBoneEnSession()
		{
			try
			{
				return ObtenerMemoriaIntereaccionesDeConversant().CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.guideBody) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CurrentConversantCambiadaDePoseEnSession()
		{
			try
			{
				return ObtenerMemoriaIntereaccionesDeConversant().CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.forcePose) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CurrentConversantManipuladaBoneEnSession()
		{
			try
			{
				return ObtenerMemoriaIntereaccionesDeConversant().CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.manipulateBody) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CurrentConversantSolicitadaDesvestirEnSession()
		{
			try
			{
				return ObtenerMemoriaIntereaccionesDeConversant().CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.askToExpose) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool CurrentConversantDesvestidaEnSession()
		{
			try
			{
				return ObtenerMemoriaIntereaccionesDeConversant().CantidadDePlacenterosJunto(MainChar.current.ID_Unico, MemoriaDeIntereaccionesDeCharacter.TipoDeRegistro.session, MemoriaDeIntereaccionesDeCharacter.DireccionDeRegistro.recibido, InterationReceivedType.expose) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}
	}
}
