using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Historiales;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques
{
	public abstract class SonidosUnaVezDeToquesBase<TISonidoUnaVez> : ReproductorDeSonidosUnaVez<TISonidoUnaVez>, IReproductorDeSonidoDeToques, IReproductorDeSonidos where TISonidoUnaVez : class, ISonidoUnaVez
	{
		public bool debugDrawToques;

		public SonidosUnaVezDeToquesBaseConfig toquesConfig = new SonidosUnaVezDeToquesBaseConfig();

		[ReadOnlyUI]
		[SerializeField]
		private List<UnityEngine.Object> m_EstimulablesDebug;

		private List<IEstimulablePorToques> m_Estimulables = new List<IEstimulablePorToques>();

		private HistorialGenerico<SonidoProductor> m_historialDeSonidoProductor = new HistorialGenerico<SonidoProductor>();

		private static List<EstimuloTactil> m_TEMP = new List<EstimuloTactil>();

		public sealed override int updateEvent1Index => 71;

		public sealed override int updateEvent2Index => 72;

		public event RegistrandoDeToqueDeSonidoHandler registrandoToque;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
			SetInicializable();
		}

		public void Init(IEstimulablePorToques target)
		{
			AddToToques(target);
			if (base.initPendiente)
			{
				Initialize();
			}
			if (customUpdatedConfig.manualStart)
			{
				ManualStart();
			}
		}

		public void Init(IReadOnlyList<IEstimulablePorToques> targets)
		{
			for (int i = 0; i < targets.Count; i++)
			{
				IEstimulablePorToques estimulable = targets[i];
				AddToToques(estimulable);
			}
			if (base.initPendiente)
			{
				Initialize();
			}
			if (customUpdatedConfig.manualStart)
			{
				ManualStart();
			}
		}

		private void AddToToques(IEstimulablePorToques estimulable)
		{
			if (estimulable == null)
			{
				return;
			}
			m_Estimulables.Add(estimulable);
			if (Application.isEditor)
			{
				if (m_EstimulablesDebug == null)
				{
					m_EstimulablesDebug = new List<UnityEngine.Object>();
				}
				m_EstimulablesDebug.Add(estimulable as UnityEngine.Object);
			}
		}

		private void Subs(object sender)
		{
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		private void TouchedBy_updated(EstimuledBy obj)
		{
			IReadOnlyList<ICharacterUnico> characteres = Singleton<CharacteresActivos>.instance.characteres;
			for (int i = 0; i < characteres.Count; i++)
			{
				ICharacterUnico characterUnico = characteres[i];
				RegistrarToques(characterUnico, obj);
			}
		}

		private void RegistrarToques(ICharacterUnico by, EstimuledBy obj)
		{
			try
			{
				if (by != null && ((obj is ITouchedByCharacter touchedByCharacter && touchedByCharacter.ContieneEstimulosDeCharacter(by, m_TEMP)) || obj.ContieneEstimulosV3(by, m_TEMP)))
				{
					for (int i = 0; i < m_TEMP.Count; i++)
					{
						RegistrarToque(by, m_TEMP[i]);
					}
				}
			}
			finally
			{
				m_TEMP.Clear();
			}
		}

		private void RegistrarToque(ICharacterUnico by, EstimuloTactil estimulo)
		{
			if (estimulo == null)
			{
				return;
			}
			Transform transformEstimulante = estimulo.transformEstimulante;
			Rigidbody componentInParent = transformEstimulante.GetComponentInParent<Rigidbody>();
			Component component;
			if (componentInParent != null)
			{
				component = componentInParent;
			}
			else
			{
				Collider componentInParent2 = transformEstimulante.GetComponentInParent<Collider>();
				if (componentInParent2 == null)
				{
					return;
				}
				component = componentInParent2;
			}
			SonidoProductor sonidoProductor = component?.GetComponent<SonidoProductor>();
			if (sonidoProductor == null)
			{
				return;
			}
			HistorialResultado historialResultado = m_historialDeSonidoProductor.AddAndObtainHistorialDeItem(sonidoProductor);
			SonidoMods mods = SonidoMods.@default;
			if (EstaFueraDeRangosDeVelocidad(estimulo.velocidadRelativaEmuladaMaxima) || EstaCoolDown() || EstaObjetoCoolDown(sonidoProductor) || EstaFueraDeCompatibilidad(sonidoProductor))
			{
				return;
			}
			switch (historialResultado)
			{
			case HistorialResultado.exit:
				return;
			default:
			{
				if (toquesConfig.reproducirSoloEnterToques || estimulo.velocidadRelativaEmuladaMaxima < toquesConfig.minVelocidadParaReproducirNoEnterToques)
				{
					return;
				}
				Vector3 to = estimulo.posicionGlobalDelEstimulo - estimulo.transformEstimulante.position;
				float num = Vector3.Angle(estimulo.velocidadRelativaEmulada, to);
				if (num > toquesConfig.maxAngleParaReproducirNoEnterToques)
				{
					return;
				}
				float num2 = Mathf.InverseLerp(toquesConfig.maxAngleParaReproducirNoEnterToques, 0f, num).OutPow(2f);
				_ = toquesConfig.debugDrawMaxAngle;
				mods.pitch *= toquesConfig.pitchModOnNoEnterToques;
				mods.volumen *= toquesConfig.volModOnNoEnterToques * num2;
				break;
			}
			case HistorialResultado.enter:
				break;
			}
			AbortarArg abortarArg = default(AbortarArg);
			this.registrandoToque?.Invoke(estimulo, sonidoProductor, ref mods, ref abortarArg, this);
			object extraData = ObtenerExtraData(by, estimulo, sonidoProductor);
			if (!abortarArg.abortado)
			{
				if (debugDrawToques)
				{
					Debug.Log(estimulo.estimulado.name + " " + estimulo.estimulante.name, this);
				}
				RegistrarPedido(sonidoProductor, estimulo.posicionGlobalDelEstimulo, estimulo.velocidadRelativaEmuladaMaxima, mods, extraData);
			}
		}

		protected override object ResolverConflictoDeExtraData(object old, object @new)
		{
			if (old != null || @new != null)
			{
				throw new NotImplementedException();
			}
			return null;
		}

		protected virtual object ObtenerExtraData(ICharacterUnico by, EstimuloTactil estimulo, SonidoProductor productor)
		{
			return null;
		}

		public override void OnUpdateEvent1()
		{
			for (int i = 0; i < m_Estimulables.Count; i++)
			{
				EstimuledBy estimuledBy = m_Estimulables[i]?.touchedBy;
				if (estimuledBy != null)
				{
					TouchedBy_updated(estimuledBy);
				}
			}
		}

		public override void OnUpdateEvent2()
		{
			AfterRegistro();
			m_historialDeSonidoProductor.FinalizarEstado();
			ActualizarSlots(force: false);
		}
	}
}
