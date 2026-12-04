using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.UI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Textos;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.Funciones
{
	public class RegistroDeFuncionesDeDesvestirParte : CustomUpdatedMonobehaviourBase
	{
		private List<string> m_idsDesvestidas = new List<string>();

		private static HashSet<int> m_DesvestidasRopaCubre = new HashSet<int>();

		private static List<string> m_piezasCubriendoTEMP = new List<string>();

		private static List<ParteDelCuerpoHumano> m_PartesADescubrirTEMP = new List<ParteDelCuerpoHumano>();

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("DesvestirParteNombreM", this, GetType().GetMethod("DesvestirParteNombreM"));
			Lua.RegisterFunction("DesvestirPartePosesivoPri", this, GetType().GetMethod("DesvestirPartePosesivoPri"));
			Lua.RegisterFunction("DesvestirParteNombreF", this, GetType().GetMethod("DesvestirParteNombreF"));
			Lua.RegisterFunction("DesvestirParteNombreFemDesdeMale", this, GetType().GetMethod("DesvestirParteNombreFemDesdeMale"));
			Lua.RegisterFunction("DesvestirPartePosesivoSeg", this, GetType().GetMethod("DesvestirPartePosesivoSeg"));
			Lua.RegisterFunction("EsParteCubierta", this, GetType().GetMethod("EsParteCubierta"));
			Lua.RegisterFunction("EsConsentidoDesvestirParte", this, GetType().GetMethod("EsConsentidoDesvestirParte"));
			Lua.RegisterFunction("DijoDesvestirParteNoConsentido", this, GetType().GetMethod("DijoDesvestirParteNoConsentido"));
			Lua.RegisterFunction("RegisDijoDesvestirParteNoConsentido", this, GetType().GetMethod("RegisDijoDesvestirParteNoConsentido"));
			Lua.RegisterFunction("DijoDesvestidaParteNoNecesario", this, GetType().GetMethod("DijoDesvestidaParteNoNecesario"));
			Lua.RegisterFunction("RegisDijoDesvestidaParteNoNecesario", this, GetType().GetMethod("RegisDijoDesvestidaParteNoNecesario"));
			Lua.RegisterFunction("DijoDesvestidaParteAcepto", this, GetType().GetMethod("DijoDesvestidaParteAcepto"));
			Lua.RegisterFunction("RegisDijoDesvestidaParteAcepto", this, GetType().GetMethod("RegisDijoDesvestidaParteAcepto"));
			Lua.RegisterFunction("ParteDesvestibleEsSobornada", this, GetType().GetMethod("ParteDesvestibleEsSobornada"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("DesvestirParteNombreM");
			Lua.UnregisterFunction("DesvestirPartePosesivoPri");
			Lua.UnregisterFunction("DesvestirParteNombreF");
			Lua.UnregisterFunction("DesvestirParteNombreFemDesdeMale");
			Lua.UnregisterFunction("DesvestirPartePosesivoSeg");
			Lua.UnregisterFunction("EsParteCubierta");
			Lua.UnregisterFunction("EsConsentidoDesvestirParte");
			Lua.UnregisterFunction("DijoDesvestirParteNoConsentido");
			Lua.UnregisterFunction("RegisDijoDesvestirParteNoConsentido");
			Lua.UnregisterFunction("DijoDesvestidaParteNoNecesario");
			Lua.UnregisterFunction("RegisDijoDesvestidaParteNoNecesario");
			Lua.UnregisterFunction("DijoDesvestidaParteAcepto");
			Lua.UnregisterFunction("RegisDijoDesvestidaParteAcepto");
			Lua.UnregisterFunction("ParteDesvestibleEsSobornada");
		}

		private Character ObtenerCharacter(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
		}

		public bool ParteDesvestibleEsSobornada(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				OpcionesDeTHSDonaDeRopaCubreConTextoMutado componentInChildren = character.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>();
				character.GetComponentInChildren<ConsentNecesario>();
				RopaCubre flags = componentInChildren.selectedEnums.Last();
				IRopaManager componentInChildren2 = character.GetComponentInChildren<IRopaManager>();
				componentInChildren2.CantidadPiezasCubriendo(flags, ignorarOcultas: true, m_piezasCubriendoTEMP);
				RopaCubre ropaCubre = RopaCubre.None;
				for (int i = 0; i < m_piezasCubriendoTEMP.Count; i++)
				{
					ropaCubre |= componentInChildren2.PiezaCubreFlags(m_piezasCubriendoTEMP[i], ignorarSiEstaOculta: true);
				}
				ConsentCorrupted consentCorrupted = RegistroDeFuncionesDeAI.ObtenerConsentForzadoDeConversante();
				foreach (int item in typeof(RopaCubre).GetEnumValoresInt())
				{
					if (item != 0 && ((int)ropaCubre).HasFlag(item) && consentCorrupted.EsCorrupted(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, ((RopaCubre)item).ParceToParteDelCuerpoHumano(), ParteQuePuedeEstimular.boca, null))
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

		public bool DijoDesvestirParteNoConsentido(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				RopaCubre cubre = character.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				return componentInChildrenNotNull.RegistradaPeticion_Negada(cubre);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoDesvestirParteNoConsentido(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				RopaCubre cubre = character.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				componentInChildrenNotNull.RegistrarPeticion_Negada(cubre);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DijoDesvestidaParteNoNecesario(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				RopaCubre cubre = character.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				return componentInChildrenNotNull.RegistradaPeticion_FueraDeRango(cubre);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoDesvestidaParteNoNecesario(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				RopaCubre cubre = character.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				componentInChildrenNotNull.RegistrarPeticion_FueraDeRango(cubre);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool DijoDesvestidaParteAcepto(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				RopaCubre cubre = character.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				return componentInChildrenNotNull.RegistradaPeticion_Cumplida(cubre);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoDesvestidaParteAcepto(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				MemoriaDeRegistroDePeticionesDeQuitarRopa componentInChildrenNotNull = character.GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>();
				RopaCubre flags = character.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				IRopaManager componentInChildren = character.GetComponentInChildren<IRopaManager>();
				componentInChildren.CantidadPiezasCubriendo(flags, ignorarOcultas: true, m_idsDesvestidas);
				RegistrarDijoDesvestidaParteAcepto(componentInChildren, componentInChildrenNotNull, m_idsDesvestidas);
				RegistroDeFuncionesDeDesvestirPieza.RegistrarDijoDesvestidaPiezaAcepto(componentInChildrenNotNull, m_idsDesvestidas);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
			finally
			{
				m_idsDesvestidas.Clear();
			}
		}

		public static void RegistrarDijoDesvestidaParteAcepto(IRopaManager manager, MemoriaDeRegistroDePeticionesDeQuitarRopa mem, IReadOnlyList<string> ropaIDs)
		{
			try
			{
				RopaParaAvatarUnificado instance = AsyncSingleton<RopaParaAvatarUnificado>.instance;
				IReadOnlyList<int> enumValoresInt = typeof(RopaCubre).GetEnumValoresInt();
				foreach (string ropaID in ropaIDs)
				{
					MapaDeRopa.RopaData ropaData = instance.ObtenerData(ropaID);
					foreach (int item in enumValoresInt)
					{
						if (item != 0 && ((int)ropaData.cubreFlag).HasFlag(item))
						{
							m_DesvestidasRopaCubre.Add(item);
						}
					}
				}
				foreach (int item2 in m_DesvestidasRopaCubre)
				{
					mem.RegistrarPeticion_Cumplida((RopaCubre)item2);
				}
			}
			finally
			{
				m_DesvestidasRopaCubre.Clear();
			}
		}

		public bool EsConsentidoDesvestirParte(string id, bool modificarResultado)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				OpcionesDeTHSDonaDeRopaCubreConTextoMutado componentInChildren = character.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>();
				ConsentNecesario componentInChildren2 = character.GetComponentInChildren<ConsentNecesario>();
				RopaCubre flags = componentInChildren.selectedEnums.Last();
				IRopaManager componentInChildren3 = character.GetComponentInChildren<IRopaManager>();
				componentInChildren3.CantidadPiezasCubriendo(flags, ignorarOcultas: true, m_piezasCubriendoTEMP);
				RopaCubre ropaCubre = RopaCubre.None;
				for (int i = 0; i < m_piezasCubriendoTEMP.Count; i++)
				{
					ropaCubre |= componentInChildren3.PiezaCubreFlags(m_piezasCubriendoTEMP[i], ignorarSiEstaOculta: true);
				}
				componentInChildren.puedeDesvestir = EsConsentidoDesvestirParteFlags(character, componentInChildren2, modificarResultado, ropaCubre, Sexo.femenino, componentInChildren.personalidad);
				return componentInChildren.puedeDesvestir;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
			finally
			{
				m_piezasCubriendoTEMP.Clear();
			}
		}

		public static bool EsConsentidoDesvestirParteFlags(Character character, ConsentNecesario necesario, bool modificarResultado, RopaCubre flags, Sexo sexo, Personalidad personalidad = null)
		{
			try
			{
				if (flags == RopaCubre.None)
				{
					return true;
				}
				flags = flags.FiltrarFlags(sexo);
				if (flags == RopaCubre.None)
				{
					Debug.LogError("al filtrar flags de piezacubre, estas flags quedaron vacias");
					return false;
				}
				flags.FlagsToList(m_PartesADescubrirTEMP);
				if (m_PartesADescubrirTEMP.Count == 0)
				{
					return true;
				}
				float menosOffsetMod;
				ParteDelCuerpoHumano menosConsentidaParte;
				float? masNoConsentidaOffsetMod;
				ParteDelCuerpoHumano? masNoConsentida;
				bool flag = necesario.TodosConsentidosConJerarquia(ConsentNecesario.Contextos.All, m_PartesADescubrirTEMP, TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.boca, out menosOffsetMod, out menosConsentidaParte, out masNoConsentidaOffsetMod, out masNoConsentida);
				if (!flag)
				{
					return false;
				}
				if (!modificarResultado)
				{
					return flag;
				}
				character.GetComponentInChildren<IRopaManager>();
				int num = 1;
				if (personalidad == null)
				{
					personalidad = character.GetComponentInChildren<Personalidad>();
				}
				return ((0.5f + (personalidad.sumicion + personalidad.exhibicionismo + personalidad.perverticidad) / 3f * 0.5f).OutPow(2f) / (1f + 0.5f * (float)(num - 1))).ProcMod(menosOffsetMod);
			}
			finally
			{
				m_PartesADescubrirTEMP.Clear();
			}
		}

		public bool EsParteCubierta(string id)
		{
			try
			{
				Character character = ObtenerCharacter(id);
				RopaCubre flags = character.GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				return character.GetComponentInChildren<IRopaManager>().CantidadPiezasCubriendo(flags, ignorarOcultas: true) > 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string DesvestirParteNombreM(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return OpcionesDeTHSDonaDeRopaCubreConTextoMutado.NombreLocalizadoNoMutadoDeRopaCubre(Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last());
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string DesvestirParteNombreF(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				RopaCubre ropaCubre = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				return OpcionesDeTHSDonaDeRopaCubreConTextoMutado.NombreLocalizadoMutadoDeRopaCubre(RestriccionDeEdad.adultos, Sexo.femenino, ropaCubre);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string DesvestirParteNombreFemDesdeMale(string conversantID)
		{
			try
			{
				Guid id = Guid.Parse(conversantID);
				RopaCubre ropaCubre = Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last();
				return OpcionesDeTHSDonaDeRopaCubreConTextoMutado.NombreLocalizadoMutadoDeRopaCubre(RestriccionDeEdad.adultos, Sexo.femenino, ropaCubre);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string DesvestirPartePosesivoPri(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(OpcionesDeTHSDonaDeRopaCubreConTextoMutado.DialogoDeRopaCubre(Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last()).plural, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string DesvestirPartePosesivoSeg(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return ObtenerDialogosUtil.ObtenerPosesivoSegundaPersona(OpcionesDeTHSDonaDeRopaCubreConTextoMutado.DialogoDeRopaCubre(Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>().selectedEnums.Last()).plural, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}
	}
}
