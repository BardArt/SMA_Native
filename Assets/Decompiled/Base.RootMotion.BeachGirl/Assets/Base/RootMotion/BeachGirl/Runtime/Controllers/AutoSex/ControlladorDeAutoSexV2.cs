using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using RootMotion.Dynamics;
using TValleCustomClases;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex
{
	public sealed class ControlladorDeAutoSexV2 : ControllerColaDePrioridadBase<ControlladorDeAutoSexV2.Stado, ControlladorDeAutoSexV2.Orden, ControlladorDeAutoSexV2.Colas, ControlladorDeAutoSexV2, int>
	{
		[Serializable]
		public class Config
		{
			public float minPinOnHeadSex = 1f;

			public float minSpringOnHeadSex = 1f;

			public float minPinOnPelvisSex = 1f;

			public float minSpringOnPelvisSex = 1f;

			public float minTiempoParaDesplazarceDeInicioAfin = 0.075f;

			public float slowThresholdMin = 0.09f;

			public float slowThresholdMax = 0.4f;

			public AnimationCurve entrandoSlow = AnimationCurveTValle.EaseInOut(0f, 0.001f, 0.75f, 0.45f, 1f, 0.001f);

			public AnimationCurve saliendoSlow = AnimationCurveTValle.EaseInOut(0f, 0.001f, 0.75f, 0.3f, 1f, 0.001f);

			public AnimationCurve entrandoFast = AnimationCurveTValle.EaseInOut(0f, 0.75f, 0.25f, 1f, 1f, 0.5f);

			public AnimationCurve saliendoFast = AnimationCurveTValle.EaseInOut(0f, 0.5f, 0.5f, 1f, 1f, 0.75f);

			public float maxTiempoSinPenetracion = 3f;

			[NonSerialized]
			[Obsolete("se considera la velocidad min local por la scala, como la velocidad para estancarse", true)]
			public float velocidadAlaCualSeConsideraEstancado = 0.01f;

			public float maxTiempoEstancado = 0.666f;

			public float maxTiempoEstancadoCollision = 0.05f;

			[Range(0f, 1f)]
			public float minHoleMod = 0.05f;

			[Range(0f, 1f)]
			public float maxHoleMod = 0.95f;

			public float minMaxHoleLocal = 0.01f;

			[Range(0f, 1f)]
			public float minPenisModAtMinSpeed = 0.25f;

			[Range(0f, 1f)]
			public float minPenisModAtMaxSpeed = 0.55f;

			[Range(0f, 1f)]
			public float maxPenisMod = 0.9f;

			[Range(0f, 1f)]
			public float minFingerMod = 0.15f;

			[Range(0f, 1f)]
			public float maxFingerMod = 0.5f;

			public float minPenisLocalVelocity = 0.001f;

			public float maxPenisLocalVelocity = 0.7f;

			public float minFingerLocalVelocity = 0.0005f;

			public float maxFingerLocalVelocity = 0.05f;

			[Range(0f, 1f)]
			public float maxVelPorPerMod = 0.9f;

			[Range(0f, 1f)]
			public float minVelPorPerMod = 0.1f;

			[Range(0f, 1f)]
			public float minMaxVelPorPerMod = 0.2f;
		}

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			private delegate Vector3 MoveEffectorTowards(Vector3 target, float maxDistanceDelta);

			private delegate float MoveWeightTowards(float target, float maxDelta);

			[Serializable]
			public class CurrentRangos
			{
				public float minPeneProfundidad;

				public float maxPeneProfundidad;

				public float minHoleProfundidad;

				public float maxHoleProfundidad;

				public float minPersonalidadProfundidad;

				public float maxPersonalidadProfundidad;
			}

			public enum EstadoDeProfunidad
			{
				intermedio,
				enMax,
				enMin
			}

			public enum EstadoDeMovimiento
			{
				entrado,
				saliendo
			}

			public Func<Orden, bool> puedeSeguirEnAutoSex;

			public float weight;

			public ParteQuePuedeEstimular estimulante;

			public ParteDelCuerpoHumano estimulado;

			public IHole hole;

			[ReadOnlyUI]
			[SerializeField]
			private float m_currentWeight;

			[ReadOnlyUI]
			[SerializeField]
			private EstadoDeMovimiento m_EstadoDeMovimiento;

			[ReadOnlyUI]
			[SerializeField]
			private EstadoDeProfunidad m_EstadoDeProfunidad;

			[ReadOnlyUI]
			[SerializeField]
			private CurrentRangos m_CurrentRangos = new CurrentRangos();

			[ReadOnlyUI]
			[SerializeField]
			private RangeValueV2 m_velLocalRangeCurrent;

			[ReadOnlyUI]
			[SerializeField]
			private RangeValueV2 m_velLocalRangeSmoothed;

			[ReadOnlyUI]
			[SerializeField]
			private RangeValueV2 m_proLocalRange;

			[SerializeField]
			[ReadOnlyUI]
			private float m_timeNotPenetrated;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentVelocityReal;

			[SerializeField]
			[ReadOnlyUI]
			private float m_nextFrameProfundidad;

			[SerializeField]
			[ReadOnlyUI]
			private float m_tiempoEstancada;

			[SerializeField]
			[ReadOnlyUI]
			private float m_tiempoEstancadaPorCollision;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_collisionandoContraHipsOrHands;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_seAtasco;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_seAtascoPorCollision;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_planoSobrePasado;

			[SerializeField]
			[ReadOnlyUI]
			private float m_minProfundidad;

			[SerializeField]
			[ReadOnlyUI]
			private float m_maxProfundidad;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentProfundidad;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentPenetrationWeigth;

			[SerializeField]
			[ReadOnlyUI]
			private Vector3 m_effectorMaxPosition;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentVelocidadPorPersonalidad;

			[SerializeField]
			[ReadOnlyUI]
			private Vector3 m_currentEffectorPosition;

			[SerializeField]
			[ReadOnlyUI]
			private float m_modDeVelocidadPorDefectos;

			[SerializeField]
			[ReadOnlyUI]
			private float m_modDeVelocidadPorRangosPequenos;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentModDeVelocidadPorDefectos;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentModDeVelocidadPorRangosPequenos;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentMaxLocalVelocity;

			private ModificadoresDePuppet m_pinMods;

			private ModificadoresDePuppet m_springMods;

			private Vector3 m_lastDirectionToHole;

			private CoolDown coolDownDeActualizarPorPersonalidad = new CoolDown(0.25f);

			private EstadoDeMovimiento m_LastEstadoDeMovimiento;

			private int m_framesEnElEstadoActual;

			private float m_tiempoEnElEstadoActual;

			private Func<Vector3> MainBonePositionGetter;

			private Func<Vector3> MainBoneOffsetToHoleGetter;

			private Func<Vector3> HolePlaneNormalGetter;

			private Func<Vector3> HolePlanePointGetter;

			private MoveEffectorTowards MoveEffectorTowardsL;

			private MoveEffectorTowards MoveEffectorTowardsR;

			private MoveWeightTowards MoveWeightTowardsL;

			private MoveWeightTowards MoveWeightTowardsR;

			private Action<Vector3> SetEffectorOffSetL;

			private Action<Vector3> SetEffectorOffSetR;

			private Func<Vector3> Get_CURRENT_EffectorOffSetL;

			private Func<Vector3> Get_CURRENT_EffectorOffSetR;

			private Func<float> GetEffectorOffSetWeightL;

			private Func<float> GetEffectorOffSetWeightR;

			public Muscle muscle;

			public IHistorialColisionesEventos muscleCollisionEventos;

			public bool usarJoint = true;

			[ReadOnlyUI]
			[SerializeField]
			private ConfigurableJoint m_MuscleToAnimJoint;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_terminando;

			[SerializeField]
			private float m_JointForce = 750000f;

			[SerializeField]
			private float m_JointAngularForce = 15000f;

			private float m_currentForceVelocity;

			private float m_currentAngularForceVelocity;

			[SerializeField]
			[ReadOnlyUI]
			private ModificadorDeFloat m_demandaDeOxigeno;

			[SerializeField]
			[ReadOnlyUI]
			private float m_velocidadModSegunSaturacionDeOxigeno;

			[SerializeField]
			[ReadOnlyUI]
			private float m_currentMaxVelocidadLocalSinThresholdCurvas;

			public Orden(Func<Orden, bool> puedeSeguirEnAutoSex, float Weight, IHole Hole, Muscle Muscle, ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante, float duracion, int prioridad, ControllerPrioridadConfig priConfig)
				: base(0, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				if (Hole == null)
				{
					throw new ArgumentNullException("Hole", "Hole null reference.");
				}
				if (Muscle == null)
				{
					throw new ArgumentNullException("Muscle", "Muscle null reference.");
				}
				hole = Hole;
				muscle = Muscle;
				weight = Weight;
				this.estimulante = estimulante;
				this.estimulado = estimulado;
				this.puedeSeguirEnAutoSex = puedeSeguirEnAutoSex;
				muscleCollisionEventos = Muscle.rigidbody.GetComponent<IHistorialColisionesEventos>();
				if (muscleCollisionEventos == null)
				{
					throw new ArgumentNullException("muscleCollisionEventos", "muscleCollisionEventos null reference.");
				}
			}

			protected override void OnStart(ControlladorDeAutoSexV2 dataUpdate)
			{
				if (m_pinMods != null)
				{
					m_pinMods.SetAllToZero();
					Debug.LogError("Pin Mod no era null");
				}
				if (m_springMods != null)
				{
					m_springMods.SetAllToZero();
					Debug.LogError("Spring Mod no era null");
				}
				switch (estimulado)
				{
				case ParteDelCuerpoHumano.bocaInterno:
					m_pinMods = dataUpdate.m_HeadMinPinsDePuppet;
					m_springMods = dataUpdate.m_HeadMinSpringDePuppet;
					MainBonePositionGetter = () => dataUpdate.m_ChestPosition;
					MainBoneOffsetToHoleGetter = () => dataUpdate.m_ChestBocaOffset;
					HolePlaneNormalGetter = () => dataUpdate.m_BocaPlaneNormal;
					HolePlanePointGetter = () => dataUpdate.m_BocaPlanePoint;
					MoveEffectorTowardsL = delegate(Vector3 target, float maxDistanceDelta)
					{
						dataUpdate.m_effector.leftShoulderOffset = Vector3.MoveTowards(dataUpdate.m_effector.leftShoulderOffset, target, maxDistanceDelta);
						return dataUpdate.m_effector.leftShoulderOffset;
					};
					MoveEffectorTowardsR = delegate(Vector3 target, float maxDistanceDelta)
					{
						dataUpdate.m_effector.rightShoulderOffset = Vector3.MoveTowards(dataUpdate.m_effector.rightShoulderOffset, target, maxDistanceDelta);
						return dataUpdate.m_effector.rightShoulderOffset;
					};
					MoveWeightTowardsL = delegate(float target, float maxDelta)
					{
						dataUpdate.m_effector.leftShoulderOverridenWeight = Mathf.MoveTowards(dataUpdate.m_effector.leftShoulderOverridenWeight, target, maxDelta);
						return dataUpdate.m_effector.leftShoulderOverridenWeight;
					};
					MoveWeightTowardsR = delegate(float target, float maxDelta)
					{
						dataUpdate.m_effector.rightShoulderOverridenWeight = Mathf.MoveTowards(dataUpdate.m_effector.rightShoulderOverridenWeight, target, maxDelta);
						return dataUpdate.m_effector.rightShoulderOverridenWeight;
					};
					SetEffectorOffSetL = delegate(Vector3 v)
					{
						dataUpdate.m_effector.leftShoulderOffset = v;
					};
					SetEffectorOffSetR = delegate(Vector3 v)
					{
						dataUpdate.m_effector.rightShoulderOffset = v;
					};
					Get_CURRENT_EffectorOffSetL = () => dataUpdate.m_effector.currentLeftShoulderOffset;
					Get_CURRENT_EffectorOffSetR = () => dataUpdate.m_effector.currentRightShoulderOffset;
					GetEffectorOffSetWeightL = () => dataUpdate.m_effector.leftShoulderOverridenWeight;
					GetEffectorOffSetWeightR = () => dataUpdate.m_effector.rightShoulderOverridenWeight;
					break;
				case ParteDelCuerpoHumano.ano:
				case ParteDelCuerpoHumano.vag:
					m_pinMods = dataUpdate.m_HipsMinPinsDePuppet;
					m_springMods = dataUpdate.m_HipsMinSpringDePuppet;
					MainBonePositionGetter = () => dataUpdate.m_HipsPosition;
					switch (estimulado)
					{
					case ParteDelCuerpoHumano.vag:
						MainBoneOffsetToHoleGetter = () => dataUpdate.m_HipsVagOffset;
						HolePlaneNormalGetter = () => dataUpdate.m_VagPlaneNormal;
						HolePlanePointGetter = () => dataUpdate.m_VagPlanePoint;
						break;
					case ParteDelCuerpoHumano.ano:
						MainBoneOffsetToHoleGetter = () => dataUpdate.m_HipsAnusOffset;
						HolePlaneNormalGetter = () => dataUpdate.m_AnusPlaneNormal;
						HolePlanePointGetter = () => dataUpdate.m_AnusPlanePoint;
						break;
					default:
						throw new ArgumentOutOfRangeException(estimulado.ToString());
					}
					MoveEffectorTowardsL = delegate(Vector3 target, float maxDistanceDelta)
					{
						dataUpdate.m_effector.leftThighOffset = Vector3.MoveTowards(dataUpdate.m_effector.leftThighOffset, target, maxDistanceDelta);
						return dataUpdate.m_effector.leftThighOffset;
					};
					MoveEffectorTowardsR = delegate(Vector3 target, float maxDistanceDelta)
					{
						dataUpdate.m_effector.rightThighOffset = Vector3.MoveTowards(dataUpdate.m_effector.rightThighOffset, target, maxDistanceDelta);
						return dataUpdate.m_effector.rightThighOffset;
					};
					MoveWeightTowardsL = delegate(float target, float maxDelta)
					{
						dataUpdate.m_effector.leftThighOverridenWeight = Mathf.MoveTowards(dataUpdate.m_effector.leftThighOverridenWeight, target, maxDelta);
						return dataUpdate.m_effector.leftThighOverridenWeight;
					};
					MoveWeightTowardsR = delegate(float target, float maxDelta)
					{
						dataUpdate.m_effector.rightThighOverridenWeight = Mathf.MoveTowards(dataUpdate.m_effector.rightThighOverridenWeight, target, maxDelta);
						return dataUpdate.m_effector.rightThighOverridenWeight;
					};
					SetEffectorOffSetL = delegate(Vector3 v)
					{
						dataUpdate.m_effector.leftThighOffset = v;
					};
					SetEffectorOffSetR = delegate(Vector3 v)
					{
						dataUpdate.m_effector.rightThighOffset = v;
					};
					Get_CURRENT_EffectorOffSetL = () => dataUpdate.m_effector.currentLeftThighOffset;
					Get_CURRENT_EffectorOffSetR = () => dataUpdate.m_effector.currentRightThighOffset;
					GetEffectorOffSetWeightL = () => dataUpdate.m_effector.leftThighOverridenWeight;
					GetEffectorOffSetWeightR = () => dataUpdate.m_effector.rightThighOverridenWeight;
					break;
				default:
					throw new ArgumentOutOfRangeException(estimulado.ToString());
				}
				if (m_pinMods == null || m_springMods == null)
				{
					throw new NullReferenceException();
				}
				if (m_pinMods == m_springMods || m_pinMods == m_springMods)
				{
					throw new InvalidOperationException();
				}
				ResetData(dataUpdate, esTerminado: false);
				dataUpdate.onAllIKsUpdated -= DataUpdate_onAllIKsUpdated;
				dataUpdate.onAllIKsUpdated += DataUpdate_onAllIKsUpdated;
				muscleCollisionEventos.collisionStayBase -= MuscleCollisionEventos_collisionStayBase;
				muscleCollisionEventos.collisionStayBase += MuscleCollisionEventos_collisionStayBase;
				m_demandaDeOxigeno = dataUpdate.m_respirador.demandaDeOxigenoModificable.ObtenerModificadorNotNull(dataUpdate);
				m_demandaDeOxigeno.valor.valor = 1f;
			}

			private void ResetData(ControlladorDeAutoSexV2 dataUpdate, bool esTerminado)
			{
				float num = hole?.worldScaleReal ?? 1f;
				m_seAtasco = false;
				m_LastEstadoDeMovimiento = (m_EstadoDeMovimiento = EstadoDeMovimiento.entrado);
				m_framesEnElEstadoActual = 1;
				m_tiempoEnElEstadoActual = 0f;
				m_currentModDeVelocidadPorRangosPequenos = (m_currentModDeVelocidadPorDefectos = (m_modDeVelocidadPorRangosPequenos = (m_modDeVelocidadPorDefectos = 1f)));
				switch (estimulante)
				{
				case ParteQuePuedeEstimular.pene:
				case ParteQuePuedeEstimular.propSexToy:
					dataUpdate.m_effector.velocity = dataUpdate.config.minPenisLocalVelocity * num;
					break;
				case ParteQuePuedeEstimular.dedo:
					dataUpdate.m_effector.velocity = dataUpdate.config.minFingerLocalVelocity * num;
					break;
				default:
					throw new ArgumentOutOfRangeException(estimulante.ToString());
				}
				if (MainBonePositionGetter != null)
				{
					m_effectorMaxPosition = (m_currentEffectorPosition = MainBonePositionGetter());
				}
				if (esTerminado)
				{
					m_currentWeight = 0f;
					dataUpdate.m_HeadMinPinsDePuppet.SetAllToZero();
					dataUpdate.m_HeadMinSpringDePuppet.SetAllToZero();
					dataUpdate.m_HipsMinPinsDePuppet.SetAllToZero();
					dataUpdate.m_HipsMinSpringDePuppet.SetAllToZero();
					dataUpdate.m_effector.leftShoulderOffset = (dataUpdate.m_effector.rightShoulderOffset = (dataUpdate.m_effector.leftThighOffset = (dataUpdate.m_effector.rightThighOffset = Vector3.zero)));
					dataUpdate.m_effector.rightShoulderOverridenWeight = (dataUpdate.m_effector.leftShoulderOverridenWeight = (dataUpdate.m_effector.rightThighOverridenWeight = (dataUpdate.m_effector.leftThighOverridenWeight = 0f)));
				}
			}

			public void AfterOralAtAccion(ControlladorDeAutoSexV2 dataUpdate)
			{
				if (m_LastEstadoDeMovimiento == m_EstadoDeMovimiento)
				{
					m_tiempoEnElEstadoActual = Time.deltaTime;
					m_framesEnElEstadoActual++;
				}
				else
				{
					m_tiempoEnElEstadoActual = 0f;
					m_framesEnElEstadoActual = 1;
				}
				m_LastEstadoDeMovimiento = m_EstadoDeMovimiento;
				if (Termino() || base.finalizada || !puedeSeguirEnAutoSex(this))
				{
					return;
				}
				bool isPenetrated = hole.isPenetrated;
				IPene pene = (isPenetrated ? hole.PenetradoPor() : hole.Cercano());
				float num = Mathf.Abs(m_maxProfundidad - m_minProfundidad);
				float num2 = m_currentVelocityReal * Time.deltaTime * 1.01f;
				float num3 = 0f;
				float num4 = 0f;
				float num5 = 0f;
				CalcularVelocidadActual(ref m_lastDirectionToHole, ref m_currentVelocityReal, Time.deltaTime, base.firstUpdate, hole, pene);
				if (isPenetrated)
				{
					num3 = pene.penetratingWorldLength;
					num4 = num3 + m_currentVelocityReal * Time.deltaTime;
					num5 = num3 - m_currentVelocityReal * Time.deltaTime;
					bool flag = !base.firstUpdate && num2 > num;
					if (m_framesEnElEstadoActual == 1)
					{
						flag = flag || (m_EstadoDeMovimiento == EstadoDeMovimiento.entrado && num4 >= m_maxProfundidad) || (m_EstadoDeMovimiento == EstadoDeMovimiento.saliendo && num5 <= m_minProfundidad);
					}
					switch (m_EstadoDeMovimiento)
					{
					case EstadoDeMovimiento.entrado:
						if (flag)
						{
							m_nextFrameProfundidad = num3;
						}
						else
						{
							m_nextFrameProfundidad = num4;
						}
						break;
					case EstadoDeMovimiento.saliendo:
						m_nextFrameProfundidad = num5;
						break;
					default:
						m_nextFrameProfundidad = 0f;
						break;
					}
				}
				else
				{
					m_nextFrameProfundidad = 0f;
				}
				if (base.firstUpdate)
				{
					return;
				}
				m_modDeVelocidadPorDefectos = Mathf.Clamp(m_currentVelocidadPorPersonalidad / Mathf.Clamp(m_currentVelocityReal, 1E-05f, 100000f), 0.1f, 10f);
				m_modDeVelocidadPorRangosPequenos = Mathf.Clamp(num / Mathf.Clamp(num2, 1E-05f, 100000f), 0.01f, 1f);
				if (isPenetrated)
				{
					switch (m_EstadoDeMovimiento)
					{
					case EstadoDeMovimiento.entrado:
						m_modDeVelocidadPorRangosPequenos *= 1f / Mathf.Clamp(MathfExtension.InverseLerpUnclamped(m_minProfundidad, m_maxProfundidad, num4 * 1.01f), 1f, 100f);
						break;
					case EstadoDeMovimiento.saliendo:
						m_modDeVelocidadPorRangosPequenos *= 1f / Mathf.Clamp(MathfExtension.InverseLerpUnclamped(m_maxProfundidad, m_minProfundidad, num5 * 0.99f), 1f, 100f);
						break;
					default:
						throw new ArgumentOutOfRangeException(m_EstadoDeMovimiento.ToString());
					}
				}
			}

			protected override bool UpdateOrden(ControlladorDeAutoSexV2 dataUpdate, bool esPrimerUpdate)
			{
				if (Termino() || !puedeSeguirEnAutoSex(this))
				{
					return false;
				}
				m_terminando = false;
				dataUpdate.m_effector.debugDraw = dataUpdate.debugDraw || dataUpdate.debugDrawTrayectoria || dataUpdate.debugDrawMaxMinProfundidades;
				bool isPenetrated = hole.isPenetrated;
				if (!isPenetrated && esPrimerUpdate)
				{
					return false;
				}
				if (MuchoTiempoSinPenetracion(isPenetrated, base.estadoDeltaTime, dataUpdate.config.maxTiempoSinPenetracion, ref m_timeNotPenetrated))
				{
					return false;
				}
				float worldScaleReal = hole.worldScaleReal;
				IPene pene = (isPenetrated ? hole.PenetradoPor() : hole.Cercano());
				if (pene == null || pene as UnityEngine.Object == null)
				{
					if (isPenetrated)
					{
						Debug.LogError("Hole era penetrado pero penis era null", dataUpdate);
					}
					return false;
				}
				if (isPenetrated && (esPrimerUpdate || !coolDownDeActualizarPorPersonalidad.isOn))
				{
					m_velLocalRangeCurrent = dataUpdate.m_IAutoSexRangesGetter.GetRangeDeVelocidadDeAutoSex(estimulado, estimulante);
					if (esPrimerUpdate)
					{
						m_velLocalRangeSmoothed = m_velLocalRangeCurrent;
					}
					m_proLocalRange = dataUpdate.m_IAutoSexRangesGetter.GetRangeDeProfuncidadDeAutoSex(estimulado, estimulante);
					coolDownDeActualizarPorPersonalidad.Apply();
					CalcularRangoProfundiadSegunPersonalidad(ref m_CurrentRangos.minPersonalidadProfundidad, ref m_CurrentRangos.maxPersonalidadProfundidad, m_proLocalRange, worldScaleReal, pene, hole);
				}
				if (Mathf.Abs(m_CurrentRangos.minPersonalidadProfundidad - m_CurrentRangos.maxPersonalidadProfundidad) < 0.04f)
				{
					return false;
				}
				CalcularRangoProfundiadSegunHole(ref m_CurrentRangos.minHoleProfundidad, ref m_CurrentRangos.maxHoleProfundidad, hole, worldScaleReal, dataUpdate.config.minHoleMod, dataUpdate.config.maxHoleMod, dataUpdate.config.minMaxHoleLocal);
				float minPeneMod;
				float maxPeneMod;
				switch (estimulante)
				{
				case ParteQuePuedeEstimular.pene:
				case ParteQuePuedeEstimular.propSexToy:
					if (esPrimerUpdate)
					{
						minPeneMod = dataUpdate.config.minPenisModAtMaxSpeed;
					}
					else if (m_currentMaxVelocidadLocalSinThresholdCurvas < dataUpdate.config.slowThresholdMin)
					{
						minPeneMod = dataUpdate.config.minPenisModAtMinSpeed;
					}
					else if (m_currentMaxVelocidadLocalSinThresholdCurvas > dataUpdate.config.slowThresholdMax)
					{
						minPeneMod = dataUpdate.config.minPenisModAtMaxSpeed;
					}
					else
					{
						float t = Mathf.InverseLerp(dataUpdate.config.slowThresholdMin, dataUpdate.config.slowThresholdMax, m_currentMaxVelocidadLocalSinThresholdCurvas);
						minPeneMod = Mathf.Lerp(dataUpdate.config.minPenisModAtMinSpeed, dataUpdate.config.minPenisModAtMaxSpeed, t);
					}
					maxPeneMod = dataUpdate.config.maxPenisMod;
					break;
				case ParteQuePuedeEstimular.dedo:
					minPeneMod = dataUpdate.config.minFingerMod;
					maxPeneMod = dataUpdate.config.maxFingerMod;
					break;
				default:
					throw new ArgumentOutOfRangeException(estimulante.ToString());
				}
				CalcularRangoProfundiadSegunPene(ref m_CurrentRangos.minPeneProfundidad, ref m_CurrentRangos.maxPeneProfundidad, pene, minPeneMod, maxPeneMod);
				ActualizarSobrePasoDePlano(ref m_planoSobrePasado, pene, m_CurrentRangos.maxPeneProfundidad, hole, dataUpdate.debugDrawMaxMinProfundidades);
				if (m_planoSobrePasado && esPrimerUpdate)
				{
					m_EstadoDeMovimiento = EstadoDeMovimiento.saliendo;
				}
				CalcularRangoProfundiad(ref m_minProfundidad, ref m_maxProfundidad, m_CurrentRangos, worldScaleReal, m_currentWeight);
				m_currentPenetrationWeigth = CalcularCurrentPenetractionWeigth(ref m_currentProfundidad, isPenetrated, pene, m_minProfundidad, m_maxProfundidad);
				m_currentModDeVelocidadPorDefectos = Mathf.MoveTowards(m_currentModDeVelocidadPorDefectos, m_modDeVelocidadPorDefectos, base.estadoDeltaTime);
				m_currentModDeVelocidadPorRangosPequenos = Mathf.MoveTowards(m_currentModDeVelocidadPorRangosPequenos, m_modDeVelocidadPorRangosPequenos, base.estadoDeltaTime);
				if (!base.firstUpdate)
				{
					ActualizarEstancamiento(ref m_seAtasco, ref m_tiempoEstancada, isPenetrated, base.estadoDeltaTime, m_currentVelocityReal, m_currentVelocidadPorPersonalidad, dataUpdate.config.maxTiempoEstancado);
					ActualizarEstancamientoPorCollision(ref m_seAtascoPorCollision, ref m_tiempoEstancadaPorCollision, isPenetrated, base.estadoDeltaTime, dataUpdate.config.maxTiempoEstancadoCollision, m_collisionandoContraHipsOrHands);
					m_collisionandoContraHipsOrHands = false;
				}
				Vector3 vector = MainBonePositionGetter();
				Vector3 vector2 = MainBoneOffsetToHoleGetter();
				Vector3 holePlaneNormal = HolePlaneNormalGetter();
				Vector3 holePlanePosition = HolePlanePointGetter();
				Vector3 currentOffsetTarget = m_currentEffectorPosition - vector;
				ObtenerEstadoDeProfunidadYMovimiento(ref m_EstadoDeProfunidad, ref m_EstadoDeMovimiento, ref m_tiempoEstancada, ref m_seAtasco, ref m_seAtascoPorCollision, m_planoSobrePasado, isPenetrated, m_nextFrameProfundidad, m_minProfundidad, m_maxProfundidad, currentOffsetTarget, worldScaleReal, m_framesEnElEstadoActual, dataUpdate.config.minTiempoParaDesplazarceDeInicioAfin);
				ActualizarTargetMaxEnEffectorPosition(ref m_effectorMaxPosition, vector, vector2, holePlaneNormal, holePlanePosition, isPenetrated, pene, m_minProfundidad, worldScaleReal, m_EstadoDeMovimiento, base.estadoDeltaTime, dataUpdate.debugDraw, dataUpdate.debugDrawTrayectoria);
				float num;
				switch (estimulante)
				{
				case ParteQuePuedeEstimular.pene:
				case ParteQuePuedeEstimular.propSexToy:
					num = dataUpdate.config.minPenisLocalVelocity;
					m_currentMaxLocalVelocity = dataUpdate.config.maxPenisLocalVelocity;
					break;
				case ParteQuePuedeEstimular.dedo:
					num = dataUpdate.config.minFingerLocalVelocity;
					m_currentMaxLocalVelocity = dataUpdate.config.maxFingerLocalVelocity;
					break;
				default:
					throw new ArgumentOutOfRangeException(estimulante.ToString());
				}
				float target;
				float num2;
				switch (estimulado)
				{
				case ParteDelCuerpoHumano.bocaInterno:
					target = dataUpdate.config.minPinOnHeadSex;
					num2 = dataUpdate.config.minSpringOnHeadSex;
					break;
				case ParteDelCuerpoHumano.ano:
				case ParteDelCuerpoHumano.vag:
					target = dataUpdate.config.minPinOnPelvisSex;
					num2 = dataUpdate.config.minSpringOnPelvisSex;
					break;
				default:
					throw new ArgumentOutOfRangeException(estimulado.ToString());
				}
				m_velLocalRangeSmoothed.MoveTowards(m_velLocalRangeCurrent, base.estadoDeltaTime);
				CalcularMaxVelocidadPorRangoDeMovimiento(ref m_currentMaxLocalVelocity, m_minProfundidad, m_maxProfundidad, worldScaleReal, dataUpdate.config.minTiempoParaDesplazarceDeInicioAfin);
				m_currentMaxLocalVelocity = ((m_currentMaxLocalVelocity < num) ? num : m_currentMaxLocalVelocity);
				m_currentVelocidadPorPersonalidad = CalcularVelocidadPorCurvasYPersonalidad(m_currentPenetrationWeigth, m_EstadoDeMovimiento, dataUpdate.config.slowThresholdMin, dataUpdate.config.slowThresholdMax, dataUpdate.config.entrandoSlow, dataUpdate.config.saliendoSlow, dataUpdate.config.entrandoFast, dataUpdate.config.saliendoFast, num, m_currentMaxLocalVelocity, m_velLocalRangeSmoothed, dataUpdate.config.minVelPorPerMod, dataUpdate.config.maxVelPorPerMod, dataUpdate.config.minMaxVelPorPerMod, worldScaleReal, m_currentWeight, out var TDeVelocidadPorThresholdCurvas, out m_currentMaxVelocidadLocalSinThresholdCurvas);
				UpdateOxigeno(dataUpdate, num * worldScaleReal, m_currentMaxLocalVelocity * worldScaleReal, m_currentVelocityReal, estimulado == ParteDelCuerpoHumano.bocaInterno);
				float num3 = Mathf.Lerp(1f, m_velocidadModSegunSaturacionDeOxigeno, TDeVelocidadPorThresholdCurvas);
				m_currentVelocidadPorPersonalidad *= num3;
				MoverHaciaEffectorTargetPosition(ref m_currentEffectorPosition, m_effectorMaxPosition, m_currentVelocidadPorPersonalidad, base.estadoDeltaTime);
				currentOffsetTarget = m_currentEffectorPosition - vector;
				if (dataUpdate.debugDrawTrayectoria)
				{
					_ = vector + vector2;
				}
				float worldLengthFromUnderSkin = pene.worldLengthFromUnderSkin;
				float max = dataUpdate.m_char.estatura / 6f;
				Vector3 vec = currentOffsetTarget.ClampMagnitud(0f, worldLengthFromUnderSkin);
				vec = vec.ClampMagnitud(0f, max);
				if (currentOffsetTarget.magnitude > vec.magnitude)
				{
					m_collisionandoContraHipsOrHands = true;
				}
				SetEffectorOffSetL(currentOffsetTarget);
				SetEffectorOffSetR(currentOffsetTarget);
				dataUpdate.m_effector.velocity = m_currentVelocidadPorPersonalidad * m_currentModDeVelocidadPorDefectos * m_currentModDeVelocidadPorRangosPequenos;
				if (isPenetrated)
				{
					m_pinMods.MoveTo(target, base.estadoDeltaTime * 0.333f);
					m_springMods.MoveTo(num2, base.estadoDeltaTime * Mathf.Clamp(num2, 1f, 1000f) * 0.2f);
					MoveWeightTowardsL(1f, base.estadoDeltaTime * 0.2f);
					MoveWeightTowardsR(1f, base.estadoDeltaTime * 0.2f);
					m_currentWeight = Mathf.MoveTowards(m_currentWeight, weight, base.estadoDeltaTime * 0.2f);
				}
				else
				{
					m_pinMods.MoveTo(0f, base.estadoDeltaTime * 0.333f);
					m_springMods.MoveTo(0f, base.estadoDeltaTime * Mathf.Clamp(num2, 1f, 1000f) * 0.2f);
					MoveWeightTowardsL(0f, base.estadoDeltaTime * 0.2f);
					MoveWeightTowardsR(0f, base.estadoDeltaTime * 0.2f);
					m_currentWeight = Mathf.MoveTowards(m_currentWeight, 0f, base.estadoDeltaTime * 0.2f);
				}
				return true;
			}

			protected override void OnDetenidaPorUsuario(ControlladorDeAutoSexV2 dataUpdate)
			{
			}

			protected override bool OnTerminando(ControlladorDeAutoSexV2 dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (base.firstUpdate)
				{
					return true;
				}
				m_terminando = true;
				m_collisionandoContraHipsOrHands = false;
				float value;
				switch (estimulado)
				{
				case ParteDelCuerpoHumano.bocaInterno:
					value = dataUpdate.config.minSpringOnHeadSex;
					break;
				case ParteDelCuerpoHumano.ano:
				case ParteDelCuerpoHumano.vag:
					value = dataUpdate.config.minSpringOnPelvisSex;
					break;
				default:
					throw new ArgumentOutOfRangeException(estimulado.ToString());
				}
				bool flag = false;
				m_pinMods.MoveTo(0f, base.estadoDeltaTime * 0.5f);
				m_springMods.MoveTo(0f, base.estadoDeltaTime * Mathf.Clamp(value, 1f, 1000f) * 0.5f);
				flag = m_pinMods.AtZero() && m_springMods.AtZero();
				m_currentWeight = Mathf.MoveTowards(m_currentWeight, 0f, base.estadoDeltaTime * 0.5f);
				MoveWeightTowardsL(0f, base.estadoDeltaTime * 0.25f);
				MoveWeightTowardsR(0f, base.estadoDeltaTime * 0.25f);
				MoveEffectorTowardsL(Vector3.zero, base.estadoDeltaTime);
				MoveEffectorTowardsR(Vector3.zero, base.estadoDeltaTime);
				if ((m_MuscleToAnimJoint == null || (m_MuscleToAnimJoint.xDrive.positionSpring == 0f && m_MuscleToAnimJoint.angularXDrive.positionSpring == 0f)) && GetEffectorOffSetWeightL() == 0f && GetEffectorOffSetWeightR() == 0f && flag && m_currentWeight == 0f && Get_CURRENT_EffectorOffSetL() == Vector3.zero)
				{
					return Get_CURRENT_EffectorOffSetR() == Vector3.zero;
				}
				return false;
			}

			protected override void OnTerminada(ControlladorDeAutoSexV2 dataUpdate, bool abruptamente)
			{
				if (base.firstUpdate)
				{
					return;
				}
				muscleCollisionEventos.collisionStayBase -= MuscleCollisionEventos_collisionStayBase;
				dataUpdate.onAllIKsUpdated -= DataUpdate_onAllIKsUpdated;
				m_demandaDeOxigeno?.TryRemoverDeOwner();
				if (m_MuscleToAnimJoint != null)
				{
					UnityEngine.Object.Destroy(m_MuscleToAnimJoint.gameObject);
					m_MuscleToAnimJoint = null;
				}
				ResetData(dataUpdate, esTerminado: true);
			}

			private void UpdateOxigeno(ControlladorDeAutoSexV2 dataUpdate, float minWorldVel, float maxWorldVel, float currentWorldVel, bool esFacial)
			{
				switch (dataUpdate.m_respirador.cansancioEstado)
				{
				case CanzancioEstado.canzado:
				case CanzancioEstado.estaDescanzandose:
					m_velocidadModSegunSaturacionDeOxigeno = Mathf.MoveTowards(m_velocidadModSegunSaturacionDeOxigeno, 0.1f, base.estadoDeltaTime * 0.5f);
					break;
				case CanzancioEstado.descanzado:
				case CanzancioEstado.estaCanzandonse:
					m_velocidadModSegunSaturacionDeOxigeno = Mathf.MoveTowards(m_velocidadModSegunSaturacionDeOxigeno, 1f, base.estadoDeltaTime * 0.25f);
					break;
				default:
					throw new ArgumentOutOfRangeException(dataUpdate.m_respirador.cansancioEstado.ToString());
				}
				float t = Mathf.InverseLerp(minWorldVel, maxWorldVel, currentWorldVel * m_velocidadModSegunSaturacionDeOxigeno).InInOutOutPow(3f, 1f, 0.3333f);
				if (esFacial)
				{
					m_demandaDeOxigeno.valor.valor = MathfExtension.LerpConMedio(1f, 5f, 20f, t);
				}
				else
				{
					m_demandaDeOxigeno.valor.valor = MathfExtension.LerpConMedio(1f, 15f, 60f, t);
				}
			}

			private void DataUpdate_onAllIKsUpdated(ControlladorDeAutoSexV2 dataUpdate)
			{
				float jointForce = m_JointForce;
				float jointAngularForce = m_JointAngularForce;
				if (usarJoint && m_MuscleToAnimJoint == null)
				{
					m_MuscleToAnimJoint = muscle.GenerateFollowerJoint(dataUpdate.transform);
					m_MuscleToAnimJoint.UpdateDrivers(usarDamp: false, muscle, 0f, 0f, lockIfMax: false, ref m_currentForceVelocity, jointForce, jointForce);
					m_MuscleToAnimJoint.UpdateAngularDrivers(usarDamp: false, muscle, 0f, 0f, lockIfMax: false, ref m_currentAngularForceVelocity, jointAngularForce, jointAngularForce);
					return;
				}
				m_MuscleToAnimJoint.transform.SetPositionAndRotation(muscle.target.position, muscle.target.rotation);
				bool usarDamp;
				float targetJointForce;
				float targetJointAngularForce;
				if (usarJoint && !m_terminando)
				{
					if (!hole.isPenetrated)
					{
						usarDamp = false;
						targetJointForce = 0f;
						targetJointAngularForce = 0f;
					}
					else
					{
						usarDamp = true;
						targetJointForce = m_JointForce;
						targetJointAngularForce = m_JointAngularForce;
					}
				}
				else
				{
					targetJointForce = (targetJointAngularForce = 0f);
					usarDamp = false;
				}
				m_MuscleToAnimJoint.UpdateDrivers(usarDamp, muscle, m_MuscleToAnimJoint.xDrive.positionSpring, Time.deltaTime, lockIfMax: false, ref m_currentForceVelocity, targetJointForce, jointForce);
				m_MuscleToAnimJoint.UpdateAngularDrivers(usarDamp, muscle, m_MuscleToAnimJoint.angularXDrive.positionSpring, Time.deltaTime, lockIfMax: false, ref m_currentAngularForceVelocity, targetJointAngularForce, jointAngularForce);
			}

			private void MuscleCollisionEventos_collisionStayBase(ColisionBasicaV2 obj)
			{
				m_collisionandoContraHipsOrHands = m_collisionandoContraHipsOrHands || (obj.colliderChocandonos.gameObject.layer == ConfiguracionGlobal.layersStatic.ragdoll && !obj.colliderChocandonos.transform.IsChildOf(muscle.rigidbody.transform.parent));
			}

			private static void CalcularMaxVelocidadPorRangoDeMovimiento(ref float maxLocalVelocity, float minProfundidad, float maxProfundidad, float scala, float minTiempoParaDesplazarceDeInicioAfin)
			{
				float num = minProfundidad / scala;
				float num2 = Mathf.Abs(maxProfundidad / scala - num) / minTiempoParaDesplazarceDeInicioAfin;
				maxLocalVelocity = ((maxLocalVelocity > num2) ? num2 : maxLocalVelocity);
			}

			private static void MoverHaciaEffectorTargetPosition(ref Vector3 currentEffectorPosition, Vector3 effectorMaxTargetPosition, float effectorVelocidad, float deltaTime)
			{
				currentEffectorPosition = Vector3.MoveTowards(currentEffectorPosition, effectorMaxTargetPosition, effectorVelocidad * deltaTime);
			}

			private static float CalcularVelocidadPorCurvasYPersonalidad(float currentPenetracionWeigth, EstadoDeMovimiento movimiento, float thresholdMin, float thresholdMax, AnimationCurve entrandoCurveSlow, AnimationCurve saliendoCurveSlow, AnimationCurve entrandoCurveFast, AnimationCurve saliendoCurveFast, float minLocalVelocity, float maxLocalVelocity, RangeValueV2 personalidadVelLocalRange, float minPerRange, float maxPerRange, float minMaxPerRange, float holescala, float weigth, out float TDeVelocidadPorThresholdCurvas, out float maxVelocidadLocalSinThresholdCurvas)
			{
				float time;
				AnimationCurve animationCurve;
				AnimationCurve animationCurve2;
				switch (movimiento)
				{
				case EstadoDeMovimiento.entrado:
					time = currentPenetracionWeigth;
					animationCurve = entrandoCurveSlow;
					animationCurve2 = entrandoCurveFast;
					break;
				case EstadoDeMovimiento.saliendo:
					time = 1f - currentPenetracionWeigth;
					animationCurve = saliendoCurveSlow;
					animationCurve2 = saliendoCurveFast;
					break;
				default:
					throw new ArgumentOutOfRangeException(movimiento.ToString());
				}
				float value = Mathf.Lerp(personalidadVelLocalRange.min, personalidadVelLocalRange.max, minPerRange);
				float value2 = Mathf.Lerp(personalidadVelLocalRange.min, personalidadVelLocalRange.max, maxPerRange);
				value = Mathf.Clamp(value, minLocalVelocity, maxLocalVelocity);
				value2 = Mathf.Clamp(value2, minLocalVelocity, maxLocalVelocity);
				if (value > value2)
				{
					value = value2;
				}
				if (value2 - value < minLocalVelocity)
				{
					value = value2 - minLocalVelocity;
				}
				value2 = Mathf.Lerp(value, value2, Mathf.Lerp(0.2f, 1f, weigth));
				value = Mathf.Max(value2 * minMaxPerRange, value);
				if (value2 >= thresholdMin && value2 <= thresholdMax)
				{
					float t = Mathf.InverseLerp(thresholdMin, thresholdMax, value2);
					float a = animationCurve.Evaluate(time);
					float b = animationCurve2.Evaluate(time);
					TDeVelocidadPorThresholdCurvas = Mathf.Lerp(a, b, t);
				}
				else if (value2 > thresholdMax)
				{
					TDeVelocidadPorThresholdCurvas = animationCurve2.Evaluate(time);
				}
				else
				{
					if (!(value2 < thresholdMin))
					{
						throw new ArgumentOutOfRangeException();
					}
					TDeVelocidadPorThresholdCurvas = animationCurve.Evaluate(time);
				}
				float result = Mathf.Clamp(Mathf.Lerp(value, value2, TDeVelocidadPorThresholdCurvas), minLocalVelocity, maxLocalVelocity) * holescala;
				maxVelocidadLocalSinThresholdCurvas = value2;
				return result;
			}

			private static void ObtenerEstadoDeProfunidadYMovimiento(ref EstadoDeProfunidad estadoDeProfunidad, ref EstadoDeMovimiento estadoDeMovimiento, ref float tiempoEstancada, ref bool estaAtascada, ref bool estaAtascadaPorCollision, bool planoSobrePasado, bool ispenetrating, float nextFrameProfundidad, float minProfundidad, float maxProfundidad, Vector3 currentOffsetTarget, float scala, float tiempoEnCurrentEstado, float minTiempoParaDesplazarceDeInicioAfin)
			{
				if (ispenetrating && planoSobrePasado)
				{
					estadoDeProfunidad = EstadoDeProfunidad.enMax;
				}
				else if (estaAtascada)
				{
					switch (estadoDeMovimiento)
					{
					case EstadoDeMovimiento.entrado:
						estadoDeProfunidad = EstadoDeProfunidad.enMax;
						break;
					case EstadoDeMovimiento.saliendo:
						estadoDeProfunidad = EstadoDeProfunidad.enMin;
						break;
					default:
						throw new ArgumentOutOfRangeException(estadoDeMovimiento.ToString());
					}
					estaAtascada = false;
					tiempoEstancada = 0f;
				}
				else if (estaAtascadaPorCollision)
				{
					estadoDeProfunidad = EstadoDeProfunidad.enMax;
					estaAtascadaPorCollision = false;
				}
				else if (!ispenetrating)
				{
					estadoDeProfunidad = EstadoDeProfunidad.enMin;
				}
				else if (estadoDeMovimiento == EstadoDeMovimiento.entrado && currentOffsetTarget.magnitude >= 0.4f * scala)
				{
					estadoDeProfunidad = EstadoDeProfunidad.enMax;
				}
				else if (estadoDeMovimiento == EstadoDeMovimiento.saliendo && currentOffsetTarget.magnitude >= 0.666f * scala)
				{
					estadoDeProfunidad = EstadoDeProfunidad.enMin;
				}
				else if (nextFrameProfundidad >= maxProfundidad)
				{
					estadoDeProfunidad = EstadoDeProfunidad.enMax;
				}
				else if (nextFrameProfundidad <= minProfundidad)
				{
					estadoDeProfunidad = EstadoDeProfunidad.enMin;
				}
				else
				{
					estadoDeProfunidad = EstadoDeProfunidad.intermedio;
				}
				switch (estadoDeProfunidad)
				{
				case EstadoDeProfunidad.enMax:
					if (tiempoEnCurrentEstado > minTiempoParaDesplazarceDeInicioAfin)
					{
						estaAtascada = false;
						tiempoEstancada = 0f;
						estadoDeMovimiento = EstadoDeMovimiento.saliendo;
					}
					break;
				case EstadoDeProfunidad.enMin:
					estaAtascada = false;
					tiempoEstancada = 0f;
					estadoDeMovimiento = EstadoDeMovimiento.entrado;
					break;
				}
			}

			private static void ActualizarTargetMaxEnEffectorPosition(ref Vector3 effectorMaxPosition, Vector3 bonePosition, Vector3 boneHoleOffset, Vector3 holePlaneNormal, Vector3 holePlanePosition, bool ispenetrated, IPene pene, float minProfundidad, float scala, EstadoDeMovimiento estado, float deltatime, bool debugDraw, bool debugDrawTrayectoria)
			{
				if (pene == null)
				{
					effectorMaxPosition = Vector3.MoveTowards(effectorMaxPosition, bonePosition, deltatime * 0.333f);
					return;
				}
				holePlanePosition += holePlaneNormal * pene.worldLength * 0.2f;
				Vector3 position = pene.root.position;
				Vector3 vector = bonePosition + boneHoleOffset;
				Vector3 normalized = pene.rootDefaultForwardWorldDirection.normalized;
				Vector3 normalized2 = (vector - position).normalized;
				float value = Vector3.Dot((position - holePlanePosition).normalized, holePlaneNormal);
				float t = Mathf.InverseLerp(0f, 0.25f, value);
				Vector3 vector2 = Vector3.Slerp(normalized, normalized2, t);
				if (debugDrawTrayectoria)
				{
					Debug.DrawRay(vector, -vector2, Color.blue, Time.deltaTime, depthTest: false);
				}
				Vector3 vector3 = position + vector2 * pene.worldLengthFromUnderSkin;
				Vector3 vector4 = vector3 - boneHoleOffset;
				float num;
				Vector3 vector5;
				if (!ispenetrated)
				{
					num = 0.4f;
					vector5 = vector4 + -vector2 * minProfundidad;
				}
				else if (estado == EstadoDeMovimiento.entrado)
				{
					num = 0.4f;
					vector5 = vector4 + -vector2 * scala;
				}
				else
				{
					num = 0.666f;
					vector5 = vector4 + vector2 * scala;
				}
				if (debugDraw)
				{
					Debug.DrawLine(vector4 + boneHoleOffset, vector5 + boneHoleOffset, Color.white, Time.deltaTime, depthTest: false);
				}
				Vector3 vec = vector5 - bonePosition;
				vec = vec.ClampMagnitud(0f, num * scala);
				effectorMaxPosition = bonePosition + vec;
				if (debugDraw)
				{
					Debug.DrawLine(position, vector3, Color.black, Time.deltaTime, depthTest: false);
				}
			}

			private static float CalcularCurrentPenetractionWeigth(ref float currentProfuncidad, bool ispenetrating, IPene pene, float minProfundidad, float maxProfundidad)
			{
				currentProfuncidad = 0f;
				if (!ispenetrating)
				{
					return 0f;
				}
				currentProfuncidad = pene.penetratingWorldLength;
				return Mathf.InverseLerp(minProfundidad, maxProfundidad, currentProfuncidad);
			}

			private static void ActualizarEstancamiento(ref bool atascada, ref float tiempoEstancada, bool ispenetrated, float deltaTime, float currentVelocity, float velocidadParaEstancarse, float tiempoParaAtascarse)
			{
				if (!ispenetrated)
				{
					tiempoEstancada = 0f;
					atascada = false;
					return;
				}
				if (currentVelocity < velocidadParaEstancarse)
				{
					float num = 1f - currentVelocity / velocidadParaEstancarse;
					tiempoEstancada += deltaTime * num;
				}
				else
				{
					tiempoEstancada = 0f;
				}
				atascada = tiempoEstancada >= tiempoParaAtascarse;
				if (atascada)
				{
					tiempoEstancada = 0f;
				}
			}

			private static void ActualizarEstancamientoPorCollision(ref bool atascada, ref float tiempoEstancada, bool ispenetrated, float deltaTime, float tiempoParaAtascarse, bool collisionandoConHipsOrHand)
			{
				if (!ispenetrated)
				{
					tiempoEstancada = 0f;
					atascada = false;
					return;
				}
				if (collisionandoConHipsOrHand)
				{
					tiempoEstancada += deltaTime;
				}
				else
				{
					tiempoEstancada = 0f;
				}
				atascada = tiempoEstancada >= tiempoParaAtascarse;
				if (atascada)
				{
					tiempoEstancada = 0f;
				}
			}

			private static void ActualizarSobrePasoDePlano(ref bool planoSobrePasado, IPene pene, float maxPeneProfundidad, IHole hole, bool debugDraw)
			{
				if (pene == null)
				{
					planoSobrePasado = false;
					return;
				}
				float num = pene.worldLength - maxPeneProfundidad;
				Vector3 rootDefaultForwardWorldDirection = pene.rootDefaultForwardWorldDirection;
				Vector3 planePoint = pene.root.position + rootDefaultForwardWorldDirection * num;
				planoSobrePasado = !Math3dTvalle.PuntoEstaDelanteDePlano(rootDefaultForwardWorldDirection, planePoint, hole.entrada.position);
			}

			private static void CalcularVelocidadActual(ref Vector3 lastDirectionToHole, ref float currentVelocity, float deltaTime, bool primerUpdate, IHole hole, IPene pene)
			{
				currentVelocity = 0f;
				if (pene != null)
				{
					Vector3? vector = null;
					if (!primerUpdate)
					{
						Vector3 position = pene.root.position;
						Vector3 vector2 = position + lastDirectionToHole;
						Vector3 position2 = hole.entrada.position;
						vector = position2 - position;
						currentVelocity = (vector2 - position2).magnitude / deltaTime;
					}
					lastDirectionToHole = (vector.HasValue ? vector.Value : (hole.entrada.position - pene.root.position));
				}
			}

			private static bool MuchoTiempoSinPenetracion(bool ispenetrated, float deltaTime, float maxTimepoSinPenetracion, ref float timeNotPenetrated)
			{
				if (!ispenetrated)
				{
					timeNotPenetrated += deltaTime;
				}
				else
				{
					timeNotPenetrated = 0f;
				}
				if (timeNotPenetrated > maxTimepoSinPenetracion)
				{
					timeNotPenetrated = 0f;
					return true;
				}
				return false;
			}

			private static void CalcularRangoProfundiadSegunPene(ref float minPeneProfundidad, ref float maxPeneProfundidad, IPene pene, float minPeneMod, float maxPeneMod)
			{
				if (pene == null)
				{
					minPeneProfundidad = float.MinValue;
					maxPeneProfundidad = float.MaxValue;
				}
				else
				{
					float worldLength = pene.worldLength;
					minPeneProfundidad = worldLength * minPeneMod;
					maxPeneProfundidad = worldLength * maxPeneMod;
				}
			}

			private static void CalcularRangoProfundiadSegunHole(ref float minHoleProfundidad, ref float maxHoleProfundidad, IHole hole, float scala, float minHoleMod, float maxHoleMod, float minHoleLocal)
			{
				if (hole == null)
				{
					minHoleProfundidad = float.MinValue;
					maxHoleProfundidad = float.MaxValue;
				}
				else
				{
					float num = hole.maxProfundidadPhysicsLocal * scala;
					minHoleProfundidad = Mathf.Clamp(num * minHoleMod, 0f, minHoleLocal * scala);
					maxHoleProfundidad = num * maxHoleMod;
				}
			}

			private static void CalcularRangoProfundiadSegunPersonalidad(ref float minProfundidad, ref float maxProfundidad, RangeValueV2 velLocalRange, float scala, IPene pene, IHole hole)
			{
				minProfundidad = velLocalRange.min * scala;
				maxProfundidad = velLocalRange.max * scala;
				float num = ((pene == null) ? (hole.maxProfundidadPhysicsLocal * scala) : Mathf.Max(pene.worldLength, hole.maxProfundidadPhysicsLocal * scala));
				if (minProfundidad > num)
				{
					minProfundidad = num;
				}
				if (maxProfundidad > num)
				{
					maxProfundidad = num;
				}
			}

			private static void CalcularRangoProfundiad(ref float minProfundidad, ref float maxProfundidad, CurrentRangos currentRangos, float scala, float weigth)
			{
				minProfundidad = Mathf.Max(currentRangos.minPersonalidadProfundidad, Mathf.Max(currentRangos.minHoleProfundidad, currentRangos.minPeneProfundidad));
				maxProfundidad = Mathf.Min(currentRangos.maxPersonalidadProfundidad, Mathf.Min(currentRangos.maxHoleProfundidad, currentRangos.maxPeneProfundidad));
				minProfundidad = Mathf.Lerp(maxProfundidad, minProfundidad, Mathf.Lerp(0.2f, 1f, weigth));
				if (minProfundidad > maxProfundidad)
				{
					minProfundidad = maxProfundidad;
				}
				float num = (maxProfundidad - minProfundidad) / scala;
				float num2 = (Mathf.Abs(maxProfundidad / scala) + Mathf.Abs(minProfundidad / scala)) / 2f;
				if (num < 0.015f)
				{
					minProfundidad = num2 * scala - 0.0075f * scala;
					maxProfundidad = num2 * scala + 0.0075f * scala;
				}
				if (num2 <= 0.015f)
				{
					minProfundidad = 0.015f * scala;
					maxProfundidad = 0.03f * scala;
				}
				else if (num2 + 0.015f >= maxProfundidad / scala)
				{
					minProfundidad = maxProfundidad - 0.03f * scala;
					maxProfundidad -= 0.015f * scala;
				}
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		public abstract class ModificadoresDePuppet
		{
			public enum Tipo
			{
				minPin,
				minSpring
			}

			public ModificadorDeFloat head;

			public ModificadorDeFloat neck;

			public ModificadorDeFloat chest;

			public ModificadorDeFloat spine;

			public ModificadorDeFloat hips;

			public ModificadorDeFloat thigsL;

			public ModificadorDeFloat thigsR;

			public abstract Tipo tipo { get; }

			public void Init(PuppetMusclePropMods mods, PuppetMaster puppet, ControlladorDeAutoSexV2 controller)
			{
				PuppetMusclePropMods.PropModificables propModificables = mods.Obtener(puppet.GetMuscle(HumanBodyBones.Head));
				PuppetMusclePropMods.PropModificables propModificables2 = mods.Obtener(puppet.GetMuscle(HumanBodyBones.Neck));
				PuppetMusclePropMods.PropModificables propModificables3 = mods.Obtener(puppet.GetMuscle(HumanBodyBones.Chest));
				PuppetMusclePropMods.PropModificables propModificables4 = mods.Obtener(puppet.GetMuscle(HumanBodyBones.Spine));
				PuppetMusclePropMods.PropModificables propModificables5 = mods.Obtener(puppet.GetMuscle(HumanBodyBones.Hips));
				PuppetMusclePropMods.PropModificables propModificables6 = mods.Obtener(puppet.GetMuscle(HumanBodyBones.LeftUpperLeg));
				PuppetMusclePropMods.PropModificables propModificables7 = mods.Obtener(puppet.GetMuscle(HumanBodyBones.RightUpperLeg));
				switch (tipo)
				{
				case Tipo.minPin:
					head = propModificables.valoresMinimos.pinWeight.ObtenerModificadorNotNull(controller);
					neck = propModificables2.valoresMinimos.pinWeight.ObtenerModificadorNotNull(controller);
					chest = propModificables3.valoresMinimos.pinWeight.ObtenerModificadorNotNull(controller);
					spine = propModificables4.valoresMinimos.pinWeight.ObtenerModificadorNotNull(controller);
					hips = propModificables5.valoresMinimos.pinWeight.ObtenerModificadorNotNull(controller);
					thigsL = propModificables6.valoresMinimos.pinWeight.ObtenerModificadorNotNull(controller);
					thigsR = propModificables7.valoresMinimos.pinWeight.ObtenerModificadorNotNull(controller);
					break;
				case Tipo.minSpring:
					head = propModificables.valoresMinimos.muscleWeight.ObtenerModificadorNotNull(controller);
					neck = propModificables2.valoresMinimos.muscleWeight.ObtenerModificadorNotNull(controller);
					chest = propModificables3.valoresMinimos.muscleWeight.ObtenerModificadorNotNull(controller);
					spine = propModificables4.valoresMinimos.muscleWeight.ObtenerModificadorNotNull(controller);
					hips = propModificables5.valoresMinimos.muscleWeight.ObtenerModificadorNotNull(controller);
					thigsL = propModificables6.valoresMinimos.muscleWeight.ObtenerModificadorNotNull(controller);
					thigsR = propModificables7.valoresMinimos.muscleWeight.ObtenerModificadorNotNull(controller);
					break;
				default:
					throw new ArgumentOutOfRangeException(tipo.ToString());
				}
			}

			public bool AtZeroAll()
			{
				if (head.valor.valor == 0f && neck.valor.valor == 0f && chest.valor.valor == 0f && spine.valor.valor == 0f && hips.valor.valor == 0f && thigsL.valor.valor == 0f)
				{
					return thigsR.valor.valor == 0f;
				}
				return false;
			}

			public abstract void MoveTo(float target, float maxDelta);

			public abstract bool AtZero();

			public void SetAllToZero()
			{
				head.valor.valor = (neck.valor.valor = (chest.valor.valor = (spine.valor.valor = (hips.valor.valor = (thigsL.valor.valor = (thigsR.valor.valor = 0f))))));
			}

			public void SetAllToMax()
			{
				head.valor.valor = (neck.valor.valor = (chest.valor.valor = (spine.valor.valor = (hips.valor.valor = (thigsL.valor.valor = (thigsR.valor.valor = float.MaxValue))))));
			}

			public void Destroy()
			{
				head?.TryRemoverDeOwner();
				neck?.TryRemoverDeOwner();
				chest?.TryRemoverDeOwner();
				spine?.TryRemoverDeOwner();
				hips?.TryRemoverDeOwner();
				thigsL?.TryRemoverDeOwner();
				thigsR?.TryRemoverDeOwner();
			}
		}

		[Serializable]
		public class HeadMinPinsDePuppet : ModificadoresDePuppet
		{
			public override Tipo tipo => Tipo.minPin;

			public override void MoveTo(float target, float maxDelta)
			{
				head.valor.valor = Mathf.MoveTowards(head.valor.valor, target, maxDelta);
			}

			public override bool AtZero()
			{
				return head.valor.valor == 0f;
			}
		}

		[Serializable]
		public class HeadMinSpringDePuppet : ModificadoresDePuppet
		{
			public override Tipo tipo => Tipo.minSpring;

			public override void MoveTo(float target, float maxDelta)
			{
				chest.valor.valor = Mathf.MoveTowards(chest.valor.valor, target, maxDelta);
				spine.valor.valor = Mathf.MoveTowards(spine.valor.valor, target, maxDelta);
			}

			public override bool AtZero()
			{
				if (chest.valor.valor == 0f)
				{
					return spine.valor.valor == 0f;
				}
				return false;
			}
		}

		[Serializable]
		public class HipsMinPinsDePuppet : ModificadoresDePuppet
		{
			public override Tipo tipo => Tipo.minPin;

			public override void MoveTo(float target, float maxDelta)
			{
				hips.valor.valor = Mathf.MoveTowards(hips.valor.valor, target, maxDelta);
			}

			public override bool AtZero()
			{
				return hips.valor.valor == 0f;
			}
		}

		[Serializable]
		public class ThigsMinSpringDePuppet : ModificadoresDePuppet
		{
			public override Tipo tipo => Tipo.minSpring;

			public override void MoveTo(float target, float maxDelta)
			{
				thigsL.valor.valor = Mathf.MoveTowards(thigsL.valor.valor, target, maxDelta);
				thigsR.valor.valor = Mathf.MoveTowards(thigsR.valor.valor, target, maxDelta);
			}

			public override bool AtZero()
			{
				if (thigsL.valor.valor == 0f)
				{
					return thigsR.valor.valor == 0f;
				}
				return false;
			}
		}

		private const float maxDistanciaLocalEntrando = 0.4f;

		private const float maxDistanciaLocalSaliendo = 0.666f;

		public bool debugDraw;

		public bool debugDrawTrayectoria;

		public bool debugDrawMaxMinProfundidades;

		public Config config = new Config();

		[ReadOnlyUI]
		[SerializeField]
		private WorldEffectorOffsetComplejo m_effector;

		private ICharacterRespirador m_respirador;

		private IAnimatorCharacter m_char;

		private IBocaHole m_IBocaHole;

		private IVagHole m_IVagHole;

		private IAnusHole m_IAnusHole;

		private Action<Orden> m_AfterOralAtAccion;

		private Vector3 m_ChestPosition;

		private Vector3 m_ChestBocaOffset;

		private Vector3 m_HipsPosition;

		private Vector3 m_HipsVagOffset;

		private Vector3 m_HipsAnusOffset;

		private Vector3 m_BocaPlaneNormal;

		private Vector3 m_BocaPlanePoint;

		private Vector3 m_VagPlaneNormal;

		private Vector3 m_VagPlanePoint;

		private Vector3 m_AnusPlaneNormal;

		private Vector3 m_AnusPlanePoint;

		private Vector3 m_posicionDeBocaSinLookAtNiOralAt;

		private Vector3 m_posicionDeBocaConLookAtAndOralAt;

		private IAutoSexRangesGetter m_IAutoSexRangesGetter;

		[Header("Modificadores")]
		[SerializeField]
		private HeadMinPinsDePuppet m_HeadMinPinsDePuppet = new HeadMinPinsDePuppet();

		[SerializeField]
		private HeadMinSpringDePuppet m_HeadMinSpringDePuppet = new HeadMinSpringDePuppet();

		[SerializeField]
		private HipsMinPinsDePuppet m_HipsMinPinsDePuppet = new HipsMinPinsDePuppet();

		[SerializeField]
		private ThigsMinSpringDePuppet m_HipsMinSpringDePuppet = new ThigsMinSpringDePuppet();

		private PuppetMaster m_puppet;

		private IIKUpdater m_IIKUpdater;

		private static Func<Orden, bool> m_autoSexEsValidoDEFAULT = (Orden o) => true;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.lateUpdateAfterFinalIK;

		public override GlobalUpdater.UpdateType? updateEvent3 => GlobalUpdater.UpdateType.afterOralAt;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.fixedUpdate1;

		public override int cantidadMaximaEnCola => 0;

		protected override int cantidadDeEstados => 1;

		private event Action<ControlladorDeAutoSexV2> onAllIKsUpdated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_char = this.GetComponentEnRoot<IAnimatorCharacter>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
			m_respirador = this.GetComponentEnRoot<ICharacterRespirador>();
			if (m_respirador == null)
			{
				throw new ArgumentNullException("m_respirador", "m_respirador null reference.");
			}
			m_IIKUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_IIKUpdater == null)
			{
				throw new ArgumentNullException("m_IIKUpdater", "m_IIKUpdater null reference.");
			}
			m_AfterOralAtAccion = AfterOralAtAccion;
			m_effector = m_char.bodyAnimator.transform.CreateChild("EffectorDe_" + GetType().Name).gameObject.AddComponent<WorldEffectorOffsetComplejo>();
			m_effector.Init(IKLayerFlag.segundo, IKOrderFlag.primero, IKPassOrderFlag.primero);
			m_effector.modifying += M_effector_modifying;
			m_effector.usaBodyOffset = false;
			m_effector.usaLeftHandOffset = false;
			m_effector.usaRightHandOffset = false;
			m_effector.usaLeftFootOffset = false;
			m_effector.usaRightFootOffset = false;
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
			m_IVagHole = this.GetComponentEnRoot<IVagHole>();
			if (m_IVagHole == null)
			{
				throw new ArgumentNullException("m_IVagHole", "m_IVagHole null reference.");
			}
			m_IAnusHole = this.GetComponentEnRoot<IAnusHole>();
			if (m_IAnusHole == null)
			{
				throw new ArgumentNullException("m_IAnusHole", "m_IAnusHole null reference.");
			}
			m_IAutoSexRangesGetter = this.GetComponentEnRoot<IAutoSexRangesGetter>();
			if (m_IAutoSexRangesGetter == null)
			{
				throw new ArgumentNullException("m_IAutoSexRangesGetter", "m_IAutoSexRangesGetter null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_IIKUpdater.onAllIKsUpdated += M_IIKUpdater_onAllIKsUpdated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_IIKUpdater != null)
			{
				m_IIKUpdater.onAllIKsUpdated -= M_IIKUpdater_onAllIKsUpdated;
			}
		}

		private void M_IIKUpdater_onAllIKsUpdated(IIKUpdater obj)
		{
			this.onAllIKsUpdated?.Invoke(this);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			PuppetMusclePropMods componentEnRoot = this.GetComponentEnRoot<PuppetMusclePropMods>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("propMods", "propMods null reference.");
			}
			m_puppet = this.GetComponentEnRoot<PuppetMaster>();
			if (m_puppet == null)
			{
				throw new ArgumentNullException("m_puppet", "m_puppet null reference.");
			}
			m_HeadMinPinsDePuppet.Init(componentEnRoot, m_puppet, this);
			m_HeadMinSpringDePuppet.Init(componentEnRoot, m_puppet, this);
			m_HipsMinPinsDePuppet.Init(componentEnRoot, m_puppet, this);
			m_HipsMinSpringDePuppet.Init(componentEnRoot, m_puppet, this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_HeadMinPinsDePuppet?.Destroy();
			m_HeadMinSpringDePuppet?.Destroy();
			m_HipsMinPinsDePuppet?.Destroy();
			m_HipsMinSpringDePuppet?.Destroy();
		}

		private void AfterOralAtAccion(Orden orden)
		{
			orden.AfterOralAtAccion(this);
		}

		private void M_effector_modifying(TValleOffsetModifier obj)
		{
			m_ChestPosition = m_char.bones.chest.transform.position;
			m_ChestBocaOffset = m_IBocaHole.entrada.position - m_ChestPosition;
			m_HipsPosition = m_char.bones.hips.transform.position;
			m_HipsVagOffset = m_IVagHole.entrada.position - m_HipsPosition;
			m_HipsAnusOffset = m_IAnusHole.entrada.position - m_HipsPosition;
			m_BocaPlaneNormal = m_IBocaHole.worldOutHoleDirection;
			m_BocaPlanePoint = m_IBocaHole.entrada.position;
			m_VagPlaneNormal = m_IVagHole.worldOutHoleDirection;
			m_VagPlanePoint = m_IVagHole.entrada.position;
			m_AnusPlaneNormal = m_IAnusHole.worldOutHoleDirection;
			m_AnusPlanePoint = m_IAnusHole.entrada.position;
			_ = debugDrawTrayectoria;
		}

		public override void OnUpdateEvent2()
		{
			m_posicionDeBocaSinLookAtNiOralAt = m_IBocaHole.entrada.position;
		}

		public override void OnUpdateEvent3()
		{
			base.currentStado.EjecutarEnEjecutandose(m_AfterOralAtAccion);
		}

		protected override void ControllerUpdating()
		{
			m_posicionDeBocaConLookAtAndOralAt = m_IBocaHole.entrada.position;
		}

		public bool DoAutoSex(Func<Orden, bool> puedeSeguirEnAutoSex, float weight, ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante, int prioridad, ControllerPrioridadConfig priConfig, float duracion)
		{
			if (puedeSeguirEnAutoSex == null)
			{
				puedeSeguirEnAutoSex = m_autoSexEsValidoDEFAULT;
			}
			IHole hole;
			Muscle muscle;
			switch (estimulado)
			{
			case ParteDelCuerpoHumano.bocaInterno:
				hole = m_IBocaHole;
				muscle = m_puppet.GetMuscle(HumanBodyBones.Head);
				break;
			case ParteDelCuerpoHumano.vag:
				hole = m_IVagHole;
				muscle = m_puppet.GetMuscle(HumanBodyBones.Hips);
				break;
			case ParteDelCuerpoHumano.ano:
				hole = m_IAnusHole;
				muscle = m_puppet.GetMuscle(HumanBodyBones.Hips);
				break;
			default:
				throw new ArgumentOutOfRangeException(estimulado.ToString());
			}
			if (hole == null)
			{
				throw new ArgumentNullException("hole", "hole null reference.");
			}
			if (!hole.isPenetrated)
			{
				throw new NotSupportedException();
			}
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, 0, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola, inclusive: true))
			{
				return false;
			}
			if (PuedeAcumularseORevivir(ordenOcupandoSlot, out var ordenAReusar, priConfig, 0, out var tipoDeReUsoDeOrden) && ordenAReusar.estimulante == estimulante && ordenAReusar.estimulado == estimulado && ordenAReusar.hole == hole)
			{
				ordenAReusar.weight = weight;
				ordenAReusar.puedeSeguirEnAutoSex = puedeSeguirEnAutoSex;
				AcumularseORevivir(ordenAReusar, duracion, prioridad, tipoDeReUsoDeOrden);
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(puedeSeguirEnAutoSex, weight, hole, muscle, estimulado, estimulante, duracion, prioridad, priConfig);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		protected override ControlladorDeAutoSexV2 ObtenerUpdateData()
		{
			return this;
		}

		public override int ParseIndexToTipoId(int index)
		{
			return index;
		}

		public override int ParseTipoIdToindex(int tipoId)
		{
			return tipoId;
		}
	}
}
