using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.Globales.Updater;
using InterfaceFields;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands.GrabingScripts
{
	[RequireComponent(typeof(Interaccion))]
	public sealed class HandMaleGrabPenisHandler : AplicableBehaviour
	{
		[Serializable]
		public class GrabPoseData
		{
			[ConstraintType(typeof(IGrabPose), true)]
			[SerializeField]
			private UnityEngine.Object m_grabPose;

			[SerializeReference]
			private HumanHandBonesMappingTrio m_InitialToFinalMapping;

			[SerializeField]
			private float m_startTime;

			[SerializeField]
			private float m_toFinalPoseAssignGameTime;

			public IGrabPose grabPose
			{
				get
				{
					return m_grabPose as IGrabPose;
				}
				private set
				{
					m_grabPose = value as UnityEngine.Object;
				}
			}

			public void Start(HandMaleGrabPenisHandler handler, IGrabPose pose)
			{
				Clear(handler);
				if (pose != null)
				{
					grabPose = pose;
					grabPose.grabUpdated += OnPoseUpdated;
					grabPose.OnStart(out var timeToReachFinalPose);
					m_startTime = Time.time;
					m_toFinalPoseAssignGameTime = m_startTime + timeToReachFinalPose;
					grabPose.ObtenerPose(out var poseBones);
					m_InitialToFinalMapping = HumanHandBonesMappingTrio.Combine(handler.m_MassageBones, poseBones, handler.m_GrabBones);
				}
			}

			public void End(HandMaleGrabPenisHandler handler)
			{
				Clear(handler);
			}

			public void Clear(HandMaleGrabPenisHandler handler)
			{
				if (grabPose != null)
				{
					grabPose.grabUpdated -= OnPoseUpdated;
					grabPose.OnEnd();
				}
				grabPose = null;
				m_InitialToFinalMapping = null;
				m_toFinalPoseAssignGameTime = -1f;
			}

			public void OnHandlerUpdated(HandMaleGrabPenisHandler handler)
			{
			}

			private void OnPoseUpdated(IGrabPose obj)
			{
				float num = Mathf.InverseLerp(m_startTime, m_toFinalPoseAssignGameTime, Time.time).InOutPow(2f);
				m_InitialToFinalMapping.Map(num, num);
			}
		}

		[Serializable]
		public class MappingPar
		{
			[SerializeField]
			private Transform m_source;

			[SerializeField]
			private Transform m_target;

			public Transform source => m_source;

			public Transform target => m_target;

			public MappingPar(Transform Source, Transform Target)
			{
				if (Target == null)
				{
					throw new ArgumentNullException("someObject", "someObject null reference.");
				}
				if (Source == null)
				{
					throw new ArgumentNullException("Source", "Source null reference.");
				}
				m_source = Source;
				m_target = Target;
			}

			public void MapTowards(float maxDistanceDelta, float maxDegreesDelta)
			{
				m_target.SetPositionAndRotation(Vector3.MoveTowards(m_target.position, m_source.position, maxDistanceDelta), Quaternion.RotateTowards(m_target.rotation, m_source.rotation, maxDegreesDelta));
			}

			public void Map()
			{
				m_target.SetPositionAndRotation(m_source.position, m_source.rotation);
			}

			public void MapLocalTowards(float maxDistanceDelta, float maxDegreesDelta)
			{
				m_target.SetLocalPositionAndRotation(Vector3.MoveTowards(m_target.localPosition, m_source.localPosition, maxDistanceDelta), Quaternion.RotateTowards(m_target.localRotation, m_source.localRotation, maxDegreesDelta));
			}

			public void MapLocal()
			{
				m_target.SetLocalPositionAndRotation(m_source.localPosition, m_source.localRotation);
			}
		}

		[Serializable]
		public class MappingTrio
		{
			[SerializeField]
			private Transform m_initial;

			[SerializeField]
			private Transform m_final;

			[SerializeField]
			private Transform m_target;

			public Transform initial => m_initial;

			public Transform final => m_final;

			public Transform target => m_target;

			public MappingTrio(Transform Initial, Transform Final, Transform Target)
			{
				if (Target == null)
				{
					throw new ArgumentNullException("someObject", "someObject null reference.");
				}
				if (Initial == null)
				{
					throw new ArgumentNullException("Initial", "Initial null reference.");
				}
				if (Final == null)
				{
					throw new ArgumentNullException("Final", "Final null reference.");
				}
				m_initial = Initial;
				m_final = Final;
				m_target = Target;
			}

			public void Map(float positionWeight, float rotationWeight)
			{
				m_target.SetPositionAndRotation(Vector3.Lerp(m_initial.position, m_final.position, positionWeight), Quaternion.Slerp(m_initial.rotation, m_final.rotation, rotationWeight));
			}

			public void MapLocal(float positionWeight, float rotationWeight)
			{
				m_target.SetLocalPositionAndRotation(Vector3.Lerp(m_initial.localPosition, m_final.localPosition, positionWeight), Quaternion.Slerp(m_initial.localRotation, m_final.localRotation, rotationWeight));
			}
		}

		[Serializable]
		public class HumanHandBonesMappingPar : HumanHandBones<MappingPar>
		{
			public static HumanHandBonesMappingPar Combine(HumanHandBones<Transform> sources, HumanHandBones<Transform> targets)
			{
				return new HumanHandBonesMappingPar
				{
					hand = new MappingPar(sources.hand, targets.hand),
					thumbProximal = new MappingPar(sources.thumbProximal, targets.thumbProximal),
					thumbIntermediate = new MappingPar(sources.thumbIntermediate, targets.thumbIntermediate),
					thumbDistal = new MappingPar(sources.thumbDistal, targets.thumbDistal),
					indexProximal = new MappingPar(sources.indexProximal, targets.indexProximal),
					indexIntermediate = new MappingPar(sources.indexIntermediate, targets.indexIntermediate),
					indexDistal = new MappingPar(sources.indexDistal, targets.indexDistal),
					middleProximal = new MappingPar(sources.middleProximal, targets.middleProximal),
					middleIntermediate = new MappingPar(sources.middleIntermediate, targets.middleIntermediate),
					middleDistal = new MappingPar(sources.middleDistal, targets.middleDistal),
					ringProximal = new MappingPar(sources.ringProximal, targets.ringProximal),
					ringIntermediate = new MappingPar(sources.ringIntermediate, targets.ringIntermediate),
					ringDistal = new MappingPar(sources.ringDistal, targets.ringDistal),
					littleProximal = new MappingPar(sources.littleProximal, targets.littleProximal),
					littleIntermediate = new MappingPar(sources.littleIntermediate, targets.littleIntermediate),
					littleDistal = new MappingPar(sources.littleDistal, targets.littleDistal)
				};
			}

			public HumanHandBones<Transform> GetSources()
			{
				return new HumanHandBones<Transform>
				{
					hand = hand.source,
					thumbProximal = thumbProximal.source,
					thumbIntermediate = thumbIntermediate.source,
					thumbDistal = thumbDistal.source,
					indexProximal = indexProximal.source,
					indexIntermediate = indexIntermediate.source,
					indexDistal = indexDistal.source,
					middleProximal = middleProximal.source,
					middleIntermediate = middleIntermediate.source,
					middleDistal = middleDistal.source,
					ringProximal = ringProximal.source,
					ringIntermediate = ringIntermediate.source,
					ringDistal = ringDistal.source,
					littleProximal = littleProximal.source,
					littleIntermediate = littleIntermediate.source,
					littleDistal = littleDistal.source
				};
			}

			public HumanHandBones<Transform> GetTargets()
			{
				return new HumanHandBones<Transform>
				{
					hand = hand.target,
					thumbProximal = thumbProximal.target,
					thumbIntermediate = thumbIntermediate.target,
					thumbDistal = thumbDistal.target,
					indexProximal = indexProximal.target,
					indexIntermediate = indexIntermediate.target,
					indexDistal = indexDistal.target,
					middleProximal = middleProximal.target,
					middleIntermediate = middleIntermediate.target,
					middleDistal = middleDistal.target,
					ringProximal = ringProximal.target,
					ringIntermediate = ringIntermediate.target,
					ringDistal = ringDistal.target,
					littleProximal = littleProximal.target,
					littleIntermediate = littleIntermediate.target,
					littleDistal = littleDistal.target
				};
			}

			public void MapTowards(float maxDistanceDelta, float maxDegreesDelta)
			{
				hand.MapTowards(maxDistanceDelta, maxDegreesDelta);
				thumbProximal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				thumbIntermediate.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				thumbDistal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				indexProximal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				indexIntermediate.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				indexDistal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				middleProximal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				middleIntermediate.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				middleDistal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				ringProximal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				ringIntermediate.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				ringDistal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				littleProximal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				littleIntermediate.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
				littleDistal.MapLocalTowards(maxDistanceDelta, maxDegreesDelta);
			}

			public void Map()
			{
				hand.Map();
				thumbProximal.MapLocal();
				thumbIntermediate.MapLocal();
				thumbDistal.MapLocal();
				indexProximal.MapLocal();
				indexIntermediate.MapLocal();
				indexDistal.MapLocal();
				middleProximal.MapLocal();
				middleIntermediate.MapLocal();
				middleDistal.MapLocal();
				ringProximal.MapLocal();
				ringIntermediate.MapLocal();
				ringDistal.MapLocal();
				littleProximal.MapLocal();
				littleIntermediate.MapLocal();
				littleDistal.MapLocal();
			}
		}

		[Serializable]
		public class HumanHandBonesMappingTrio : HumanHandBones<MappingTrio>
		{
			public static HumanHandBonesMappingTrio Combine(HumanHandBones<Transform> initials, HumanHandBones<Transform> finals, HumanHandBones<Transform> targets)
			{
				return new HumanHandBonesMappingTrio
				{
					hand = new MappingTrio(initials.hand, finals.hand, targets.hand),
					thumbProximal = new MappingTrio(initials.thumbProximal, finals.thumbProximal, targets.thumbProximal),
					thumbIntermediate = new MappingTrio(initials.thumbIntermediate, finals.thumbIntermediate, targets.thumbIntermediate),
					thumbDistal = new MappingTrio(initials.thumbDistal, finals.thumbDistal, targets.thumbDistal),
					indexProximal = new MappingTrio(initials.indexProximal, finals.indexProximal, targets.indexProximal),
					indexIntermediate = new MappingTrio(initials.indexIntermediate, finals.indexIntermediate, targets.indexIntermediate),
					indexDistal = new MappingTrio(initials.indexDistal, finals.indexDistal, targets.indexDistal),
					middleProximal = new MappingTrio(initials.middleProximal, finals.middleProximal, targets.middleProximal),
					middleIntermediate = new MappingTrio(initials.middleIntermediate, finals.middleIntermediate, targets.middleIntermediate),
					middleDistal = new MappingTrio(initials.middleDistal, finals.middleDistal, targets.middleDistal),
					ringProximal = new MappingTrio(initials.ringProximal, finals.ringProximal, targets.ringProximal),
					ringIntermediate = new MappingTrio(initials.ringIntermediate, finals.ringIntermediate, targets.ringIntermediate),
					ringDistal = new MappingTrio(initials.ringDistal, finals.ringDistal, targets.ringDistal),
					littleProximal = new MappingTrio(initials.littleProximal, finals.littleProximal, targets.littleProximal),
					littleIntermediate = new MappingTrio(initials.littleIntermediate, finals.littleIntermediate, targets.littleIntermediate),
					littleDistal = new MappingTrio(initials.littleDistal, finals.littleDistal, targets.littleDistal)
				};
			}

			public void Map(float positionWeight, float rotationWeight)
			{
				hand.Map(positionWeight, rotationWeight);
				thumbProximal.MapLocal(positionWeight, rotationWeight);
				thumbIntermediate.MapLocal(positionWeight, rotationWeight);
				thumbDistal.MapLocal(positionWeight, rotationWeight);
				indexProximal.MapLocal(positionWeight, rotationWeight);
				indexIntermediate.MapLocal(positionWeight, rotationWeight);
				indexDistal.MapLocal(positionWeight, rotationWeight);
				middleProximal.MapLocal(positionWeight, rotationWeight);
				middleIntermediate.MapLocal(positionWeight, rotationWeight);
				middleDistal.MapLocal(positionWeight, rotationWeight);
				ringProximal.MapLocal(positionWeight, rotationWeight);
				ringIntermediate.MapLocal(positionWeight, rotationWeight);
				ringDistal.MapLocal(positionWeight, rotationWeight);
				littleProximal.MapLocal(positionWeight, rotationWeight);
				littleIntermediate.MapLocal(positionWeight, rotationWeight);
				littleDistal.MapLocal(positionWeight, rotationWeight);
			}
		}

		private HandControllerV2 m_handController;

		private HandPickController m_HandPickController;

		private Interaccion m_interaccion;

		[Obsolete("el dedos ik va en cada pose si es necesario", true)]
		private DedosIK m_DedosIK;

		[SerializeField]
		private HumanHandBones<Transform> m_MassageBones = new HumanHandBones<Transform>();

		[SerializeField]
		private HumanHandBones<Transform> m_GrabBones = new HumanHandBones<Transform>();

		[SerializeReference]
		private HumanHandBonesMappingPar m_MassageToGrabMapping;

		[ReadOnlyUI]
		[SerializeField]
		private GrabPoseData m_currentGrabPoseData = new GrabPoseData();

		[ReadOnlyUI]
		[SerializeField]
		private bool m_interactionStared;

		[ReadOnlyUI]
		[SerializeField]
		private InteractionTarget m_handMassageInteractionTarget;

		[ConstraintType(typeof(IGrabPose), true)]
		[SerializeField]
		private UnityEngine.Object m_grabPoseDEBUG;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update3;

		private IGrabPose grabPoseDEBUG
		{
			get
			{
				return m_grabPoseDEBUG as IGrabPose;
			}
			set
			{
				m_grabPoseDEBUG = value as UnityEngine.Object;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_interaccion = GetComponent<Interaccion>();
			m_handController = this.GetComponentEnRoot<HandControllerV2>();
			if (m_handController == null)
			{
				throw new ArgumentNullException("m_handController", "m_handController null reference.");
			}
			m_HandPickController = this.GetComponentEnRoot<HandPickController>();
			if (m_HandPickController == null)
			{
				throw new ArgumentNullException("m_HandPickController", "m_HandPickController null reference.");
			}
			m_MassageToGrabMapping = HumanHandBonesMappingPar.Combine(m_MassageBones, m_GrabBones);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_interaccion.comenzada += M_interaccion_comenzada;
			m_interaccion.terminada += M_interaccion_terminada;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_interaccion)
			{
				m_interaccion.comenzada -= M_interaccion_comenzada;
				m_interaccion.terminada -= M_interaccion_terminada;
			}
			if (m_HandPickController != null)
			{
				m_HandPickController.r.canPick = true;
			}
			Stop();
		}

		public void Grab(IGrabPose pose)
		{
			m_MassageToGrabMapping.Map();
			m_currentGrabPoseData.Start(this, pose);
			m_interaccion.ForzarEjecucion(-1f, float.MaxValue, 1f, 1f, terminarDeInmediatoEjecutandosen: true, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
		}

		public void Stop()
		{
			if (base.isAwaken)
			{
				if (m_interaccion.ejecutandose)
				{
					m_interaccion.Detener();
				}
				m_currentGrabPoseData.End(this);
			}
		}

		private void M_interaccion_comenzada(Interaccion obj)
		{
			m_interactionStared = true;
			if (m_HandPickController != null)
			{
				m_HandPickController.r.canPick = false;
			}
		}

		private void M_interaccion_terminada(Interaccion obj)
		{
			m_interactionStared = false;
			if (m_HandPickController != null)
			{
				m_HandPickController.r.canPick = true;
			}
		}

		public override void OnUpdateEvent1()
		{
			if (!m_handController.enabled || m_handController.tipoDePose != HandTipoDePose.massage)
			{
				Stop();
			}
			else if (m_interactionStared && m_interaccion.ejecutandose)
			{
				m_currentGrabPoseData.OnHandlerUpdated(this);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Start Pose Debug",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Grab(grabPoseDEBUG);
		}
	}
}
