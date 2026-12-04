using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.CharacterMemoria;
using Assets._ReusableScripts.Globales.Updater;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.ScenaManagers.DialogueSystem
{
	public sealed class EntrevistaDiaSysFunciones : CustomUpdatedMonobehaviourBase
	{
		public float probabilidadDePrimerResponce = 0.15f;

		[ReadOnlyUI]
		[SerializeField]
		private float m_chances2;

		[ReadOnlyUI]
		[SerializeField]
		private float m_chances3;

		[ReadOnlyUI]
		[SerializeField]
		private float m_chances4;

		[ReadOnlyUI]
		[SerializeField]
		private float m_chances5;

		[ReadOnlyUI]
		[SerializeField]
		private float m_chances6;

		private ForcedUpdateId m_chances2UpdateID;

		private ForcedUpdateId m_chances3UpdateID;

		private ForcedUpdateId m_chances4UpdateID;

		private ForcedUpdateId m_chances5UpdateID;

		private ForcedUpdateId m_chances6UpdateID;

		private EntrevistaConFemaleCharacter m_manager;

		private const string DespacharSeguridadPreguntaKey = "DESPACHAR_SEGURIDAD_PREGUNTA";

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_manager = Actividad.running as EntrevistaConFemaleCharacter;
			while (m_manager == null)
			{
				yield return null;
				m_manager = Actividad.running as EntrevistaConFemaleCharacter;
			}
			Registrar();
		}

		private void Init()
		{
			if (m_manager == null)
			{
				throw new ArgumentNullException("m_manager", "m_manager null reference.");
			}
		}

		private void Clear()
		{
			m_manager = null;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Registrar();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			UnRegistrar();
		}

		private void Registrar()
		{
			Lua.RegisterFunction("CurrentCharDePoolEsConocida", this, typeof(EntrevistaDiaSysFunciones).GetMethod("CurrentCharDePoolEsConocida"));
			Lua.RegisterFunction("CurrentCharRegistrarComoConocida", this, typeof(EntrevistaDiaSysFunciones).GetMethod("CurrentCharRegistrarComoConocida"));
			Lua.RegisterFunction("CurrentCharRegistrarComoSaludado", this, typeof(EntrevistaDiaSysFunciones).GetMethod("CurrentCharRegistrarComoSaludado"));
			Lua.RegisterFunction("CurrentCharDePoolEsTimida", this, typeof(EntrevistaDiaSysFunciones).GetMethod("CurrentCharDePoolEsTimida"));
			Lua.RegisterFunction("CurrentCharDePoolEsPervertida", this, typeof(EntrevistaDiaSysFunciones).GetMethod("CurrentCharDePoolEsPervertida"));
			Lua.RegisterFunction("CurrentCharDePoolEsRespetuoza", this, typeof(EntrevistaDiaSysFunciones).GetMethod("CurrentCharDePoolEsRespetuoza"));
			Lua.RegisterFunction("CurrentCharDePoolEsGrosera", this, typeof(EntrevistaDiaSysFunciones).GetMethod("CurrentCharDePoolEsGrosera"));
			Lua.RegisterFunction("ProcPrimerResponceMenu", this, typeof(EntrevistaDiaSysFunciones).GetMethod("ProcPrimerResponceMenu"));
			Lua.RegisterFunction("TerminarEntrevistaUserDefault", this, typeof(EntrevistaDiaSysFunciones).GetMethod("TerminarEntrevistaUserDefault"));
			Lua.RegisterFunction("TerminarEntrevistaUser", this, typeof(EntrevistaDiaSysFunciones).GetMethod("TerminarEntrevistaUser"));
			Lua.RegisterFunction("TerminarEntrevistaInviadaAOtraAgencia", this, typeof(EntrevistaDiaSysFunciones).GetMethod("TerminarEntrevistaInviadaAOtraAgencia"));
			Lua.RegisterFunction("FemaleDespachada", this, typeof(EntrevistaDiaSysFunciones).GetMethod("FemaleDespachada"));
			Lua.RegisterFunction("TerminarEntrevistaSelf", this, typeof(EntrevistaDiaSysFunciones).GetMethod("TerminarEntrevistaSelf"));
			Lua.RegisterFunction("ResponseProc1", this, typeof(EntrevistaDiaSysFunciones).GetMethod("ResponseProc1"));
			Lua.RegisterFunction("RegistrarConversantePreguntoSiActorEstaSeguroDeRetirarla", this, typeof(EntrevistaDiaSysFunciones).GetMethod("RegistrarConversantePreguntoSiActorEstaSeguroDeRetirarla"));
			Lua.RegisterFunction("LeerConversantePreguntoSiActorEstaSeguroDeRetirarla", this, typeof(EntrevistaDiaSysFunciones).GetMethod("LeerConversantePreguntoSiActorEstaSeguroDeRetirarla"));
			Init();
		}

		private void UnRegistrar()
		{
			Lua.UnregisterFunction("CurrentCharDePoolEsConocida");
			Lua.UnregisterFunction("CurrentCharRegistrarComoConocida");
			Lua.UnregisterFunction("CurrentCharRegistrarComoSaludado");
			Lua.UnregisterFunction("CurrentCharDePoolEsTimida");
			Lua.UnregisterFunction("CurrentCharDePoolEsPervertida");
			Lua.UnregisterFunction("CurrentCharDePoolEsRespetuoza");
			Lua.UnregisterFunction("CurrentCharDePoolEsGrosera");
			Lua.UnregisterFunction("ProcPrimerResponceMenu");
			Lua.UnregisterFunction("TerminarEntrevistaUserDefault");
			Lua.UnregisterFunction("TerminarEntrevistaUser");
			Lua.UnregisterFunction("TerminarEntrevistaInviadaAOtraAgencia");
			Lua.UnregisterFunction("FemaleDespachada");
			Lua.UnregisterFunction("TerminarEntrevistaSelf");
			Lua.UnregisterFunction("ResponseProc1");
			Lua.UnregisterFunction("RegistrarConversantePreguntoSiActorEstaSeguroDeRetirarla");
			Lua.UnregisterFunction("LeerConversantePreguntoSiActorEstaSeguroDeRetirarla");
			Clear();
		}

		public void TerminarEntrevistaInviadaAOtraAgencia()
		{
			m_manager.femalePresencia = EntrevistaConFemaleCharacter.FemalePresencia.retiradaAOtraAgencia;
		}

		public void TerminarEntrevistaUser(object interesadoObject)
		{
			bool interesado = Convert.ToBoolean(interesadoObject);
			FemaleDespachada(interesado);
		}

		public void TerminarEntrevistaUserDefault()
		{
			m_manager.femalePresencia = EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorUser;
		}

		public void TerminarEntrevistaSelf(object reaccionObj)
		{
			if (!Enum.TryParse<ReaccionHumana>(reaccionObj.ToString(), out var result))
			{
				Debug.LogException(new InvalidOperationException(), this);
			}
			else
			{
				FemaleDespachadaSelf(result);
			}
		}

		public void FemaleDespachada(bool interesado)
		{
			EntrevistaConFemaleCharacter.FemalePresencia femalePresencia = (interesado ? EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorUserInteresado : EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorUserNoInteresado);
			m_manager.femalePresencia = femalePresencia;
		}

		public void FemaleDespachadaSelf(ReaccionHumana reaccion)
		{
			EntrevistaConFemaleCharacter.FemalePresencia femalePresencia = reaccion switch
			{
				ReaccionHumana.dolor => EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaDolor, 
				ReaccionHumana.rabia => EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaRabia, 
				ReaccionHumana.miedo => EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaMiedo, 
				ReaccionHumana.arousal => EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaArousal, 
				ReaccionHumana.decepcion => EntrevistaConFemaleCharacter.FemalePresencia.retiradaPorSiMismaDecepcion, 
				_ => throw new ArgumentOutOfRangeException(reaccion.ToString()), 
			};
			m_manager.femalePresencia = femalePresencia;
		}

		public void RegistrarConversantePreguntoSiActorEstaSeguroDeRetirarla()
		{
			try
			{
				RegistroDeFuncionesDeCharacterMemoria.RegistrarDatoEnSessionStatic(DialogueLua.GetVariable("ConversantID").AsString, "DESPACHAR_SEGURIDAD_PREGUNTA");
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool LeerConversantePreguntoSiActorEstaSeguroDeRetirarla()
		{
			try
			{
				return RegistroDeFuncionesDeCharacterMemoria.DatoRegistradoEnSessionStatic(DialogueLua.GetVariable("ConversantID").AsString, "DESPACHAR_SEGURIDAD_PREGUNTA");
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
		}

		public bool ProcPrimerResponceMenu(float mod = 1f)
		{
			return UnityEngine.Random.value < probabilidadDePrimerResponce * mod;
		}

		public bool CurrentCharDePoolEsConocida()
		{
			return m_manager.currentFemaleCharacterMemoriaPermanente.ConoceACurrentMainCharacter();
		}

		public void CurrentCharRegistrarComoConocida()
		{
			m_manager.currentFemaleCharacterMemoriaPermanente.RegistrarCurrentMainCharacterComoConocido();
		}

		public void CurrentCharRegistrarComoSaludado()
		{
			m_manager.currentFemaleCharacterMemoriaPermanente.RegistrarCurrentMainCharacterComoSaludado(Singleton<TiempoDeJuego>.instance.now);
		}

		public bool CurrentCharDePoolEsTimida()
		{
			return m_manager.currentFemaleCharacterPersonalidad.timido;
		}

		public bool CurrentCharDePoolEsPervertida()
		{
			return m_manager.currentFemaleCharacterPersonalidad.pervertido;
		}

		public bool CurrentCharDePoolEsRespetuoza()
		{
			return m_manager.currentFemaleCharacterPersonalidad.respetuoso;
		}

		public bool CurrentCharDePoolEsGrosera()
		{
			return m_manager.currentFemaleCharacterPersonalidad.grosero;
		}

		public bool ResponseProc1(float countFloat, float indexFloat)
		{
			try
			{
				int num = Mathf.RoundToInt(countFloat);
				int num2 = Mathf.RoundToInt(indexFloat);
				float num3 = 1f / (float)num;
				float num4 = (float)num2 * num3;
				float num5 = (float)(num2 + 1) * num3;
				float num6 = num switch
				{
					2 => m_chances2, 
					3 => m_chances3, 
					4 => m_chances4, 
					5 => m_chances5, 
					6 => m_chances6, 
					_ => throw new ArgumentOutOfRangeException(num.ToString()), 
				};
				if (num2 + 1 == num)
				{
					num5 = 1f;
				}
				if (num2 == 0)
				{
					num4 = 0f;
				}
				if (num4 == num5)
				{
					throw new InvalidOperationException();
				}
				return num6 >= num4 && num6 <= num5;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public override void OnUpdateEvent1()
		{
			m_chances2 = UnityEngine.Random.value;
			m_chances3 = UnityEngine.Random.value;
			m_chances4 = UnityEngine.Random.value;
			m_chances5 = UnityEngine.Random.value;
			m_chances6 = UnityEngine.Random.value;
			m_chances2UpdateID = (m_chances3UpdateID = (m_chances4UpdateID = (m_chances5UpdateID = (m_chances6UpdateID = ForcedUpdateId.current))));
		}
	}
}
