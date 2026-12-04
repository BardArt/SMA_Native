using System;
using System.Reflection;
using Assets.Productos.Juegos.Reception;
using Assets.Productos.Juegos.Reception.Scripts.Dependientes.Controlladores;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Auras;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.DialogueSys.Trabajos
{
	public class RegistroDeFuncionesDeContratacionDeModelos : CustomMonobehaviour
	{
		static RegistroDeFuncionesDeContratacionDeModelos()
		{
			LuaAutoRegisterAttribute.Load(MethodBase.GetCurrentMethod().DeclaringType);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			LuaAutoRegisterAttribute.Register(this);
			Lua.RegisterFunction("CurrentModelIsHired", this, GetType().GetMethod("CurrentModelIsHired"));
			Lua.RegisterFunction("HireCurrentModel", this, GetType().GetMethod("HireCurrentModel"));
			Lua.RegisterFunction("GetSalaryOfferAceptanceW", this, GetType().GetMethod("GetSalaryOfferAceptanceW"));
			Lua.RegisterFunction("ResetHiringVariables", this, GetType().GetMethod("ResetHiringVariables"));
			Lua.RegisterFunction("SetSalarioResultToEmplyerOffer", this, GetType().GetMethod("SetSalarioResultToEmplyerOffer"));
			Lua.RegisterFunction("SetSalarioResultToModelOffer", this, GetType().GetMethod("SetSalarioResultToModelOffer"));
			Lua.RegisterFunction("GetComisionOfferAceptanceW", this, GetType().GetMethod("GetComisionOfferAceptanceW"));
			Lua.RegisterFunction("SetComisionResultToEmplyerOffer", this, GetType().GetMethod("SetComisionResultToEmplyerOffer"));
			Lua.RegisterFunction("SetComisionResultToModelOffer", this, GetType().GetMethod("SetComisionResultToModelOffer"));
			Lua.RegisterFunction("DesistHiring", this, GetType().GetMethod("DesistHiring"));
			Lua.RegisterFunction("FireCurrentModel", this, GetType().GetMethod("FireCurrentModel"));
			Lua.RegisterFunction("ModeloIsSorryForFired", this, GetType().GetMethod("ModeloIsSorryForFired"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			LuaAutoRegisterAttribute.Unregister(this);
			Lua.UnregisterFunction("CurrentModelIsHired");
			Lua.UnregisterFunction("HireCurrentModel");
			Lua.UnregisterFunction("GetSalaryOfferAceptanceW");
			Lua.UnregisterFunction("ResetHiringVariables");
			Lua.UnregisterFunction("SetSalarioResultToEmplyerOffer");
			Lua.UnregisterFunction("SetSalarioResultToModelOffer");
			Lua.UnregisterFunction("GetComisionOfferAceptanceW");
			Lua.UnregisterFunction("SetComisionResultToEmplyerOffer");
			Lua.UnregisterFunction("SetComisionResultToModelOffer");
			Lua.UnregisterFunction("DesistHiring");
			Lua.UnregisterFunction("FireCurrentModel");
			Lua.UnregisterFunction("ModeloIsSorryForFired");
		}

		private FemaleChar GetcurrentFemaleCharacterFromOfficeActividad()
		{
			return ((ActividadConMaleAndFemaleCharacter)Actividad.running).currentFemaleCharacter;
		}

		private MaleChar GetcurrentMaleCharacterFromOfficeActividad()
		{
			return Singleton<ActividadesManager>.instance.current.mainPlayerCharacter as MaleChar;
		}

		private FemaleCharacterModelo GetcurrentFemaleCharacterModeloFromOfficeActividad()
		{
			return ((ActividadConMaleAndFemaleCharacter)Actividad.running).currentFemaleCharacter.GetComponentInChildren<FemaleCharacterModelo>();
		}

		private Texture2D GetPortraitFromOfficeActividad()
		{
			return GetcurrentFemaleCharacterFromOfficeActividad().GetComponentInChildren<SelfPortraitCamera>()?.TakeFemalePortrait();
		}

		public void ResetHiringVariables()
		{
			try
			{
				DialogueLua.SetVariable("SALARIO_OFERTA", -1f);
				DialogueLua.SetVariable("SALARIO_CONTRA_OFERTA", -1f);
				DialogueLua.SetVariable("SALARIO_DEFECTO", -1f);
				DialogueLua.SetVariable("SALARIO_RESULT", -1f);
				DialogueLua.SetVariable("COMISION_OFERTA", -1f);
				DialogueLua.SetVariable("COMISION_CONTRA_OFERTA", -1f);
				DialogueLua.SetVariable("COMISION_DEFECTO", -1f);
				DialogueLua.SetVariable("COMISION_RESULT", -1f);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void SetComisionResultToEmplyerOffer()
		{
			try
			{
				float asFloat = DialogueLua.GetVariable("COMISION_OFERTA").AsFloat;
				DialogueLua.SetVariable("COMISION_RESULT", asFloat);
				BuffDeCharacter componentInChildren = GetcurrentFemaleCharacterFromOfficeActividad().GetComponentInChildren<BuffDeCharacter>();
				if (componentInChildren == null)
				{
					Debug.LogException(new ArgumentNullException("bufable", "bufable null reference."), this);
				}
				FemaleCharacterModelo femaleCharacterModelo = GetcurrentFemaleCharacterModeloFromOfficeActividad();
				MaleChar maleChar = GetcurrentMaleCharacterFromOfficeActividad();
				float desiredComisionByPobrezaYAvaricia = femaleCharacterModelo.GetDesiredComisionByPobrezaYAvaricia();
				desiredComisionByPobrezaYAvaricia = FemaleCharacterModelo.DescuentoDeComisionPorExp(MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, maleChar.ID_UnicoString, 0f), desiredComisionByPobrezaYAvaricia);
				int num = Mathf.RoundToInt(asFloat - desiredComisionByPobrezaYAvaricia);
				if (num > 0)
				{
					num = Mathf.Clamp(num, 1, 10);
					BuffMap map = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.FavorabilityByCommission");
					if (map == null)
					{
						Debug.LogException(new ArgumentNullException("map", "map null reference."));
					}
					Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
					if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnFavorabilityTowardCharacterValueArg>(efecto.argumentoID, out var instance))
					{
						Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
					}
					instance.towardID = maleChar.ID_UnicoString;
					instance.add = num;
					DisplayableBuff eventoBuff = map.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, maleChar.ID_UnicoString, instance);
					if (eventoBuff == null)
					{
						Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
					}
					eventoBuff.showSmallMsgOnStart = true;
					eventoBuff.showSmallMsgOnEnd = true;
					componentInChildren.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void SetComisionResultToModelOffer()
		{
			try
			{
				DialogueLua.SetVariable("COMISION_RESULT", DialogueLua.GetVariable("COMISION_CONTRA_OFERTA").AsFloat);
				throw new NotSupportedException("ya no es necesario, ahora la oferta de la female se pasa a la male");
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void SetSalarioResultToEmplyerOffer()
		{
			try
			{
				float asFloat = DialogueLua.GetVariable("SALARIO_OFERTA").AsFloat;
				DialogueLua.SetVariable("SALARIO_RESULT", asFloat);
				float desiredSalaryByPobrezaYAvaricia = GetcurrentFemaleCharacterModeloFromOfficeActividad().GetDesiredSalaryByPobrezaYAvaricia();
				MaleChar maleChar = GetcurrentMaleCharacterFromOfficeActividad();
				desiredSalaryByPobrezaYAvaricia = FemaleCharacterModelo.DescuentoDeSalarioPorExp(MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, maleChar.ID_UnicoString, 0f), desiredSalaryByPobrezaYAvaricia);
				float num = asFloat / desiredSalaryByPobrezaYAvaricia;
				BuffDeCharacter componentInChildren = GetcurrentFemaleCharacterFromOfficeActividad().GetComponentInChildren<BuffDeCharacter>();
				if (componentInChildren == null)
				{
					Debug.LogException(new ArgumentNullException("bufable", "bufable null reference."), this);
				}
				if (num > 1f)
				{
					float x = Mathf.InverseLerp(1f, 10f, num);
					x = x.OutPow(3f);
					float add = Mathf.Lerp(0f, 35f, x);
					BuffMap map = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.FavorabilityBySalary");
					if (map == null)
					{
						Debug.LogException(new ArgumentNullException("map", "map null reference."));
					}
					Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
					if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnFavorabilityTowardCharacterValueArg>(efecto.argumentoID, out var instance))
					{
						Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
					}
					instance.towardID = maleChar.ID_UnicoString;
					instance.add = add;
					DisplayableBuff eventoBuff = map.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, maleChar.ID_UnicoString, instance);
					if (eventoBuff == null)
					{
						Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
					}
					eventoBuff.showSmallMsgOnStart = true;
					eventoBuff.showSmallMsgOnEnd = true;
					componentInChildren.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void SetSalarioResultToModelOffer()
		{
			try
			{
				DialogueLua.SetVariable("SALARIO_RESULT", DialogueLua.GetVariable("SALARIO_CONTRA_OFERTA").AsFloat);
				throw new NotSupportedException("ya no es necesario, ahora la oferta de la female se pasa a la male");
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public float GetComisionOfferAceptanceW()
		{
			try
			{
				FemaleCharacterModelo femaleCharacterModelo = GetcurrentFemaleCharacterModeloFromOfficeActividad();
				MaleChar maleChar = GetcurrentMaleCharacterFromOfficeActividad();
				float desiredComisionByPobrezaYAvaricia = femaleCharacterModelo.GetDesiredComisionByPobrezaYAvaricia();
				desiredComisionByPobrezaYAvaricia = FemaleCharacterModelo.DescuentoDeComisionPorExp(MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, maleChar.ID_UnicoString, 0f), desiredComisionByPobrezaYAvaricia);
				float asFloat = DialogueLua.GetVariable("COMISION_OFERTA").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("COMISION_CONTRA_OFERTA").AsFloat;
				float num = asFloat / desiredComisionByPobrezaYAvaricia;
				if (num < 0.8f)
				{
					if (asFloat2 <= 0f)
					{
						asFloat2 = Mathf.RoundToInt((desiredComisionByPobrezaYAvaricia / 100f).OutPow(2f) * 100f);
						DialogueLua.SetVariable("COMISION_CONTRA_OFERTA", asFloat2);
					}
					else
					{
						float b = (desiredComisionByPobrezaYAvaricia * 0.8f / 100f).OutPow(2f) * 100f;
						asFloat2 = Mathf.Lerp(desiredComisionByPobrezaYAvaricia * 0.8f, b, (1f - num).InPow(2f));
						asFloat2 = Mathf.RoundToInt(asFloat2);
						DialogueLua.SetVariable("COMISION_CONTRA_OFERTA", asFloat2);
					}
				}
				DialogueLua.SetVariable("COMISION_DEFECTO", asFloat + 1f);
				return num;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public float GetSalaryOfferAceptanceW()
		{
			try
			{
				FemaleCharacterModelo femaleCharacterModelo = GetcurrentFemaleCharacterModeloFromOfficeActividad();
				MaleChar maleChar = GetcurrentMaleCharacterFromOfficeActividad();
				float desiredSalaryByPobrezaYAvaricia = femaleCharacterModelo.GetDesiredSalaryByPobrezaYAvaricia();
				desiredSalaryByPobrezaYAvaricia = FemaleCharacterModelo.DescuentoDeSalarioPorExp(MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, maleChar.ID_UnicoString, 0f), desiredSalaryByPobrezaYAvaricia);
				float asFloat = DialogueLua.GetVariable("SALARIO_OFERTA").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("SALARIO_CONTRA_OFERTA").AsFloat;
				float num = asFloat / desiredSalaryByPobrezaYAvaricia;
				if (num < 0.8f)
				{
					if (asFloat2 <= 0f)
					{
						asFloat2 = desiredSalaryByPobrezaYAvaricia * 2f;
						DialogueLua.SetVariable("SALARIO_CONTRA_OFERTA", asFloat2);
					}
					else
					{
						asFloat2 = Mathf.Lerp(desiredSalaryByPobrezaYAvaricia * 0.8f, desiredSalaryByPobrezaYAvaricia * 0.8f * 2f, (1f - num).InPow(2f));
						asFloat2 = Mathf.Round(asFloat2 / 5f) * 5f;
						DialogueLua.SetVariable("SALARIO_CONTRA_OFERTA", asFloat2);
					}
				}
				DialogueLua.SetVariable("SALARIO_DEFECTO", asFloat + 5f);
				return num;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return 0f;
			}
		}

		public bool CurrentModelIsHired()
		{
			try
			{
				SMAGameplayController instance = Singleton<SMAGameplayController>.instance;
				string npcID = GetcurrentFemaleCharacterFromOfficeActividad().ID_Unico.ToString();
				return instance.IsHired(npcID);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void DesistHiring()
		{
			try
			{
				RemoveBuffBySalary();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		private void RemoveBuffBySalary()
		{
			FemaleChar femaleChar = GetcurrentFemaleCharacterFromOfficeActividad();
			MaleChar maleChar = GetcurrentMaleCharacterFromOfficeActividad();
			BuffDeCharacter componentInChildren = femaleChar.GetComponentInChildren<BuffDeCharacter>();
			if (componentInChildren == null)
			{
				Debug.LogException(new ArgumentNullException("bufable", "bufable null reference."), this);
			}
			string eventoID = BuffMap.GenerateBuffID("Tvalle.Buff.FavorabilityBySalary", maleChar.ID_UnicoString);
			string eventoID2 = BuffMap.GenerateBuffID("Tvalle.Buff.FavorabilityByCommission", maleChar.ID_UnicoString);
			componentInChildren.eventos.Remove(eventoID);
			componentInChildren.eventos.Remove(eventoID2);
		}

		[LuaAutoRegister]
		public void UpdateCurrentModelPortrait()
		{
			try
			{
				ISujetoIdentificableNpc sujetoIdentificableNpc = LoaderDeNpcFemeninos.ReadFromMemoryNPC(GetcurrentFemaleCharacterFromOfficeActividad().ID_Unico.ToString(), GlobalSingletonV2<MemoriaJson>.instance);
				Texture2D portraitFromOfficeActividad = GetPortraitFromOfficeActividad();
				try
				{
					MemoriaDeSujetosNpcFemenina.EscribirPortraitDeNpcAMemoria(GlobalSingletonV2<MemoriaJson>.instance, sujetoIdentificableNpc, portraitFromOfficeActividad);
				}
				finally
				{
					sujetoIdentificableNpc?.Destruir();
					if (portraitFromOfficeActividad != null)
					{
						UnityEngine.Object.Destroy(portraitFromOfficeActividad);
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void HireCurrentModel()
		{
			try
			{
				SMAGameplayController instance = Singleton<SMAGameplayController>.instance;
				FemaleChar femaleChar = GetcurrentFemaleCharacterFromOfficeActividad();
				string npcID = femaleChar.ID_Unico.ToString();
				float asFloat = DialogueLua.GetVariable("COMISION_RESULT").AsFloat;
				float asFloat2 = DialogueLua.GetVariable("SALARIO_RESULT").AsFloat;
				if (!instance.TryHire(npcID, asFloat2, asFloat, GetPortraitFromOfficeActividad(), disposePortrait: true, femaleChar))
				{
					ConfirmacionMiembros dialog = Singleton<ModalWindow>.instance.MostrarConfirmacion();
					dialog.SetPreguntaText("It was not possible to hire this model.");
					dialog.noMostrarOtraVezToggle.interactable = false;
					dialog.cancelar.gameObject.SetActive(value: false);
					dialog.aceptar.onClick.AddListener(delegate
					{
						Singleton<ModalWindow>.instance.Clear(dialog);
					});
				}
				else
				{
					EntrevistaScoreFemaleFromPool entrevistaScoreFemaleFromPool = Actividad.running as EntrevistaScoreFemaleFromPool;
					if (entrevistaScoreFemaleFromPool == null)
					{
						Debug.LogError("modelo contratada, pero no se pudo finalizar campaing, actividad instance es invalida");
					}
					else
					{
						entrevistaScoreFemaleFromPool.FlagModelWasHired();
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool ModeloIsSorryForFired()
		{
			try
			{
				MaleChar maleChar = GetcurrentMaleCharacterFromOfficeActividad();
				ICharacterKarma componentEnRoot = maleChar.GetComponentEnRoot<ICharacterKarma>();
				componentEnRoot.UpdateValor();
				float valor = componentEnRoot.valor;
				bool flag = valor < 0f;
				float num = Mathf.Abs(valor) / 100f;
				FemaleChar femaleChar = GetcurrentFemaleCharacterFromOfficeActividad();
				ConcentToHeroMinimoDeFemale componentEnRoot2 = femaleChar.GetComponentEnRoot<ConcentToHeroMinimoDeFemale>();
				ConsentToHero componentEnRoot3 = femaleChar.GetComponentEnRoot<ConsentToHero>();
				Rage componentEnRoot4 = femaleChar.GetComponentEnRoot<Rage>();
				EmocionHacia componentNotNull = componentEnRoot3.GetComponentNotNull<EmocionHacia>();
				EmocionHacia componentNotNull2 = componentEnRoot4.GetComponentNotNull<EmocionHacia>();
				float num2 = componentEnRoot2.total + componentNotNull.EstimadoPara(maleChar.ID_UnicoString);
				float num3 = componentNotNull2.EstimadoPara(maleChar.ID_UnicoString);
				float num4 = num2 * (flag ? 1f : num);
				num3 *= (flag ? num : 1f);
				return num4 - num3 > 0f;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void FireCurrentModel()
		{
			try
			{
				SMAGameplayController instance = Singleton<SMAGameplayController>.instance;
				FemaleChar femaleChar = GetcurrentFemaleCharacterFromOfficeActividad();
				string npcID = femaleChar.ID_Unico.ToString();
				if (!instance.TryFire(npcID, out var salary))
				{
					ConfirmacionMiembros dialog = Singleton<ModalWindow>.instance.MostrarConfirmacion();
					dialog.SetPreguntaText("It was not possible to fire this model.");
					dialog.noMostrarOtraVezToggle.interactable = false;
					dialog.cancelar.gameObject.SetActive(value: false);
					dialog.aceptar.onClick.AddListener(delegate
					{
						Singleton<ModalWindow>.instance.Clear(dialog);
					});
					return;
				}
				RemoveBuffBySalary();
				MeetingHiredFemaleModel meetingHiredFemaleModel = Actividad.running as MeetingHiredFemaleModel;
				if (meetingHiredFemaleModel == null)
				{
					Debug.LogError("actividad instance es invalida");
					return;
				}
				meetingHiredFemaleModel.FlagModelWasFired();
				CharacterWallet componentEnRoot = GetcurrentMaleCharacterFromOfficeActividad().GetComponentEnRoot<CharacterWallet>();
				DateTime now = Singleton<TiempoDeJuego>.instance.now;
				DateTime dateTime = now.Next(DayOfWeek.Friday);
				DateTime dateTime2 = now.Last(DayOfWeek.Monday);
				int num = (int)Math.Ceiling((now - dateTime2).TotalDays);
				int num2 = (int)Math.Ceiling((dateTime - now).TotalDays);
				float num3 = salary / 5f;
				float num4 = (float)num * num3;
				float num5 = (float)num * 0.5f * (float)num2;
				componentEnRoot.Change("fiat", 0f - (num4 + num5), femaleChar.nombreCompleto);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}
	}
}
