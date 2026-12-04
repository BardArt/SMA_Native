using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex
{
	[Obsolete("usar version 2")]
	public class ControlladorDeAutoSexOral : ControllerColaDePrioridadBase<ControlladorDeAutoSexOral.Stado, ControlladorDeAutoSexOral.Orden, ControlladorDeAutoSexOral.Colas, ControlladorDeAutoSexOral, int>
	{
		public delegate RangeValueV2 GetRangeDeTolerancia(ParteQuePuedeEstimular estimulante);

		[Serializable]
		public class EffectorConfig
		{
			[Tooltip("false para usar direccion chesst forward")]
			public bool usarDirToPenisRoot = true;

			public float maxVelocidadEffector = 0.2f;

			public float entrandoMaxLocalMagnitudEffector = 0.2f;

			public float saliendoMaxLocalMagnitudEffector = 0.4f;

			public float minVelModPorLimites = 0.333f;

			public float velModPorLimitesOutPower = 2f;

			public float maxVelModPorInverseDot = 3f;

			public float penisRootOffset = -0.2f;

			public float penisLenghtOffset = -0.2f;

			public float overridingPositionWieghtVelocity = 0.5f;
		}

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public enum EstadoDeProfunidad
			{
				inMovil,
				entrado,
				saliendo
			}

			public bool canzada;

			public float weight;

			public ParteQuePuedeEstimular parte;

			private GetRangeDeTolerancia m_toleranciaVelocidad;

			private GetRangeDeTolerancia m_toleranciaProfundidad;

			[ReadOnlyUI]
			[SerializeField]
			private float m_worldLastDeep;

			[ReadOnlyUI]
			[SerializeField]
			private float m_minWorldPenetration;

			[ReadOnlyUI]
			[SerializeField]
			private float m_maxWorldPenetration;

			[ReadOnlyUI]
			[SerializeField]
			private EstadoDeProfunidad m_EstadoDeProfunidad;

			[ReadOnlyUI]
			[SerializeField]
			private float m_tiempoEnCurrentEstado;

			[ReadOnlyUI]
			[SerializeField]
			private float m_worldPolarizedCurrentVelocity;

			[ReadOnlyUI]
			[SerializeField]
			private float m_worldCurrentVelocity;

			[ReadOnlyUI]
			[SerializeField]
			private float m_worldTargetVelocity;

			[ReadOnlyUI]
			[SerializeField]
			private float m_rangeWeightVelocity;

			[ReadOnlyUI]
			[SerializeField]
			private float m_velocidadModShouldersPorInvertedDot;

			[ReadOnlyUI]
			[SerializeField]
			private float m_velocidadModShouldersPorCercaLimites;

			[ReadOnlyUI]
			[SerializeField]
			private float m_velocidadModShoulders;

			[ReadOnlyUI]
			[SerializeField]
			private float m_timeNotPenetrated;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_wasWellPenetrated;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_wasMaxDeep;

			[SerializeField]
			private float m_PenisOffsetEntrando;

			[SerializeField]
			private float m_PenisOffsetSaliendo;

			[ReadOnlyUI]
			[SerializeField]
			private RangeValueV2 velRange;

			[ReadOnlyUI]
			[SerializeField]
			private RangeValueV2 proRange;

			private CoolDown coolDown = new CoolDown(0.25f);

			public Orden(float Weight, ParteQuePuedeEstimular Parte, GetRangeDeTolerancia toleranciaVelocidad, GetRangeDeTolerancia toleranciaProfundidad, float duracion, int prioridad, ControllerPrioridadConfig priConfig)
				: base(0, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				parte = Parte;
				m_toleranciaVelocidad = toleranciaVelocidad;
				m_toleranciaProfundidad = toleranciaProfundidad;
				weight = Weight;
			}

			protected override void OnStart(ControlladorDeAutoSexOral dataUpdate)
			{
				m_wasMaxDeep = false;
				m_wasWellPenetrated = true;
				m_PenisOffsetSaliendo = dataUpdate.effectorConfig.penisLenghtOffset;
				m_PenisOffsetEntrando = dataUpdate.effectorConfig.penisRootOffset;
				dataUpdate.m_effector.leftShoulderOverridenWeight = (dataUpdate.m_effector.rightShoulderOverridenWeight = 0f);
				float worldScale = dataUpdate.m_hole.worldScale;
				m_worldPolarizedCurrentVelocity = (m_worldCurrentVelocity = (dataUpdate.m_hole.GetComponent<HolePointsDataCollector>()?.stepData.localHoleDeepVelocity).GetValueOrDefault() * worldScale);
				m_worldLastDeep = dataUpdate.m_hole.estadoDePuntos.actualLocal.penetratedDepthLocalInternals * worldScale;
				m_EstadoDeProfunidad = EstadoDeProfunidad.entrado;
				dataUpdate.m_effector.velocity = ((parte == ParteQuePuedeEstimular.dedo) ? (dataUpdate.effectorConfig.maxVelocidadEffector * 0.333f) : dataUpdate.effectorConfig.maxVelocidadEffector);
			}

			protected override bool UpdateOrden(ControlladorDeAutoSexOral dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				bool isPenetrated = dataUpdate.m_hole.isPenetrated;
				if (!isPenetrated && esPrimerUpdate)
				{
					return false;
				}
				if (dataUpdate.m_respirador.canzado)
				{
					canzada = true;
				}
				if (canzada && dataUpdate.m_respirador.descanzado)
				{
					canzada = false;
				}
				if (!isPenetrated)
				{
					m_timeNotPenetrated += base.estadoDeltaTime;
				}
				else
				{
					m_timeNotPenetrated = 0f;
				}
				if (m_timeNotPenetrated > dataUpdate.maxTimeNonPenetrated)
				{
					m_timeNotPenetrated = 0f;
					return false;
				}
				try
				{
					IPene pene = ((!isPenetrated) ? null : dataUpdate.m_hole.penetraciones.currentHits.primero.penis);
					float worldScale = dataUpdate.m_hole.worldScale;
					if (!esPrimerUpdate)
					{
						float num = dataUpdate.m_hole.estadoDePuntos.actualLocal.penetratedDepthLocalInternals * worldScale;
						m_worldPolarizedCurrentVelocity = (num - m_worldLastDeep) / base.estadoDeltaTime;
						m_worldCurrentVelocity = Mathf.Abs(m_worldPolarizedCurrentVelocity);
						float num2 = MathfExtension.InverseLerpUnclamped(m_minWorldPenetration, m_maxWorldPenetration, m_worldLastDeep);
						float num3 = MathfExtension.InverseLerpUnclamped(m_minWorldPenetration, m_maxWorldPenetration, num);
						m_rangeWeightVelocity = Mathf.Abs(num3 - num2) / base.estadoDeltaTime;
						if (m_rangeWeightVelocity >= dataUpdate.rangeWeightVelThresholdToResetStateTime)
						{
							m_tiempoEnCurrentEstado = 0f;
						}
						else
						{
							m_tiempoEnCurrentEstado += base.estadoDeltaTime;
						}
						m_worldLastDeep = num;
					}
					if (isPenetrated && (esPrimerUpdate || !coolDown.isOn))
					{
						velRange = m_toleranciaVelocidad(parte);
						proRange = m_toleranciaProfundidad(parte);
						coolDown.Apply();
						if (Mathf.Abs(proRange.min - proRange.max) < 0.005f)
						{
							return false;
						}
					}
					if (canzada)
					{
						m_worldTargetVelocity = Mathf.Lerp(velRange.min, velRange.max, Mathf.Lerp(dataUpdate.canzadaMinRange, dataUpdate.canzadaMaxRange, weight)) * worldScale;
					}
					else
					{
						m_worldTargetVelocity = Mathf.Lerp(velRange.min, velRange.max, Mathf.Lerp(dataUpdate.descanzadaMinRange, dataUpdate.descanzadaMaxRange, weight)) * worldScale;
					}
					m_minWorldPenetration = Mathf.Lerp(proRange.min, proRange.max, Mathf.Lerp(dataUpdate.minProfundidadMinRange, dataUpdate.minProfundidadMaxRange, weight));
					m_maxWorldPenetration = Mathf.Lerp(proRange.min, proRange.max, Mathf.Lerp(dataUpdate.maxProfundidadMinRange, dataUpdate.maxProfundidadMaxRange, weight));
					float max = (pene?.worldLength ?? 10f) / worldScale;
					m_maxWorldPenetration = Mathf.Clamp(m_maxWorldPenetration, m_minWorldPenetration, max);
					m_maxWorldPenetration = Mathf.Clamp(m_maxWorldPenetration * worldScale, 0.002f * worldScale, float.MaxValue);
					m_minWorldPenetration = Mathf.Clamp(m_minWorldPenetration * worldScale, 0.001f * worldScale, m_maxWorldPenetration);
					EstadoDeProfunidad estadoDeProfunidad = m_EstadoDeProfunidad;
					UpdateEstadoDeProfunidad(dataUpdate, worldScale, m_minWorldPenetration, m_maxWorldPenetration, pene);
					bool estadoCambio = estadoDeProfunidad != m_EstadoDeProfunidad;
					UpdateShoulders(dataUpdate, worldScale, pene, m_worldTargetVelocity, m_worldCurrentVelocity, estadoCambio);
					_ = dataUpdate.debugDraw;
					return true;
				}
				catch (Exception exception)
				{
					Debug.LogException(exception, dataUpdate);
					return false;
				}
			}

			private void UpdateEstadoDeProfunidad(ControlladorDeAutoSexOral dataUpdate, float charScale, float minWorldPenetration, float maxWorldPenetration, IPene pene)
			{
				bool num = pene != null;
				float profundidadInternalsLocalActual = dataUpdate.m_hole.profundidadInternalsLocalActual;
				bool flag = profundidadInternalsLocalActual >= proRange.max;
				float num2 = m_worldPolarizedCurrentVelocity * base.estadoDeltaTime;
				float num3 = (num ? pene.penetratingLengthMod : 0f);
				float profundidadVirtualUnClampWeigth = dataUpdate.m_hole.profundidadVirtualUnClampWeigth;
				bool flag2 = num && profundidadInternalsLocalActual >= 0.005f;
				float num4 = dataUpdate.m_hole.maxProfundidadVirtualLocal * charScale;
				float num5 = m_worldLastDeep + num2;
				flag = flag || num5 >= maxWorldPenetration;
				bool flag3 = false;
				bool flag4 = false;
				if (m_wasWellPenetrated != flag2)
				{
					if (!flag2)
					{
						m_PenisOffsetSaliendo -= 0.05f;
					}
					m_wasWellPenetrated = flag2;
				}
				if (m_wasMaxDeep != flag)
				{
					if (flag)
					{
						m_PenisOffsetEntrando -= 0.0075f;
						m_PenisOffsetSaliendo += 0.0075f;
					}
					m_wasMaxDeep = flag;
				}
				m_velocidadModShouldersPorCercaLimites = 1f;
				if (num)
				{
					if (m_tiempoEnCurrentEstado > dataUpdate.maxTimeOnAState)
					{
						if (m_EstadoDeProfunidad == EstadoDeProfunidad.entrado)
						{
							m_EstadoDeProfunidad = EstadoDeProfunidad.saliendo;
							if (!flag)
							{
								m_PenisOffsetEntrando += 0.1f;
							}
						}
						else if (m_EstadoDeProfunidad == EstadoDeProfunidad.saliendo)
						{
							m_EstadoDeProfunidad = EstadoDeProfunidad.entrado;
							m_PenisOffsetSaliendo += 0.05f;
						}
						m_tiempoEnCurrentEstado = 0f;
					}
					else if (num5 >= maxWorldPenetration)
					{
						m_EstadoDeProfunidad = EstadoDeProfunidad.saliendo;
					}
					else if (num5 <= minWorldPenetration)
					{
						m_EstadoDeProfunidad = EstadoDeProfunidad.entrado;
					}
					else if (profundidadVirtualUnClampWeigth >= dataUpdate.maxHoleProfundidad)
					{
						flag4 = true;
						m_EstadoDeProfunidad = EstadoDeProfunidad.saliendo;
					}
					else if (profundidadVirtualUnClampWeigth <= dataUpdate.minHoleProfundidad)
					{
						flag4 = true;
						m_EstadoDeProfunidad = EstadoDeProfunidad.entrado;
					}
					else if (num3 >= dataUpdate.maxPenisProfundidad)
					{
						flag3 = true;
						m_EstadoDeProfunidad = EstadoDeProfunidad.saliendo;
					}
					else if (num3 <= dataUpdate.minPenisProfundidad)
					{
						flag3 = true;
						m_EstadoDeProfunidad = EstadoDeProfunidad.entrado;
					}
				}
				else
				{
					m_EstadoDeProfunidad = EstadoDeProfunidad.entrado;
				}
				m_velocidadModShouldersPorCercaLimites = Mathf.Min(m_velocidadModShouldersPorCercaLimites, CalculeVelModPorLimites(dataUpdate, m_EstadoDeProfunidad, minWorldPenetration, maxWorldPenetration, num5, dataUpdate.effectorConfig.velModPorLimitesOutPower, dataUpdate.effectorConfig.minVelModPorLimites));
				if (num)
				{
					float worldLength = pene.worldLength;
					bool num6 = num4 <= worldLength;
					if (num6 || flag4)
					{
						m_velocidadModShouldersPorCercaLimites = Mathf.Min(m_velocidadModShouldersPorCercaLimites, CalculeVelModPorLimites(dataUpdate, m_EstadoDeProfunidad, dataUpdate.minHoleProfundidad, dataUpdate.maxHoleProfundidad, profundidadVirtualUnClampWeigth, dataUpdate.effectorConfig.velModPorLimitesOutPower, dataUpdate.effectorConfig.minVelModPorLimites));
					}
					if (!num6 || flag3)
					{
						m_velocidadModShouldersPorCercaLimites = Mathf.Min(m_velocidadModShouldersPorCercaLimites, CalculeVelModPorLimites(dataUpdate, m_EstadoDeProfunidad, dataUpdate.minPenisProfundidad, dataUpdate.maxPenisProfundidad, num3, dataUpdate.effectorConfig.velModPorLimitesOutPower, dataUpdate.effectorConfig.minVelModPorLimites));
					}
				}
			}

			private static float CalculeVelModPorLimites(ControlladorDeAutoSexOral dataUpdate, EstadoDeProfunidad estadoDeProfunidad, float minLimite, float maxLimite, float currentValue, float outPower, float minMod)
			{
				float x = MathfExtension.InverseLerpAlMedio(minLimite, (minLimite + maxLimite) / 2f, maxLimite, currentValue);
				x = x.OutPow(outPower);
				return Mathf.Lerp(minMod, 1f, x);
			}

			private static float CalculeVelModPorLimitesV2(ControlladorDeAutoSexOral dataUpdate, EstadoDeProfunidad estadoDeProfunidad, float minLimite, float maxLimite, float currentValue, float outPower, float minMod)
			{
				return estadoDeProfunidad switch
				{
					EstadoDeProfunidad.inMovil => 1f, 
					EstadoDeProfunidad.entrado => CalculeVelModPorLimitesV2(dataUpdate, maxLimite, minLimite, currentValue, outPower, minMod), 
					EstadoDeProfunidad.saliendo => CalculeVelModPorLimitesV2(dataUpdate, minLimite, maxLimite, currentValue, outPower, minMod), 
					_ => throw new ArgumentOutOfRangeException(estadoDeProfunidad.ToString()), 
				};
			}

			private static float CalculeVelModPorLimitesV2(ControlladorDeAutoSexOral dataUpdate, float minLimite, float maxLimite, float currentValue, float outPower, float minMod)
			{
				float x = Mathf.InverseLerp(minLimite, maxLimite, currentValue);
				x = x.OutPow(outPower);
				return Mathf.Lerp(minMod, 1f, x);
			}

			private void UpdateShoulders(ControlladorDeAutoSexOral dataUpdate, float scala, IPene pene, float worldTargetVelocityShoulder, float worldCurrentVelocityShoulder, bool estadoCambio)
			{
				float num;
				Vector3 target;
				if (pene != null)
				{
					Vector3 chestPosition = dataUpdate.m_chestPosition;
					Vector3 chestForward = dataUpdate.m_chestForward;
					Vector3 vector = (dataUpdate.effectorConfig.usarDirToPenisRoot ? (pene.root.position - chestPosition) : dataUpdate.m_chestForward);
					Vector3 offsetChestBoca = dataUpdate.m_OffsetChestBoca;
					if (m_EstadoDeProfunidad == EstadoDeProfunidad.inMovil)
					{
						num = 0f;
						target = dataUpdate.m_effector.currentLeftShoulderOffset;
					}
					else
					{
						Vector3 rootDefaultForwardWorldDirection = pene.rootDefaultForwardWorldDirection;
						Vector3 centerOfMassForwardDirection = pene.GetRootOwner().centerOfMassForwardDirection;
						float value = Vector3.Angle(-chestForward, centerOfMassForwardDirection);
						float t = Mathf.InverseLerp(60f, 0f, value).OutPow(4f);
						Vector3 normalized = (-vector + rootDefaultForwardWorldDirection).normalized;
						Vector3 vector2 = Quaternion.Lerp(Quaternion.LookRotation((dataUpdate.m_bocaEntradaPosition - pene.root.position).normalized), Quaternion.LookRotation(normalized), t) * Vector3.forward;
						_ = dataUpdate.debugDraw;
						float num2 = pene.worldLengthFromUnderSkin - pene.worldLength;
						float num4;
						Vector3 vector3;
						switch (m_EstadoDeProfunidad)
						{
						case EstadoDeProfunidad.entrado:
						{
							float num5 = pene.worldLength * m_PenisOffsetEntrando;
							num4 = dataUpdate.effectorConfig.entrandoMaxLocalMagnitudEffector + num5;
							num = 1f;
							vector3 = pene.root.position + -vector2 * (num5 - num2);
							if (!dataUpdate.debugDraw)
							{
							}
							break;
						}
						case EstadoDeProfunidad.saliendo:
						{
							float num3 = pene.worldLength * (1f + m_PenisOffsetSaliendo);
							num4 = dataUpdate.effectorConfig.saliendoMaxLocalMagnitudEffector + (num3 - pene.worldLength);
							num3 += num2 * (1f + m_PenisOffsetSaliendo);
							num = -1f;
							vector3 = pene.root.position + vector2 * num3;
							if (!dataUpdate.debugDraw)
							{
							}
							break;
						}
						default:
							throw new ArgumentOutOfRangeException(m_EstadoDeProfunidad.ToString());
						}
						vector3 -= offsetChestBoca;
						_ = dataUpdate.debugDraw;
						target = vector3 - chestPosition;
						target = target.ClampMagnitud(0f, num4 * scala);
					}
				}
				else
				{
					target = Vector3.zero;
					num = 0f;
				}
				float target2 = 1f;
				if (m_rangeWeightVelocity < dataUpdate.rangeWeightVelThresholdToResetStateTime * 0.5f || num * m_worldPolarizedCurrentVelocity < 0f)
				{
					target2 = dataUpdate.effectorConfig.maxVelModPorInverseDot;
				}
				m_velocidadModShouldersPorInvertedDot = Mathf.MoveTowards(m_velocidadModShouldersPorInvertedDot, target2, base.estadoDeltaTime * dataUpdate.effectorConfig.maxVelModPorInverseDot * 5f);
				dataUpdate.m_effector.leftShoulderOverridenWeight = (dataUpdate.m_effector.rightShoulderOverridenWeight = Mathf.MoveTowards(dataUpdate.m_effector.leftShoulderOverridenWeight, 1f, base.estadoDeltaTime * dataUpdate.effectorConfig.overridingPositionWieghtVelocity));
				m_velocidadModShoulders = Mathf.Clamp(m_velocidadModShouldersPorInvertedDot * m_velocidadModShouldersPorCercaLimites, 0.0001f, float.MaxValue);
				dataUpdate.m_effector.velocity = ((parte == ParteQuePuedeEstimular.dedo) ? (dataUpdate.effectorConfig.maxVelocidadEffector * 0.333f) : dataUpdate.effectorConfig.maxVelocidadEffector);
				dataUpdate.m_effector.leftShoulderOffset = (dataUpdate.m_effector.rightShoulderOffset = Vector3.MoveTowards(dataUpdate.m_effector.leftShoulderOffset, target, worldTargetVelocityShoulder * base.estadoDeltaTime * m_velocidadModShoulders));
			}

			private void UpdateNeck()
			{
			}

			protected override void OnDetenidaPorUsuario(ControlladorDeAutoSexOral dataUpdate)
			{
			}

			protected override bool OnTerminando(ControlladorDeAutoSexOral dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				dataUpdate.m_effector.leftShoulderOverridenWeight = (dataUpdate.m_effector.rightShoulderOverridenWeight = Mathf.MoveTowards(dataUpdate.m_effector.leftShoulderOverridenWeight, 0f, base.estadoDeltaTime * dataUpdate.effectorConfig.overridingPositionWieghtVelocity));
				return dataUpdate.m_effector.leftShoulderOverridenWeight == 0f;
			}

			protected override void OnTerminada(ControlladorDeAutoSexOral dataUpdate, bool abruptamente)
			{
				m_PenisOffsetSaliendo = (m_PenisOffsetEntrando = 0f);
				dataUpdate.m_effector.leftShoulderOffset = (dataUpdate.m_effector.rightShoulderOffset = Vector3.zero);
				dataUpdate.m_effector.velocity = ((parte == ParteQuePuedeEstimular.dedo) ? (dataUpdate.effectorConfig.maxVelocidadEffector * 0.333f) : dataUpdate.effectorConfig.maxVelocidadEffector);
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		[ReadOnlyUI]
		[SerializeField]
		private WorldEffectorOffsetComplejo m_effector;

		private BoneStretchedChain m_hole;

		private IAnimatorCharacter m_char;

		private ICharacterRespirador m_respirador;

		public bool debugDraw;

		public float rangeWeightVelThresholdToResetStateTime = 0.333f;

		public float maxTimeOnAState = 0.2f;

		public float maxTimeNonPenetrated = 3f;

		public EffectorConfig effectorConfig = new EffectorConfig();

		[Header("Rangos Por AI")]
		[Range(0f, 1f)]
		public float minProfundidadMinRange = 0.25f;

		[Range(0f, 1f)]
		public float minProfundidadMaxRange = 0.2f;

		[Range(0f, 1f)]
		public float maxProfundidadMinRange = 0.65f;

		[Range(0f, 1f)]
		public float maxProfundidadMaxRange = 0.725f;

		[Header("Rangos Por Holes/Pene")]
		[Range(0f, 1f)]
		public float minHoleProfundidad = 0.1f;

		[Range(0f, 1f)]
		public float maxHoleProfundidad = 0.9f;

		[Range(0f, 1f)]
		public float minPenisProfundidad = 0.1f;

		[Range(0f, 1f)]
		public float maxPenisProfundidad = 0.9f;

		[Header("Dif En Vel Por Ai Segun Oxigeno")]
		[Range(0f, 1f)]
		public float canzadaMinRange = 0.22f;

		[Range(0f, 1f)]
		public float canzadaMaxRange = 0.33f;

		[Range(0f, 1f)]
		public float descanzadaMinRange = 0.44f;

		[Range(0f, 1f)]
		public float descanzadaMaxRange = 0.75f;

		private Vector3 m_chestPosition;

		private Vector3 m_bocaEntradaPosition;

		private Vector3 m_chestForward;

		private Vector3 m_OffsetChestBoca;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.afterOralAt;

		public override int cantidadMaximaEnCola => 0;

		protected override int cantidadDeEstados => 1;

		public BoneStretchedChain bocaHole => m_hole;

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
			m_effector = m_char.bodyAnimator.transform.CreateChild("EffectorDe_" + GetType().Name).gameObject.AddComponent<WorldEffectorOffsetComplejo>();
			m_effector.Init(IKLayerFlag.primero, IKOrderFlag.primero, IKPassOrderFlag.ultimo);
			m_effector.modifying += M_effector_modifying;
			m_hole = m_char.GetComponentInChildren<BocaHole>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
		}

		private void M_effector_modifying(TValleOffsetModifier obj)
		{
			m_chestPosition = m_char.bones.chest.transform.position;
			m_bocaEntradaPosition = m_char.bones.bocaEntrada.transform.position;
			m_chestForward = m_char.bones.chest.currentForward;
			m_OffsetChestBoca = m_hole.entrada.position - m_chestPosition;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_effector)
			{
				m_effector.modifying -= M_effector_modifying;
				UnityEngine.Object.Destroy(m_effector.gameObject);
			}
		}

		public bool DoAutoSex(float weight, ParteQuePuedeEstimular parte, GetRangeDeTolerancia toleranciaVelocidad, GetRangeDeTolerancia toleranciaProfundidad, int prioridad, ControllerPrioridadConfig priConfig, float duracion)
		{
			if (!m_hole.isPenetrated)
			{
				throw new NotSupportedException();
			}
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, 0, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola, inclusive: true))
			{
				return false;
			}
			if (PuedeAcumularseORevivir(ordenOcupandoSlot, out var ordenAReusar, priConfig, 0, out var tipoDeReUsoDeOrden) && ordenAReusar.parte == parte)
			{
				ordenAReusar.weight = weight;
				AcumularseORevivir(ordenAReusar, duracion, prioridad, tipoDeReUsoDeOrden);
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(weight, parte, toleranciaVelocidad, toleranciaProfundidad, duracion, prioridad, priConfig);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		protected override ControlladorDeAutoSexOral ObtenerUpdateData()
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
