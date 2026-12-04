using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.UI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.Funciones
{
	public class RegistroDeFuncionesDeDesvestirPieza : CustomUpdatedMonobehaviourBase
	{
		private List<string> m_ropaIdTemp = new List<string>();

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("DesvestirPiezaPosesivoPri", this, GetType().GetMethod("DesvestirPiezaPosesivoPri"));
			Lua.RegisterFunction("DesvestirPiezaPosesivoSeg", this, GetType().GetMethod("DesvestirPiezaPosesivoSeg"));
			Lua.RegisterFunction("DesvestirPiezaNombre", this, GetType().GetMethod("DesvestirPiezaNombre"));
			Lua.RegisterFunction("EsPiezaUsada", this, GetType().GetMethod("EsPiezaUsada"));
			Lua.RegisterFunction("EsConsentidoDesvestirPieza", this, GetType().GetMethod("EsConsentidoDesvestirPieza"));
			Lua.RegisterFunction("DijoDesvestirPiezaNoConsentido", this, GetType().GetMethod("DijoDesvestirPiezaNoConsentido"));
			Lua.RegisterFunction("RegisDijoDesvestirPiezaNoConsentido", this, GetType().GetMethod("RegisDijoDesvestirPiezaNoConsentido"));
			Lua.RegisterFunction("DijoDesvestidaPiezaNoNecesario", this, GetType().GetMethod("DijoDesvestidaPiezaNoNecesario"));
			Lua.RegisterFunction("RegisDijoDesvestidaPiezaNoNecesario", this, GetType().GetMethod("RegisDijoDesvestidaPiezaNoNecesario"));
			Lua.RegisterFunction("DijoDesvestidaPiezaAcepto", this, GetType().GetMethod("DijoDesvestidaPiezaAcepto"));
			Lua.RegisterFunction("RegisDijoDesvestidaPiezaAcepto", this, GetType().GetMethod("RegisDijoDesvestidaPiezaAcepto"));
			Lua.RegisterFunction("PiezaDeRopaEsSobornada", this, GetType().GetMethod("PiezaDeRopaEsSobornada"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("DesvestirPiezaPosesivoPri");
			Lua.UnregisterFunction("DesvestirPiezaPosesivoSeg");
			Lua.UnregisterFunction("DesvestirPiezaNombre");
			Lua.UnregisterFunction("EsPiezaUsada");
			Lua.UnregisterFunction("EsConsentidoDesvestirPieza");
			Lua.UnregisterFunction("DijoDesvestirPiezaNoConsentido");
			Lua.UnregisterFunction("RegisDijoDesvestirPiezaNoConsentido");
			Lua.UnregisterFunction("DijoDesvestidaPiezaNoNecesario");
			Lua.UnregisterFunction("RegisDijoDesvestidaPiezaNoNecesario");
			Lua.UnregisterFunction("DijoDesvestidaPiezaAcepto");
			Lua.UnregisterFunction("RegisDijoDesvestidaPiezaAcepto");
			Lua.UnregisterFunction("PiezaDeRopaEsSobornada");
		}

		private Character ObtenerCharacter(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
		}

		public bool PiezaDeRopaEsSobornada(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				string ropaId = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				MapaDeRopa.RopaData ropaData = AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(ropaId);
				ConsentCorrupted consentCorrupted = RegistroDeFuncionesDeAI.ObtenerConsentForzadoDeConversante();
				foreach (int item in typeof(RopaCubre).GetEnumValoresInt())
				{
					if (item != 0 && ((int)ropaData.cubreFlag).HasFlag(item) && consentCorrupted.EsCorrupted(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, ((RopaCubre)item).ParceToParteDelCuerpoHumano(), ParteQuePuedeEstimular.boca, null))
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

		public bool DijoDesvestirPiezaNoConsentido(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				string nombreDePrenda = character.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				return componentInChildrenNotNull.RegistradaPeticion_Negada(nombreDePrenda);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoDesvestirPiezaNoConsentido(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				string nombreDePrenda = character.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				componentInChildrenNotNull.RegistrarPeticion_Negada(nombreDePrenda);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DijoDesvestidaPiezaNoNecesario(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				string nombreDePrenda = character.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				return componentInChildrenNotNull.RegistradaPeticion_FueraDeRango(nombreDePrenda);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoDesvestidaPiezaNoNecesario(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				string nombreDePrenda = character.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				componentInChildrenNotNull.RegistrarPeticion_FueraDeRango(nombreDePrenda);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DijoDesvestidaPiezaAcepto(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				string nombreDePrenda = character.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				return componentInChildrenNotNull.RegistradaPeticion_Cumplida(nombreDePrenda);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoDesvestidaPiezaAcepto(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				OpcionesDeTHSDonaDePiezaDeRopaPuesta componentInChildren = character.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>();
				IRopaManager componentInChildren2 = character.GetComponentInChildren<IRopaManager>();
				string item = componentInChildren.selectedKeys.Last();
				m_ropaIdTemp.Add(item);
				RegistrarDijoDesvestidaPiezaAcepto(componentInChildrenNotNull, m_ropaIdTemp);
				RegistroDeFuncionesDeDesvestirParte.RegistrarDijoDesvestidaParteAcepto(componentInChildren2, componentInChildrenNotNull, m_ropaIdTemp);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
			finally
			{
				m_ropaIdTemp.Clear();
			}
		}

		public static void RegistrarDijoDesvestidaPiezaAcepto(MemoriaDeRegistroDePeticionesDeQuitarRopa mem, IReadOnlyList<string> ropaIDs)
		{
			foreach (string ropaID in ropaIDs)
			{
				mem.RegistrarPeticion_Cumplida(ropaID);
			}
		}

		public bool EsConsentidoDesvestirPieza(string id, bool modificarResultado)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				OpcionesDeTHSDonaDePiezaDeRopaPuesta componentInChildren = character.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>();
				ConsentNecesario componentInChildren2 = character.GetComponentInChildren<ConsentNecesario>();
				string piezaID = componentInChildren.selectedKeys.Last();
				RopaCubre flags = character.GetComponentInChildren<IRopaManager>().CurrentPiezaCubreFlags(piezaID, ignorarOcultas: true);
				componentInChildren.puedeDesvestirse = RegistroDeFuncionesDeDesvestirParte.EsConsentidoDesvestirParteFlags(character, componentInChildren2, modificarResultado, flags, Sexo.femenino);
				return componentInChildren.puedeDesvestirse;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsPiezaUsada(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				string piezaID = character.GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				return character.GetComponentInChildren<IRopaManager>().Usando(piezaID, ignorarOcultas: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string DesvestirPiezaNombre(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selected.Last().text.ToLowerInvariant();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string DesvestirPiezaPosesivoPri(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				string ropaId = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				return ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(ropaId).nombreEsPlural, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string DesvestirPiezaPosesivoSeg(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				string ropaId = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDePiezaDeRopaPuesta>().selectedKeys.Last();
				return ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(AsyncSingleton<RopaParaAvatarUnificado>.instance.ObtenerData(ropaId).nombreEsPlural, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}
	}
}
