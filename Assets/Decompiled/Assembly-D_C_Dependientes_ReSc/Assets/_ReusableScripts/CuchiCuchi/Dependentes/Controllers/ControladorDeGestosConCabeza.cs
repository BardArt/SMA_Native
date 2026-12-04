using System;
using Assets.Base.BeachGirl.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public sealed class ControladorDeGestosConCabeza : ControllerColaDePrioridadBase<ControladorDeGestosConCabeza.Stado, ControladorDeGestosConCabeza.Orden, ControladorDeGestosConCabeza.Colas, ControladorDeGestosConCabeza, int>, IControladorDeGestosConCabeza
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			private const int maxFramesToWaitToEnd = 600;

			private int m_currentFramesToWaitToEnd;

			private AnimationCurve m_x;

			private float m_amplitudX;

			private AnimationCurve m_y;

			private float m_amplitudY;

			private AnimationCurve m_z;

			private float m_amplitudZ;

			private int m_loops;

			private float m_middleTimeCicloMod;

			private float m_duracionPorCiclo;

			private bool m_pauseAtMiddle;

			private Vector3 m_lastTarget;

			public Orden(AnimationCurve x, float amplitudX, AnimationCurve y, float amplitudY, AnimationCurve z, float amplitudZ, int loops, float duracionPorCiclo, float duracionTotal, float middleTimeCicloMod, int tipoId, int prioridad, ControllerPrioridadConfig priConfig)
				: base(tipoId, prioridad, duracionTotal * (float)loops, priConfig, duracionEsFixed: false)
			{
				amplitudX = Mathf.Clamp(amplitudX, -180f, 180f);
				amplitudY = Mathf.Clamp(amplitudY, -180f, 180f);
				amplitudZ = Mathf.Clamp(amplitudZ, -180f, 180f);
				m_x = x;
				m_amplitudX = amplitudX;
				m_y = y;
				m_amplitudY = amplitudY;
				m_z = z;
				m_amplitudZ = amplitudZ;
				m_loops = loops;
				m_duracionPorCiclo = duracionPorCiclo;
				m_middleTimeCicloMod = middleTimeCicloMod;
				if (m_loops == 1 && duracionTotal > duracionPorCiclo)
				{
					m_pauseAtMiddle = true;
					return;
				}
				m_pauseAtMiddle = false;
				m_duracionPorCiclo = duracionTotal;
			}

			protected override void OnStart(ControladorDeGestosConCabeza dataUpdate)
			{
				m_currentFramesToWaitToEnd = 0;
			}

			protected override bool UpdateOrden(ControladorDeGestosConCabeza dataUpdate, bool esPrimerUpdate)
			{
				if (Termino() || dataUpdate.m_userHeadEffector == null)
				{
					return false;
				}
				float num = base.currentTime;
				float t;
				if (m_pauseAtMiddle)
				{
					float num2 = m_duracionPorCiclo * m_middleTimeCicloMod;
					float num3 = m_duracionPorCiclo * (1f - m_middleTimeCicloMod);
					if (num < num2)
					{
						t = Mathf.InverseLerp(0f, num2, num);
						t = Mathf.Lerp(0f, m_middleTimeCicloMod, t);
					}
					else if (num > base.duracion - num3)
					{
						t = Mathf.InverseLerp(base.duracion - num3, base.duracion, num);
						t = Mathf.Lerp(m_middleTimeCicloMod, 1f, t);
					}
					else
					{
						t = m_middleTimeCicloMod;
					}
				}
				else
				{
					float value = num % m_duracionPorCiclo;
					t = Mathf.InverseLerp(0f, m_duracionPorCiclo, value);
				}
				float num4 = 0f;
				float num5 = 0f;
				float num6 = 0f;
				Vector3 currentAnglesFromRoot = dataUpdate.m_userHeadEffector.head.currentAnglesFromRoot;
				num4 = GetAngle(m_x, m_amplitudX, t, 85f, currentAnglesFromRoot.x);
				num5 = GetAngle(m_y, m_amplitudY, t, 75f, currentAnglesFromRoot.y);
				num6 = GetAngle(m_z, m_amplitudZ, t, 65f, currentAnglesFromRoot.z);
				m_lastTarget = new Vector3(num4, num5, num6);
				if (dataUpdate.m_userHeadEffector.head.resetOffsetRotation)
				{
					dataUpdate.m_userHeadEffector.head.offsetRotation += m_lastTarget;
				}
				else
				{
					dataUpdate.m_userHeadEffector.head.offsetRotation = m_lastTarget;
				}
				return true;
			}

			private float GetAngle(AnimationCurve curva, float amplitud, float modDeCiclo, float maxAngle, float currentAngle)
			{
				if (curva == null || curva.length == 0)
				{
					return 0f;
				}
				currentAngle = Mathf.Abs(currentAngle);
				float num = curva.Evaluate(modDeCiclo);
				num *= amplitud;
				float num2 = ((num < 0f) ? (-1f) : 1f);
				num = Mathf.Abs(num);
				if (currentAngle + num > maxAngle)
				{
					float num3 = maxAngle - currentAngle;
					num3 = ((num3 < 0f) ? 0f : num3);
					num = Mathf.Lerp(num, num3, 0.9f);
				}
				return num * num2;
			}

			protected override void OnDetenidaPorUsuario(ControladorDeGestosConCabeza dataUpdate)
			{
			}

			protected override bool OnTerminando(ControladorDeGestosConCabeza dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (primerUpdate)
				{
					if (dataUpdate.m_userHeadEffector.head.resetOffsetRotation)
					{
						dataUpdate.m_userHeadEffector.head.offsetRotation += m_lastTarget;
					}
					else
					{
						dataUpdate.m_userHeadEffector.head.offsetRotation = m_lastTarget;
					}
					dataUpdate.m_userHeadEffector.head.ForceSmooth();
				}
				m_currentFramesToWaitToEnd++;
				if (m_currentFramesToWaitToEnd < 600)
				{
					return ExtendedMonoBehaviour.AlmostEqual(Vector3.zero, dataUpdate.m_userHeadEffector.head.currentSmoothOffsetRotation, 0.01f);
				}
				return true;
			}

			protected override void OnTerminada(ControladorDeGestosConCabeza dataUpdate, bool abruptamente)
			{
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		public const float probToInvert = 0.333f;

		private HeadChainEffectorTValle m_userHeadEffector;

		[Header("***Debbuging")]
		[SerializeField]
		private TipoDeGestoDeCabeza m_DebugearTipo;

		[SerializeField]
		private float m_amplitudMod = 1f;

		[SerializeField]
		private float m_duracionMod = 1f;

		protected override int cantidadDeEstados => 1;

		public override int cantidadMaximaEnCola => 3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			FullBodyBipedIK fullBodyBipedIK = this.GetComponentEnRoot<IUserFullBodyBipedIK>()?.IK;
			if (fullBodyBipedIK == null)
			{
				throw new ArgumentNullException("userIK", "userIK null reference.");
			}
			m_userHeadEffector = fullBodyBipedIK.GetComponent<HeadChainEffectorTValle>();
			if (m_userHeadEffector == null)
			{
				throw new ArgumentNullException("m_userHeadEffector", "m_userHeadEffector null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_userHeadEffector.updating += M_userHeadEffector_updating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_userHeadEffector.updating -= M_userHeadEffector_updating;
		}

		private void M_userHeadEffector_updating(HeadChainEffectorTValle obj)
		{
			ActualizarControlladorManualmente(isFixedStep: false);
		}

		public bool GestuarConPausa(TipoDeGestoDeCabeza tipo, float amplitudMod, float duracion, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			CurvasDeGestosConCabeza.ConfigDeTipo configDeTipo = Singleton<CurvasDeGestosConCabeza>.instance.ObtenerDatosDeTipo(tipo);
			if (configDeTipo == null)
			{
				return false;
			}
			if (configDeTipo.loops != 1)
			{
				Debug.LogError("Pause is Not Comptible with many loops");
			}
			float num = ((configDeTipo.x.puedeInvertirse && 0.333f.ProcMod()) ? (0f - configDeTipo.x.amplitudEnGrados) : configDeTipo.x.amplitudEnGrados);
			float num2 = ((configDeTipo.y.puedeInvertirse && 0.333f.ProcMod()) ? (0f - configDeTipo.y.amplitudEnGrados) : configDeTipo.y.amplitudEnGrados);
			float num3 = ((configDeTipo.z.puedeInvertirse && 0.333f.ProcMod()) ? (0f - configDeTipo.z.amplitudEnGrados) : configDeTipo.z.amplitudEnGrados);
			num *= amplitudMod;
			num2 *= amplitudMod;
			num3 *= amplitudMod;
			return Gestuar(configDeTipo.x.curva, num, configDeTipo.y.curva, num2, configDeTipo.z.curva, num3, configDeTipo.loops, configDeTipo.duracionPorCiclo, duracion, configDeTipo.middleToPause, 0, priConfig, puedePonerEnCola);
		}

		public bool GestuarOverridingDuracion(TipoDeGestoDeCabeza tipo, float amplitudMod, float duracion, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			CurvasDeGestosConCabeza.ConfigDeTipo configDeTipo = Singleton<CurvasDeGestosConCabeza>.instance.ObtenerDatosDeTipo(tipo);
			if (configDeTipo == null)
			{
				return false;
			}
			float num = ((configDeTipo.x.puedeInvertirse && 0.333f.ProcMod()) ? (0f - configDeTipo.x.amplitudEnGrados) : configDeTipo.x.amplitudEnGrados);
			float num2 = ((configDeTipo.y.puedeInvertirse && 0.333f.ProcMod()) ? (0f - configDeTipo.y.amplitudEnGrados) : configDeTipo.y.amplitudEnGrados);
			float num3 = ((configDeTipo.z.puedeInvertirse && 0.333f.ProcMod()) ? (0f - configDeTipo.z.amplitudEnGrados) : configDeTipo.z.amplitudEnGrados);
			num *= amplitudMod;
			num2 *= amplitudMod;
			num3 *= amplitudMod;
			return Gestuar(configDeTipo.x.curva, num, configDeTipo.y.curva, num2, configDeTipo.z.curva, num3, configDeTipo.loops, duracion, duracion, configDeTipo.middleToPause, 0, priConfig, puedePonerEnCola);
		}

		public bool Gestuar(TipoDeGestoDeCabeza tipo, float amplitudMod, float duracionMod, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			CurvasDeGestosConCabeza.ConfigDeTipo configDeTipo = Singleton<CurvasDeGestosConCabeza>.instance.ObtenerDatosDeTipo(tipo);
			if (configDeTipo == null)
			{
				return false;
			}
			return GestuarOverridingDuracion(tipo, amplitudMod, configDeTipo.duracionPorCiclo * duracionMod, priConfig, puedePonerEnCola);
		}

		public bool Gestuar(TipoDeGestoDeCabeza tipo, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			CurvasDeGestosConCabeza.ConfigDeTipo configDeTipo = Singleton<CurvasDeGestosConCabeza>.instance.ObtenerDatosDeTipo(tipo);
			if (configDeTipo == null)
			{
				return false;
			}
			float amplitudX = ((configDeTipo.x.puedeInvertirse && 0.333f.ProcMod()) ? (0f - configDeTipo.x.amplitudEnGrados) : configDeTipo.x.amplitudEnGrados);
			float amplitudY = ((configDeTipo.y.puedeInvertirse && 0.333f.ProcMod()) ? (0f - configDeTipo.y.amplitudEnGrados) : configDeTipo.y.amplitudEnGrados);
			float amplitudZ = ((configDeTipo.z.puedeInvertirse && 0.333f.ProcMod()) ? (0f - configDeTipo.z.amplitudEnGrados) : configDeTipo.z.amplitudEnGrados);
			return Gestuar(configDeTipo.x.curva, amplitudX, configDeTipo.y.curva, amplitudY, configDeTipo.z.curva, amplitudZ, configDeTipo.loops, configDeTipo.duracionPorCiclo, configDeTipo.duracionPorCiclo, configDeTipo.middleToPause, 0, priConfig, puedePonerEnCola);
		}

		public bool Gestuar(AnimationCurve x, float amplitudX, AnimationCurve y, float amplitudY, AnimationCurve z, float amplitudZ, int loops, float duracionPorCiclo, float duracionTotal, float middleTimeCicloMod, int tipoId, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			if (!x.ContieneData() && !y.ContieneData() && !z.ContieneData())
			{
				return false;
			}
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, tipoId, 0, priConfig, out var _, ref puedePonerEnCola))
			{
				return false;
			}
			loops = Mathf.Clamp(loops, 1, int.MaxValue);
			duracionPorCiclo = Mathf.Clamp(duracionPorCiclo, 0.001f, 1200f);
			Orden o = new Orden(x, amplitudX, y, amplitudY, z, amplitudZ, loops, duracionPorCiclo, duracionTotal, middleTimeCicloMod, tipoId, 0, priConfig);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		public override int ParseIndexToTipoId(int index)
		{
			return index;
		}

		public override int ParseTipoIdToindex(int tipoId)
		{
			return tipoId;
		}

		protected override ControladorDeGestosConCabeza ObtenerUpdateData()
		{
			return this;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Gestuar DebugearTipo"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Gestuar(m_DebugearTipo, m_amplitudMod, m_duracionMod, ControllerPrioridadConfig.interrumpir, puedePonerEnCola: false);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Gestuar Con Pausa DebugearTipo"
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			GestuarConPausa(m_DebugearTipo, m_amplitudMod, m_duracionMod, ControllerPrioridadConfig.interrumpir, puedePonerEnCola: false);
		}
	}
}
