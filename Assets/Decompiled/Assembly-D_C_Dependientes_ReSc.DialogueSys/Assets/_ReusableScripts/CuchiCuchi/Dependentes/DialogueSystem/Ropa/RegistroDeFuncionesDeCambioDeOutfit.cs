using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Chars.Ropa.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.Funciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Local;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.Textos;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa
{
	public class RegistroDeFuncionesDeCambioDeOutfit : CustomUpdatedMonobehaviourBase
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("EsConsentidoCurrentSelectedOutfit", this, GetType().GetMethod("EsConsentidoCurrentSelectedOutfit"));
			Lua.RegisterFunction("MiParteNoConsentidoParaOutfitLocalizado", this, GetType().GetMethod("MiParteNoConsentidoParaOutfitLocalizado"));
			Lua.RegisterFunction("MiParteNoConsentidoParaOutfitLocalizadoConMedio", this, GetType().GetMethod("MiParteNoConsentidoParaOutfitLocalizadoConMedio"));
			Lua.RegisterFunction("PoseePrendasDeRopaDeCurrentConjunto", this, GetType().GetMethod("PoseePrendasDeRopaDeCurrentConjunto"));
			Lua.RegisterFunction("CambiarAtuendo", this, GetType().GetMethod("CambiarAtuendo"));
			Lua.RegisterFunction("CambiarAtuendoCheap", this, GetType().GetMethod("CambiarAtuendoCheap"));
			Lua.RegisterFunction("CambiarAtuendoCommon", this, GetType().GetMethod("CambiarAtuendoCommon"));
			Lua.RegisterFunction("CambiarAtuendoExpensive", this, GetType().GetMethod("CambiarAtuendoExpensive"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("EsConsentidoCurrentSelectedOutfit");
			Lua.UnregisterFunction("MiParteNoConsentidoParaOutfitLocalizado");
			Lua.UnregisterFunction("MiParteNoConsentidoParaOutfitLocalizadoConMedio");
			Lua.UnregisterFunction("PoseePrendasDeRopaDeCurrentConjunto");
			Lua.UnregisterFunction("CambiarAtuendo");
			Lua.UnregisterFunction("CambiarAtuendoCheap");
			Lua.UnregisterFunction("CambiarAtuendoCommon");
			Lua.UnregisterFunction("CambiarAtuendoExpensive");
		}

		public bool PoseePrendasDeRopaDeCurrentConjunto()
		{
			try
			{
				JsonUtility.FromJson<ConjuntoDeRopa>(DialogueLua.GetVariable(DiccMemOutfits.currentConjuntoSerializedData).AsString);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool EsConsentidoCurrentSelectedOutfit()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				ConsentNecesario componentInChildren = Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<ConsentNecesario>();
				RopaCubre asInt = (RopaCubre)DialogueLua.GetVariable(DiccMemOutfits.currentConjuntoCubreFlags).AsInt;
				HashSet<int> hashSet = new HashSet<int>();
				foreach (RopaCubre item in typeof(RopaCubre).GetEnumValoresObject())
				{
					if (item != RopaCubre.None && !((int)asInt).HasFlag((int)item))
					{
						hashSet.Add((int)item.ParceToParteDelCuerpoHumano());
					}
				}
				ParteDelCuerpoHumano menosConsentidaParte = ParteDelCuerpoHumano.pecho;
				ParteDelCuerpoHumano? masNoConsentida = null;
				ParteDelCuerpoHumano[] array = (from ParteDelCuerpoHumano p in hashSet
					where p.EsFemenina()
					select p).ToArray();
				float menosOffsetMod;
				float? masNoConsentidaOffsetMod;
				bool flag = array.Length == 0 || componentInChildren.TodosConsentidosConJerarquia(ConsentNecesario.Contextos.All, array, TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.boca, out menosOffsetMod, out menosConsentidaParte, out masNoConsentidaOffsetMod, out masNoConsentida);
				if (!flag)
				{
					DialogueLua.SetVariable(DiccMemOutfits.currentParteMenosConsentida, menosConsentidaParte.ToString());
					if (masNoConsentida.HasValue)
					{
						DialogueLua.SetVariable(DiccMemOutfits.currentParteMasNoConsentida, masNoConsentida.Value.ToString());
					}
					else
					{
						DialogueLua.SetVariable(DiccMemOutfits.currentParteMasNoConsentida, string.Empty);
					}
				}
				return flag;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public string MiParteNoConsentidoParaOutfitLocalizado()
		{
			try
			{
				ObtenerMiDialogoYParteDialogoDeConversante(out var parteLocal, out var miLocal);
				return miLocal + " " + parteLocal;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public string MiParteNoConsentidoParaOutfitLocalizadoConMedio(string medio)
		{
			try
			{
				ObtenerMiDialogoYParteDialogoDeConversante(out var parteLocal, out var miLocal);
				return miLocal + " " + medio + " " + parteLocal;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return "ERROR";
			}
		}

		public static void ObtenerMiDialogoYParteDialogoDeConversante(out string parteLocal, out string miLocal)
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
			ParteDelCuerpoHumano parteDelCuerpoHumano = (string.IsNullOrWhiteSpace(DialogueLua.GetVariable(DiccMemOutfits.currentParteMasNoConsentida).AsString) ? RegistroDeFuncionesDeCanEstimular.ObtenerParteDelCuerpoHumano(DialogueLua.GetVariable(DiccMemOutfits.currentParteMenosConsentida).AsString) : RegistroDeFuncionesDeCanEstimular.ObtenerParteDelCuerpoHumano(DialogueLua.GetVariable(DiccMemOutfits.currentParteMasNoConsentida).AsString));
			DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = RegistroDeFuncionesDeCanEstimular.DialogoLocalParteDelCuerpo(parteDelCuerpoHumano, usarPrimero: false);
			Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miParte = parteDelCuerpoHumano;
			if (character is FemaleChar)
			{
				parteLocal = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, character.GetComponentInChildren<Personalidad>()?.ObtenerRestriccion() ?? RestriccionDeEdad.adolecentes, Sexo.femenino, parteDelCuerpoHumano);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miParteWasFemale = true;
			}
			else
			{
				parteLocal = RegistroDeFuncionesDeCanEstimular.NombreLocalizadoMutadoDeParteDelCuerpoHumano(dialogoInfoParteDelCuerpo, RestriccionDeEdad.adultos, Sexo.masculino, parteDelCuerpoHumano);
				Singleton<DialogueSystemLocalization>.instance.lastUsedParameters.miParteWasFemale = false;
			}
			miLocal = ObtenerDialogosUtil.ObtenerPosesivoPrimeraPersona(dialogoInfoParteDelCuerpo.plural, DireccionDeEstimulo.recibida);
		}

		public void CambiarAtuendo()
		{
			CameraFade.FadeOutMain(0f);
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id);
				ConjuntoDeRopaLoader componentInChildren = character.GetComponentInChildren<ConjuntoDeRopaLoader>();
				RopaCubre asInt = (RopaCubre)DialogueLua.GetVariable(DiccMemOutfits.currentConjuntoCubreFlags).AsInt;
				RopaCubre cubriendoFlags = componentInChildren.manager.cubriendoFlags;
				List<(string, RopaCubre)> list = new List<(string, RopaCubre)>();
				foreach (RopaCubre item in typeof(RopaCubre).GetEnumValoresObject())
				{
					if (item == RopaCubre.None || !((int)cubriendoFlags).HasFlag((int)item) || ((int)asInt).HasFlag((int)item))
					{
						continue;
					}
					bool flag = false;
					foreach (PiezaDeRopaBase piezasPuesta in componentInChildren.piezasPuestas)
					{
						if (((int)componentInChildren.CurrentPiezaCubreFlags(piezasPuesta.dataDeRopa.stringId, ignorarOcultas: true)).HasFlag((int)item))
						{
							flag = true;
							list.Add((piezasPuesta.dataDeRopa.stringId, item));
						}
					}
					if (!flag)
					{
						list.Add((string.Empty, item));
					}
				}
				EstimulosPorQuitarPrendasDeRopa componentInChildren2 = character.GetComponentInChildren<EstimulosPorQuitarPrendasDeRopa>();
				if (componentInChildren2 != null)
				{
					foreach (var item2 in list)
					{
						if (!string.IsNullOrWhiteSpace(item2.Item1))
						{
							componentInChildren2.TryRegistrarPedido(item2.Item1, puedeDesvestir: false, forzar: false, CurrentMainCharacter<CurrentMainChar, MainChar>.current);
						}
					}
				}
				ConjuntoDeRopa conjuntoDeRopa = JsonUtility.FromJson<ConjuntoDeRopa>(DialogueLua.GetVariable(DiccMemOutfits.currentConjuntoSerializedData).AsString);
				ConjuntoDeRopa.VerificarYCorregirIntegridadPiezasConMsg(conjuntoDeRopa);
				ConjuntoDeRopa.VerificarYCorregirIntegridadMaterialesConMsg(conjuntoDeRopa);
				componentInChildren.StartCoroutine(componentInChildren.LoadConjuntoAsset(conjuntoDeRopa, removerExistentes: true, delegate
				{
					CameraFade.FadeInMain(1f);
				}));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void CambiarAtuendoCheap()
		{
			CameraFade.FadeOutMain(0f);
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				RopaAdminDeCharacter componentInChildren = Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<RopaAdminDeCharacter>();
				componentInChildren.generated += RopaConjuntoGenerador_generated;
				StartCoroutine(componentInChildren.Generar(ItemQuality.Defective, 50f));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void CambiarAtuendoCommon()
		{
			CameraFade.FadeOutMain(0f);
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				RopaAdminDeCharacter componentInChildren = Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<RopaAdminDeCharacter>();
				componentInChildren.generated += RopaConjuntoGenerador_generated;
				StartCoroutine(componentInChildren.Generar(ItemQuality.Uncommon, 50f));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void CambiarAtuendoExpensive()
		{
			CameraFade.FadeOutMain(0f);
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				RopaAdminDeCharacter componentInChildren = Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<RopaAdminDeCharacter>();
				componentInChildren.generated += RopaConjuntoGenerador_generated;
				StartCoroutine(componentInChildren.Generar(ItemQuality.Legendary, 50f));
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private void RopaConjuntoGenerador_generated(RopaAdminDeCharacter obj)
		{
			obj.generated -= RopaConjuntoGenerador_generated;
			CameraFade.FadeInMain(1f);
		}
	}
}
