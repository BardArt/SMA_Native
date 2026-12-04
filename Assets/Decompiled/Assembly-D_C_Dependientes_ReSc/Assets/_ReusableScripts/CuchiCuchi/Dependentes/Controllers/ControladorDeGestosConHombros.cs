using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.BeachGirl.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public sealed class ControladorDeGestosConHombros : ControllerColaDePrioridadBase<ControladorDeGestosConHombros.Stado, ControladorDeGestosConHombros.Orden, ControladorDeGestosConHombros.Colas, ControladorDeGestosConHombros, int>, IControladorDeGestosConHombros
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			private const int maxFramesToWaitToEnd = 600;

			private int m_currentFramesToWaitToEnd;

			private AnimationCurve m_xL;

			private float m_amplitudXL;

			private AnimationCurve m_yL;

			private float m_amplitudYL;

			private AnimationCurve m_zL;

			private float m_amplitudZL;

			private AnimationCurve m_xR;

			private float m_amplitudXR;

			private AnimationCurve m_yR;

			private float m_amplitudYR;

			private AnimationCurve m_zR;

			private float m_amplitudZR;

			private int m_loops;

			private float m_middleTimeCicloMod;

			private float m_duracionPorCiclo;

			private bool m_pauseAtMiddle;

			private Vector3 m_lastTargetL;

			private Vector3 m_lastTargetR;

			public Orden(AnimationCurve xL, float amplitudXL, AnimationCurve yL, float amplitudYL, AnimationCurve zL, float amplitudZL, AnimationCurve xR, float amplitudXR, AnimationCurve yR, float amplitudYR, AnimationCurve zR, float amplitudZR, int loops, float duracionPorCiclo, float duracionTotal, float middleTimeCicloMod, int tipoId, int prioridad, ControllerPrioridadConfig priConfig)
				: base(tipoId, prioridad, duracionTotal * (float)loops + 0.01f, priConfig, duracionEsFixed: false)
			{
				amplitudXL = Mathf.Clamp(amplitudXL, -180f, 180f);
				amplitudYL = Mathf.Clamp(amplitudYL, -180f, 180f);
				amplitudZL = Mathf.Clamp(amplitudZL, -180f, 180f);
				amplitudXR = Mathf.Clamp(amplitudXR, -180f, 180f);
				amplitudYR = Mathf.Clamp(amplitudYR, -180f, 180f);
				amplitudZR = Mathf.Clamp(amplitudZR, -180f, 180f);
				m_xL = xL;
				m_amplitudXL = amplitudXL;
				m_yL = yL;
				m_amplitudYL = amplitudYL;
				m_zL = zL;
				m_amplitudZL = amplitudZL;
				m_xR = xR;
				m_amplitudXR = amplitudXR;
				m_yR = yR;
				m_amplitudYR = amplitudYR;
				m_zR = zR;
				m_amplitudZR = amplitudZR;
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

			protected override void OnStart(ControladorDeGestosConHombros dataUpdate)
			{
				m_currentFramesToWaitToEnd = 0;
			}

			protected override bool UpdateOrden(ControladorDeGestosConHombros dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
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
				if (esPrimerUpdate || dataUpdate.m_shoulderRotatorMainChanged)
				{
					SmoothReset(dataUpdate.m_off);
				}
				UpdateHombro(t, dataUpdate.m_main.lEffector, dataUpdate.m_main.fullBodyBipedIK.solver.IKPositionWeight, m_xL, m_amplitudXL, m_yL, m_amplitudYL, m_zL, m_amplitudZL, -20f, 20f, -20f, 15f, -35f, 10f, ref m_lastTargetL);
				UpdateHombro(t, dataUpdate.m_main.rEffector, dataUpdate.m_main.fullBodyBipedIK.solver.IKPositionWeight, m_xR, m_amplitudXR, m_yR, m_amplitudYR, m_zR, m_amplitudZR, -20f, 20f, -15f, 20f, -10f, 35f, ref m_lastTargetR);
				return true;
			}

			private void UpdateHombro(float modDeCiclo, ShoulderRotatorV2.HombroIKEffector effector, float w, AnimationCurve x, float amplitudX, AnimationCurve y, float amplitudY, AnimationCurve z, float amplitudZ, float maxAngleNegativoX, float maxAnglePositivoX, float maxAngleNegativoY, float maxAnglePositivoY, float maxAngleNegativoZ, float maxAnglePositivoZ, ref Vector3 lastTarget)
			{
				float num = 0f;
				float num2 = 0f;
				float num3 = 0f;
				Vector3 currentAnglesFromRoot = effector.currentAnglesFromRoot;
				num = GetAngle(x, amplitudX * w, modDeCiclo, maxAngleNegativoX, maxAnglePositivoX, currentAnglesFromRoot.x);
				num2 = GetAngle(y, amplitudY * w, modDeCiclo, maxAngleNegativoY, maxAnglePositivoY, currentAnglesFromRoot.y);
				num3 = GetAngle(z, amplitudZ * w, modDeCiclo, maxAngleNegativoZ, maxAnglePositivoZ, currentAnglesFromRoot.z);
				lastTarget = new Vector3(num, num2, num3);
				if (effector.resetOffsetRotation)
				{
					effector.offsetRotation += lastTarget;
				}
				else
				{
					effector.offsetRotation = lastTarget;
				}
			}

			private float GetAngle(AnimationCurve curva, float amplitud, float modDeCiclo, float maxAngleNegativo, float maxAnglePositivo, float currentAngle)
			{
				if (curva == null || curva.length == 0)
				{
					return 0f;
				}
				float num = curva.Evaluate(modDeCiclo);
				num *= amplitud;
				if (currentAngle + num < maxAngleNegativo)
				{
					float num2 = maxAngleNegativo - currentAngle;
					if (currentAngle < maxAngleNegativo)
					{
						num2 = 0f;
					}
					if (num < num2)
					{
						num = Mathf.Lerp(num, num2, 0.9f);
					}
				}
				if (currentAngle + num > maxAnglePositivo)
				{
					float num3 = maxAnglePositivo - currentAngle;
					if (currentAngle > maxAnglePositivo)
					{
						num3 = 0f;
					}
					if (num > num3)
					{
						num = Mathf.Lerp(num, num3, 0.9f);
					}
				}
				return num;
			}

			protected override void OnDetenidaPorUsuario(ControladorDeGestosConHombros dataUpdate)
			{
			}

			protected override bool OnTerminando(ControladorDeGestosConHombros dataUpdate, bool primerUpdate, Orden esperandoDetencion)
			{
				bool flag = true;
				for (int i = 0; i < dataUpdate.m_shoulderEffectors.Length; i++)
				{
					ShoulderRotatorV2 shoulderRotatorV = dataUpdate.m_shoulderEffectors[i];
					if (primerUpdate)
					{
						SmoothReset(shoulderRotatorV);
					}
					flag = flag && ExtendedMonoBehaviour.AlmostEqual(Vector3.zero, shoulderRotatorV.rEffector.currentSmoothOffsetRotation, 0.01f) && ExtendedMonoBehaviour.AlmostEqual(Vector3.zero, shoulderRotatorV.lEffector.currentSmoothOffsetRotation, 0.01f);
				}
				m_currentFramesToWaitToEnd++;
				return m_currentFramesToWaitToEnd >= 600 || flag;
			}

			private void SmoothReset(ShoulderRotatorV2 m_shoulderEffector)
			{
				if (m_shoulderEffector.rEffector.resetOffsetRotation)
				{
					m_shoulderEffector.rEffector.offsetRotation += m_lastTargetR;
				}
				else
				{
					m_shoulderEffector.rEffector.offsetRotation = m_lastTargetR;
				}
				if (m_shoulderEffector.lEffector.resetOffsetRotation)
				{
					m_shoulderEffector.lEffector.offsetRotation += m_lastTargetL;
				}
				else
				{
					m_shoulderEffector.lEffector.offsetRotation = m_lastTargetL;
				}
				m_shoulderEffector.rEffector.ForceSmooth();
				m_shoulderEffector.lEffector.ForceSmooth();
			}

			protected override void OnTerminada(ControladorDeGestosConHombros dataUpdate, bool abruptamente)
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

		private ShoulderRotatorV2[] m_shoulderEffectors;

		[SerializeField]
		[ReadOnlyUI]
		private ShoulderRotatorV2 m_main;

		[SerializeField]
		[ReadOnlyUI]
		private ShoulderRotatorV2 m_off;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_shoulderRotatorMainChanged;

		private IIKUpdater m_IKUpdater;

		private int m_lastFrame;

		[Header("***Debbuging")]
		[SerializeField]
		private TipoDeGestoDeHombro m_DebugearTipo;

		[SerializeField]
		private float m_amplitudMod = 1f;

		[SerializeField]
		private float m_duracionMod = 1f;

		protected override int cantidadDeEstados => 1;

		public override int cantidadMaximaEnCola => 3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IKUpdater = this.GetComponentEnRoot<IIKUpdater>();
			IReadOnlyList<Component> readOnlyList = m_IKUpdater?.SortedIKsDeLayer(0);
			if (readOnlyList == null)
			{
				throw new ArgumentNullException("userIK", "userIK null reference.");
			}
			m_shoulderEffectors = readOnlyList.Select((Component ik) => ik.GetComponent<ShoulderRotatorV2>()).ToArray();
			if (m_shoulderEffectors == null)
			{
				throw new ArgumentNullException("m_shoulderEffector", "m_shoulderEffector null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			for (int i = 0; i < m_shoulderEffectors.Length; i++)
			{
				m_shoulderEffectors[i].updating += M_shoulderEffector_updating;
			}
			m_IKUpdater.onAllIKsUpdating += M_IKUpdater_onAllIKsUpdating;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			for (int i = 0; i < m_shoulderEffectors.Length; i++)
			{
				m_shoulderEffectors[i].updating -= M_shoulderEffector_updating;
			}
			if (m_IKUpdater != null)
			{
				m_IKUpdater.onAllIKsUpdating -= M_IKUpdater_onAllIKsUpdating;
			}
		}

		private void GetRotators(out ShoulderRotatorV2 main, out ShoulderRotatorV2 off)
		{
			IReadOnlyList<Component> readOnlyList = m_IKUpdater.SortedIKsDeLayer(0);
			if (readOnlyList[0] == m_shoulderEffectors[0].fullBodyBipedIK)
			{
				main = m_shoulderEffectors[0];
				off = m_shoulderEffectors[1];
				return;
			}
			if (readOnlyList[0] == m_shoulderEffectors[1].fullBodyBipedIK)
			{
				main = m_shoulderEffectors[1];
				off = m_shoulderEffectors[0];
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		private void M_IKUpdater_onAllIKsUpdating(IIKUpdater obj)
		{
			GetRotators(out var main, out var off);
			m_shoulderRotatorMainChanged = main != m_main;
			m_main = main;
			m_off = off;
		}

		private void M_shoulderEffector_updating(ShoulderRotatorV2 obj)
		{
			if (obj == m_main)
			{
				ActualizarControlladorManualmente(isFixedStep: false);
			}
		}

		public bool GestuarConPausa(TipoDeGestoDeHombro tipo, float amplitudMod, float duracion, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			CurvasDeGestosConHombros.ConfigDeTipo configDeTipo = Singleton<CurvasDeGestosConHombros>.instance.ObtenerDatosDeTipo(tipo);
			if (configDeTipo == null)
			{
				return false;
			}
			float num = configDeTipo.x.l.amplitudEnGrados;
			float num2 = configDeTipo.y.l.amplitudEnGrados;
			float num3 = configDeTipo.z.l.amplitudEnGrados;
			float num4 = configDeTipo.x.r.amplitudEnGrados;
			float num5 = configDeTipo.y.r.amplitudEnGrados;
			float num6 = configDeTipo.z.r.amplitudEnGrados;
			if (configDeTipo.x.puedeInvertirseAmplitud && 0.333f.ProcMod())
			{
				num *= -1f;
				num4 *= -1f;
			}
			if (configDeTipo.y.puedeInvertirseAmplitud && 0.333f.ProcMod())
			{
				num2 *= -1f;
				num5 *= -1f;
			}
			if (configDeTipo.z.puedeInvertirseAmplitud && 0.333f.ProcMod())
			{
				num3 *= -1f;
				num6 *= -1f;
			}
			num *= amplitudMod;
			num2 *= amplitudMod;
			num3 *= amplitudMod;
			num4 *= amplitudMod;
			num5 *= amplitudMod;
			num6 *= amplitudMod;
			AnimationCurve curva = configDeTipo.x.l.curva;
			AnimationCurve curva2 = configDeTipo.y.l.curva;
			AnimationCurve curva3 = configDeTipo.z.l.curva;
			AnimationCurve curva4 = configDeTipo.x.r.curva;
			AnimationCurve curva5 = configDeTipo.y.r.curva;
			AnimationCurve curva6 = configDeTipo.z.r.curva;
			if (configDeTipo.x.puedeInvertirseLados && 0.333f.ProcMod())
			{
				curva = configDeTipo.x.r.curva;
				curva4 = configDeTipo.x.l.curva;
				float num7 = num4;
				num4 = num;
				num = num7;
			}
			if (configDeTipo.y.puedeInvertirseLados && 0.333f.ProcMod())
			{
				curva2 = configDeTipo.y.r.curva;
				curva5 = configDeTipo.y.l.curva;
				float num8 = num5;
				num5 = num2;
				num2 = num8;
			}
			if (configDeTipo.z.puedeInvertirseLados && 0.333f.ProcMod())
			{
				curva3 = configDeTipo.z.r.curva;
				curva6 = configDeTipo.z.l.curva;
				float num9 = num6;
				num6 = num3;
				num3 = num9;
			}
			num = (configDeTipo.x.l.mirror ? (0f - num) : num);
			num2 = (configDeTipo.y.l.mirror ? (0f - num2) : num2);
			num3 = (configDeTipo.z.l.mirror ? (0f - num3) : num3);
			num4 = (configDeTipo.x.r.mirror ? (0f - num4) : num4);
			num5 = (configDeTipo.y.r.mirror ? (0f - num5) : num5);
			num6 = (configDeTipo.z.r.mirror ? (0f - num6) : num6);
			return Gestuar(curva, num, curva2, num2, curva3, num3, curva4, num4, curva5, num5, curva6, num6, configDeTipo.loops, configDeTipo.duracionPorCiclo, duracion, configDeTipo.middleToPause, 0, priConfig, puedePonerEnCola);
		}

		public bool GestuarOverridingDuracion(TipoDeGestoDeHombro tipo, float amplitudMod, float duracion, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			CurvasDeGestosConHombros.ConfigDeTipo configDeTipo = Singleton<CurvasDeGestosConHombros>.instance.ObtenerDatosDeTipo(tipo);
			if (configDeTipo == null)
			{
				return false;
			}
			float num = configDeTipo.x.l.amplitudEnGrados;
			float num2 = configDeTipo.y.l.amplitudEnGrados;
			float num3 = configDeTipo.z.l.amplitudEnGrados;
			float num4 = configDeTipo.x.r.amplitudEnGrados;
			float num5 = configDeTipo.y.r.amplitudEnGrados;
			float num6 = configDeTipo.z.r.amplitudEnGrados;
			if (configDeTipo.x.puedeInvertirseAmplitud && 0.333f.ProcMod())
			{
				num *= -1f;
				num4 *= -1f;
			}
			if (configDeTipo.y.puedeInvertirseAmplitud && 0.333f.ProcMod())
			{
				num2 *= -1f;
				num5 *= -1f;
			}
			if (configDeTipo.z.puedeInvertirseAmplitud && 0.333f.ProcMod())
			{
				num3 *= -1f;
				num6 *= -1f;
			}
			num *= amplitudMod;
			num2 *= amplitudMod;
			num3 *= amplitudMod;
			num4 *= amplitudMod;
			num5 *= amplitudMod;
			num6 *= amplitudMod;
			AnimationCurve curva = configDeTipo.x.l.curva;
			AnimationCurve curva2 = configDeTipo.y.l.curva;
			AnimationCurve curva3 = configDeTipo.z.l.curva;
			AnimationCurve curva4 = configDeTipo.x.r.curva;
			AnimationCurve curva5 = configDeTipo.y.r.curva;
			AnimationCurve curva6 = configDeTipo.z.r.curva;
			if (configDeTipo.x.puedeInvertirseLados && 0.333f.ProcMod())
			{
				curva = configDeTipo.x.r.curva;
				curva4 = configDeTipo.x.l.curva;
				float num7 = num4;
				num4 = num;
				num = num7;
			}
			if (configDeTipo.y.puedeInvertirseLados && 0.333f.ProcMod())
			{
				curva2 = configDeTipo.y.r.curva;
				curva5 = configDeTipo.y.l.curva;
				float num8 = num5;
				num5 = num2;
				num2 = num8;
			}
			if (configDeTipo.z.puedeInvertirseLados && 0.333f.ProcMod())
			{
				curva3 = configDeTipo.z.r.curva;
				curva6 = configDeTipo.z.l.curva;
				float num9 = num6;
				num6 = num3;
				num3 = num9;
			}
			num = (configDeTipo.x.l.mirror ? (0f - num) : num);
			num2 = (configDeTipo.y.l.mirror ? (0f - num2) : num2);
			num3 = (configDeTipo.z.l.mirror ? (0f - num3) : num3);
			num4 = (configDeTipo.x.r.mirror ? (0f - num4) : num4);
			num5 = (configDeTipo.y.r.mirror ? (0f - num5) : num5);
			num6 = (configDeTipo.z.r.mirror ? (0f - num6) : num6);
			return Gestuar(curva, num, curva2, num2, curva3, num3, curva4, num4, curva5, num5, curva6, num6, configDeTipo.loops, duracion, duracion, configDeTipo.middleToPause, 0, priConfig, puedePonerEnCola);
		}

		public bool Gestuar(TipoDeGestoDeHombro tipo, float amplitudMod, float duracionMod, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			CurvasDeGestosConHombros.ConfigDeTipo configDeTipo = Singleton<CurvasDeGestosConHombros>.instance.ObtenerDatosDeTipo(tipo);
			if (configDeTipo == null)
			{
				return false;
			}
			return GestuarOverridingDuracion(tipo, amplitudMod, configDeTipo.duracionPorCiclo * duracionMod, priConfig, puedePonerEnCola);
		}

		public bool Gestuar(TipoDeGestoDeHombro tipo, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			CurvasDeGestosConHombros.ConfigDeTipo configDeTipo = Singleton<CurvasDeGestosConHombros>.instance.ObtenerDatosDeTipo(tipo);
			if (configDeTipo == null)
			{
				return false;
			}
			float num = configDeTipo.x.l.amplitudEnGrados;
			float num2 = configDeTipo.y.l.amplitudEnGrados;
			float num3 = configDeTipo.z.l.amplitudEnGrados;
			float num4 = configDeTipo.x.r.amplitudEnGrados;
			float num5 = configDeTipo.y.r.amplitudEnGrados;
			float num6 = configDeTipo.z.r.amplitudEnGrados;
			if (configDeTipo.x.puedeInvertirseAmplitud && 0.333f.ProcMod())
			{
				num *= -1f;
				num4 *= -1f;
			}
			if (configDeTipo.y.puedeInvertirseAmplitud && 0.333f.ProcMod())
			{
				num2 *= -1f;
				num5 *= -1f;
			}
			if (configDeTipo.z.puedeInvertirseAmplitud && 0.333f.ProcMod())
			{
				num3 *= -1f;
				num6 *= -1f;
			}
			AnimationCurve curva = configDeTipo.x.l.curva;
			AnimationCurve curva2 = configDeTipo.y.l.curva;
			AnimationCurve curva3 = configDeTipo.z.l.curva;
			AnimationCurve curva4 = configDeTipo.x.r.curva;
			AnimationCurve curva5 = configDeTipo.y.r.curva;
			AnimationCurve curva6 = configDeTipo.z.r.curva;
			if (configDeTipo.x.puedeInvertirseLados && 0.333f.ProcMod())
			{
				curva = configDeTipo.x.r.curva;
				curva4 = configDeTipo.x.l.curva;
				float num7 = num4;
				num4 = num;
				num = num7;
			}
			if (configDeTipo.y.puedeInvertirseLados && 0.333f.ProcMod())
			{
				curva2 = configDeTipo.y.r.curva;
				curva5 = configDeTipo.y.l.curva;
				float num8 = num5;
				num5 = num2;
				num2 = num8;
			}
			if (configDeTipo.z.puedeInvertirseLados && 0.333f.ProcMod())
			{
				curva3 = configDeTipo.z.r.curva;
				curva6 = configDeTipo.z.l.curva;
				float num9 = num6;
				num6 = num3;
				num3 = num9;
			}
			num = (configDeTipo.x.l.mirror ? (0f - num) : num);
			num2 = (configDeTipo.y.l.mirror ? (0f - num2) : num2);
			num3 = (configDeTipo.z.l.mirror ? (0f - num3) : num3);
			num4 = (configDeTipo.x.r.mirror ? (0f - num4) : num4);
			num5 = (configDeTipo.y.r.mirror ? (0f - num5) : num5);
			num6 = (configDeTipo.z.r.mirror ? (0f - num6) : num6);
			return Gestuar(curva, num, curva2, num2, curva3, num3, curva4, num4, curva5, num5, curva6, num6, configDeTipo.loops, configDeTipo.duracionPorCiclo, configDeTipo.duracionPorCiclo, configDeTipo.middleToPause, 0, priConfig, puedePonerEnCola);
		}

		public bool Gestuar(AnimationCurve xL, float amplitudXL, AnimationCurve yL, float amplitudYL, AnimationCurve zL, float amplitudZL, AnimationCurve xR, float amplitudXR, AnimationCurve yR, float amplitudYR, AnimationCurve zR, float amplitudZR, int loops, float duracionPorCiclo, float duracionTotal, float middleTimeCicloMod, int tipoId, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			if (!xL.ContieneData() && !yL.ContieneData() && !zL.ContieneData() && !xR.ContieneData() && !yR.ContieneData() && !zR.ContieneData())
			{
				return false;
			}
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, tipoId, 0, priConfig, out var _, ref puedePonerEnCola))
			{
				return false;
			}
			loops = Mathf.Clamp(loops, 1, int.MaxValue);
			duracionPorCiclo = Mathf.Clamp(duracionPorCiclo, 0.001f, 1200f);
			Orden o = new Orden(xL, amplitudXL, yL, amplitudYL, zL, amplitudZL, xR, amplitudXR, yR, amplitudYR, zR, amplitudZR, loops, duracionPorCiclo, duracionTotal, middleTimeCicloMod, tipoId, 0, priConfig);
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

		protected override ControladorDeGestosConHombros ObtenerUpdateData()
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
