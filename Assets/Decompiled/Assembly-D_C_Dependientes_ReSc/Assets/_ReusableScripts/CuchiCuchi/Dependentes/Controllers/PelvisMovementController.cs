using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.FinalIK;
using UnityEngine;
using com.ootii.Actors;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public sealed class PelvisMovementController : AplicableBehaviour
	{
		[Serializable]
		public class BendTarget
		{
			[Range(0f, 1f)]
			public float weight;

			[Range(-45f, 45f)]
			public float angle;

			private float smoothAngleAngle;

			private Animator m_Animator;

			[ReadOnlyUI]
			[SerializeField]
			private HumanBodyBones m_humanBodyBone;

			[ReadOnlyUI]
			[SerializeField]
			private HumanBodyBones m_prevHumanBodyBone;

			[ReadOnlyUI]
			[SerializeField]
			private Transform bone;

			[ReadOnlyUI]
			[SerializeField]
			private Transform prevBone;

			private IKEffector efector;

			[ReadOnlyUI]
			[SerializeField]
			private Vector3 yAxis;

			[ReadOnlyUI]
			[SerializeField]
			private Quaternion currentRotation;

			public float turnOnSmoothTime = 0.15f;

			public float turnOffSmoothTime = 1f;

			private float vel;

			private float velangle;

			public Animator animator => m_Animator;

			public HumanBodyBones humanBodyBone => m_humanBodyBone;

			public HumanBodyBones prevHumanBodyBone => m_prevHumanBodyBone;

			public void Init(Animator animator, HumanBodyBones humanBodyBone, HumanBodyBones prevHumanBodyBone, IKEffector efector)
			{
				if (animator == null)
				{
					throw new ArgumentNullException("animator", "animator null reference.");
				}
				if (efector == null)
				{
					throw new ArgumentNullException("efector", "efector null reference.");
				}
				m_Animator = animator;
				this.efector = efector;
				m_humanBodyBone = humanBodyBone;
				m_prevHumanBodyBone = prevHumanBodyBone;
				bone = animator.GetBoneTransform(humanBodyBone);
				prevBone = animator.GetBoneTransform(prevHumanBodyBone);
				yAxis = bone.InverseTransformPoint(prevBone.position);
				float num = Vector3.Angle(Vector3.right, yAxis);
				float num2 = Vector3.Angle(-Vector3.right, yAxis);
				float num3 = Vector3.Angle(Vector3.up, yAxis);
				float num4 = Vector3.Angle(-Vector3.up, yAxis);
				float num5 = Vector3.Angle(Vector3.forward, yAxis);
				float num6 = Vector3.Angle(-Vector3.forward, yAxis);
				float num7 = Mathf.Min(num, num2, num3, num4, num5, num6);
				if (num == num7)
				{
					yAxis = Vector3.right;
				}
				if (num2 == num7)
				{
					yAxis = -Vector3.right;
				}
				if (num3 == num7)
				{
					yAxis = Vector3.up;
				}
				if (num4 == num7)
				{
					yAxis = -Vector3.up;
				}
				if (num5 == num7)
				{
					yAxis = Vector3.forward;
				}
				if (num6 == num7)
				{
					yAxis = -Vector3.forward;
				}
			}

			public void OnIkRead()
			{
				currentRotation = bone.rotation;
				if (weight < 0.001f)
				{
					efector.rotationWeight = 0f;
				}
				else
				{
					efector.rotationWeight = weight;
				}
				UpdateEffector();
			}

			public void UpdateEffector()
			{
				smoothAngleAngle = Mathf.SmoothDamp(smoothAngleAngle, angle, ref velangle, turnOnSmoothTime);
				if (Mathf.Abs(angle) < 0.001f && Mathf.Abs(smoothAngleAngle) < 0.05f)
				{
					smoothAngleAngle = 0f;
					velangle = 0f;
				}
				efector.rotation = currentRotation * Quaternion.AngleAxis(smoothAngleAngle, yAxis);
			}

			public void SmoothToWeight(float targetWeight)
			{
				targetWeight = Mathf.Clamp01(targetWeight);
				if (Mathf.Approximately(weight, targetWeight))
				{
					weight = targetWeight;
					vel = 0f;
					return;
				}
				float smooth = ((targetWeight > weight) ? turnOnSmoothTime : Mathf.Min(turnOffSmoothTime, 0.05f));
				weight = Mathf.SmoothDamp(weight, targetWeight, ref vel, smooth);
				if (targetWeight <= 0f && weight < 0.005f)
				{
					weight = 0f;
					vel = 0f;
				}
			}

			public void SmoothTurnOn()
			{
				if (weight != 1f)
				{
					weight = Mathf.SmoothDamp(weight, 1f, ref vel, turnOnSmoothTime);
				}
			}

			public void SmoothTurnOff()
			{
				if (weight != 0f)
				{
					weight = Mathf.SmoothDamp(weight, 0f, ref vel, turnOffSmoothTime);
				}
			}
		}

		[Serializable]
		public class LegApertureCalcule
		{
			public bool use;

			[Range(0f, 1f)]
			public float yPercentToMaxAperture = 0.5f;

			public float maxAperture = 50f;

			public float CalculeAperture(Vector3 currentTarget, Range yRange)
			{
				float f = yRange.MinLimited() * yPercentToMaxAperture;
				f = Mathf.Abs(f);
				float num = Mathf.Abs(currentTarget.y);
				if (num >= f)
				{
					return maxAperture;
				}
				return Mathf.Clamp(maxAperture * num / f, 0f, maxAperture);
			}
		}

		[Serializable]
		public class Range
		{
			private ModificableDeFloat m_minModificable = new ModificableDeFloat(1f);

			private ModificableDeFloat m_maxModificable = new ModificableDeFloat(1f);

			public float min;

			public float max;

			public ModificableDeFloat minModificable => m_minModificable;

			public ModificableDeFloat maxModificable => m_maxModificable;

			public Range(float min, float max)
			{
				this.min = min;
				this.max = max;
				if (min > max)
				{
					min = max;
				}
			}

			public void Limit(ref float target, float scale)
			{
				float num = MinLimited();
				float num2 = MaxLimited();
				if (target < num * scale)
				{
					target = num * scale;
				}
				else if (target > num2 * scale)
				{
					target = num2 * scale;
				}
			}

			public float MinLimited()
			{
				return m_minModificable.ModificarValor(min);
			}

			public float MaxLimited()
			{
				return m_maxModificable.ModificarValor(max);
			}
		}

		[SerializeField]
		private GlobalUpdater.UpdateType m_updateEvent = GlobalUpdater.UpdateType.update3;

		private Animator m_Animator;

		private LocalEffectorOffset m_effector;

		private FullBodyBipedIK m_ik;

		private IIKUpdater IkUpdater;

		[Range(0f, 1f)]
		public float weight = 1f;

		[SerializeReference]
		private Range m_zRange;

		[SerializeReference]
		private Range m_yRange;

		[SerializeReference]
		private Range m_xRange;

		[SerializeField]
		private Vector3 m_currentLocalTarget;

		public bool activeFeetBendCorrection = true;

		private Vector3 yvelocity = Vector3.zero;

		public float smoothTime = 0.1f;

		public float maxSpeed = 5f;

		[SerializeField]
		private BendTarget m_FootRBend = new BendTarget();

		[SerializeField]
		private BendTarget m_FootLBend = new BendTarget();

		[SerializeField]
		private LegApertureCalcule m_LegApertureCalcule = new LegApertureCalcule();

		[SerializeField]
		[ReadOnlyUI]
		private bool m_isMovingPelvis;

		private AnimatorCharacter m_Character;

		[SerializeField]
		private ModificableDeFloat m_modificableDeDificultadDeMovimientoX = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableDeDificultadDeMovimientoMinusX = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableDeDificultadDeMovimientoY = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableDeDificultadDeMovimientoMinusY = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableDeDificultadDeMovimientoZ = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_modificableDeDificultadDeMovimientoMinusZ = new ModificableDeFloat(1f);

		private ICharacterController m_CharacterController;

		public override int updateEvent1Index => (int)m_updateEvent;

		public Range zRange => m_zRange;

		public Range yRange => m_yRange;

		public Range xRange => m_xRange;

		public Vector3 currentLocalTarget => m_currentLocalTarget;

		public bool isMovingPelvis
		{
			get
			{
				if (m_isMovingPelvis)
				{
					return base.enabled;
				}
				return false;
			}
		}

		public AnimatorCharacter character => m_Character;

		public Transform effectorTransform => m_effector.transform;

		public ModificableDeFloat modificableDeDificultadDeMovimientoX => m_modificableDeDificultadDeMovimientoX;

		public ModificableDeFloat modificableDeDificultadDeMovimientoMinusX => m_modificableDeDificultadDeMovimientoMinusX;

		public ModificableDeFloat modificableDeDificultadDeMovimientoY => m_modificableDeDificultadDeMovimientoY;

		public ModificableDeFloat modificableDeDificultadDeMovimientoMinusY => m_modificableDeDificultadDeMovimientoMinusY;

		public ModificableDeFloat modificableDeDificultadDeMovimientoZ => m_modificableDeDificultadDeMovimientoZ;

		public ModificableDeFloat modificableDeDificultadDeMovimientoMinusZ => m_modificableDeDificultadDeMovimientoMinusZ;

		public event UpdatingPelvisPosition updatingPelvisPosition;

		public event UpdatingPelvisPosition updatingPelvisPositionAfterSmooth;

		protected override void AwakeUnityEvent()
		{
			m_zRange = new Range(-0.5f, 0.475f);
			m_yRange = new Range(-1.6f, 0f);
			m_xRange = new Range(-0.333f, 0.333f);
			base.AwakeUnityEvent();
			m_CharacterController = this.GetComponentEnRoot<ICharacterController>();
			if (m_CharacterController == null)
			{
				throw new ArgumentNullException("m_CharacterController", "m_CharacterController null reference.");
			}
			IkUpdater = this.GetComponentEnRoot<IIKUpdater>() ?? throw new ArgumentNullException("m_IIKUpdater", "m_IIKUpdater null reference.");
			m_Character = this.GetComponentEnRoot<AnimatorCharacter>();
			MonoBehaviour monoBehaviour = m_Character;
			if (monoBehaviour == null)
			{
				monoBehaviour = this;
			}
			m_Animator = monoBehaviour.GetComponentInChildren<Animator>();
			m_ik = monoBehaviour.GetComponentInChildren<IUserFullBodyBipedIK>().IK;
			if (m_Animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
			if (m_ik == null)
			{
				throw new ArgumentNullException("m_ik", "m_ik null reference.");
			}
			Transform boneTransform = m_Animator.GetBoneTransform(HumanBodyBones.Hips);
			m_effector = boneTransform.CreateChild(base.name + "_Efector").GetComponentNotNull<LocalEffectorOffset>();
			m_effector.transform.rotation = m_Animator.transform.rotation;
			int iKID = IkUpdater.IDDeIK(m_ik);
			int layer = IkUpdater.LayerDeIK(m_ik);
			bool ultimoDeLayer;
			int index = IkUpdater.IndexEnLayerDeIK(m_ik, out ultimoDeLayer);
			if (IkUpdater.CantidadDePasadasDeIK(iKID) < 2)
			{
				throw new NotSupportedException();
			}
			m_ik.solver.leftHandEffector.maintainRelativePositionWeight = 0.5f;
			m_ik.solver.rightHandEffector.maintainRelativePositionWeight = 0.5f;
			m_effector.velocity = 7.2000003f;
			m_effector.Init(layer.LayerToIKLayer(), index.IndexToIKOrder(), IKPassOrderFlag.primero);
			AddBendTargets();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_FootRBend.Init(m_Animator, HumanBodyBones.RightFoot, HumanBodyBones.RightLowerLeg, m_ik.solver.rightFootEffector);
			m_FootLBend.Init(m_Animator, HumanBodyBones.LeftFoot, HumanBodyBones.LeftLowerLeg, m_ik.solver.leftFootEffector);
			IkUpdater.onSingleIKUpdating += OnIkRead;
			Init();
		}

		private void Init()
		{
		}

		private void AddBendTargets()
		{
		}

		private void AddBendTargetToLeg(Transform legBone, ref Transform result)
		{
			if (legBone == null)
			{
				throw new ArgumentNullException("legBone", "legBone null reference.");
			}
			result = legBone.CreateChild("_bend Target");
			result.position += m_Animator.transform.forward;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			if (IkUpdater != null)
			{
				IkUpdater.onSingleIKUpdating -= OnIkRead;
			}
			base.OnDestroyUnityEvent(quitting);
		}

		private void OnIkRead(IIKUpdater updater, Component ik, ref IKEventData data)
		{
			if (ik != m_ik)
			{
				return;
			}
			m_FootRBend.OnIkRead();
			m_FootLBend.OnIkRead();
		}

		public override void OnUpdateEvent1()
		{
			if (m_currentLocalTarget.x != 0f)
			{
				float num = m_effector.transform.InverseTransformDirection(m_CharacterController.State.Velocity).x * 2f;
				if (num > 0f && m_currentLocalTarget.x > 0f)
				{
					m_currentLocalTarget.x -= Mathf.Abs(num) * Time.deltaTime;
					if (m_currentLocalTarget.x < 0f)
					{
						m_currentLocalTarget.x = 0f;
					}
				}
				else if (num < 0f && m_currentLocalTarget.x < 0f)
				{
					m_currentLocalTarget.x += Mathf.Abs(num) * Time.deltaTime;
					if (m_currentLocalTarget.x > 0f)
					{
						m_currentLocalTarget.x = 0f;
					}
				}
			}
			if (m_currentLocalTarget.x != 0f && Singleton<PlayerInputProxy>.instance.characterMovement.facingPointOfView)
			{
				m_currentLocalTarget.x = Mathf.MoveTowards(m_currentLocalTarget.x, 0f, Time.deltaTime * m_Character.escala);
			}
			this.updatingPelvisPosition?.Invoke(ref m_currentLocalTarget, m_effector.transform, this);
			ApplyRanges();
			if (m_LegApertureCalcule.use)
			{
				float num2 = m_LegApertureCalcule.CalculeAperture(m_currentLocalTarget, yRange);
				m_FootRBend.angle = num2;
				m_FootLBend.angle = 0f - num2;
			}
			else
			{
				m_FootRBend.angle = (m_FootLBend.angle = 0f);
			}
			m_isMovingPelvis = !ExtendedMonoBehaviour.AlmostEqual(m_effector.leftThighOffset, m_currentLocalTarget);
			Vector3 vector = (m_effector.leftThighOffset + m_effector.rightThighOffset) / 2f;
			if (Vector3.SqrMagnitude(vector - m_currentLocalTarget) > 1E-08f)
			{
				Vector3 rightThighOffset = Vector3.SmoothDamp(vector, m_currentLocalTarget, ref yvelocity, smoothTime, maxSpeed);
				if (Vector3.SqrMagnitude(rightThighOffset - m_currentLocalTarget) <= 1E-08f)
				{
					rightThighOffset = m_currentLocalTarget;
					yvelocity = Vector3.zero;
				}
				this.updatingPelvisPositionAfterSmooth?.Invoke(ref rightThighOffset, m_effector.transform, this);
				m_effector.leftThighOffset = (m_effector.rightThighOffset = rightThighOffset);
				if (m_LegApertureCalcule.use)
				{
					m_effector.leftFootOffset = new Vector3(rightThighOffset.y / 4f, 0f);
					m_effector.rightFootOffset = new Vector3((0f - rightThighOffset.y) / 4f, 0f);
				}
				vector = rightThighOffset;
			}
			else if (vector != m_currentLocalTarget || yvelocity != Vector3.zero || (m_LegApertureCalcule.use && m_currentLocalTarget.y == 0f && (m_effector.leftFootOffset != Vector3.zero || m_effector.rightFootOffset != Vector3.zero)))
			{
				Vector3 rightThighOffset = m_currentLocalTarget;
				yvelocity = Vector3.zero;
				this.updatingPelvisPositionAfterSmooth?.Invoke(ref rightThighOffset, m_effector.transform, this);
				m_effector.leftThighOffset = (m_effector.rightThighOffset = rightThighOffset);
				if (m_LegApertureCalcule.use)
				{
					m_effector.leftFootOffset = new Vector3(rightThighOffset.y / 4f, 0f);
					m_effector.rightFootOffset = new Vector3((0f - rightThighOffset.y) / 4f, 0f);
				}
				vector = rightThighOffset;
			}
			if (activeFeetBendCorrection)
			{
				float crouchDepth = Mathf.Max(0f, 0f - Mathf.Min(m_currentLocalTarget.y, vector.y));
				float targetBendWeight = Mathf.Clamp01((crouchDepth - 0.04f) / 0.16f);
				m_FootRBend.SmoothToWeight(targetBendWeight);
				m_FootLBend.SmoothToWeight(targetBendWeight);
			}
		}

		private void UpdateBendTarget(BendTarget bt)
		{
			if (m_currentLocalTarget.y < 0f)
			{
				bt.SmoothTurnOn();
			}
			else
			{
				bt.SmoothTurnOff();
			}
		}

		public void ControlForze(Vector3 pelvisLocalPosition)
		{
			if (!(pelvisLocalPosition == m_currentLocalTarget))
			{
				m_currentLocalTarget = pelvisLocalPosition;
				OnTargetChanged();
			}
		}

		public void Control(Vector3 pelvisLocalPosition)
		{
			pelvisLocalPosition = ModificarConDificultad(pelvisLocalPosition);
			if (!(pelvisLocalPosition == m_currentLocalTarget))
			{
				m_currentLocalTarget = pelvisLocalPosition;
				OnTargetChanged();
			}
		}

		public Vector3 ModificarConDificultad(Vector3 pelvisLocalPosition)
		{
			float num = pelvisLocalPosition.x - m_currentLocalTarget.x;
			float num2 = pelvisLocalPosition.y - m_currentLocalTarget.y;
			float num3 = pelvisLocalPosition.z - m_currentLocalTarget.z;
			num = ((!(num >= 0f)) ? m_modificableDeDificultadDeMovimientoMinusX.ModificarValor(num) : m_modificableDeDificultadDeMovimientoX.ModificarValor(num));
			num2 = ((!(num2 >= 0f)) ? m_modificableDeDificultadDeMovimientoMinusY.ModificarValor(num2) : m_modificableDeDificultadDeMovimientoY.ModificarValor(num2));
			pelvisLocalPosition = new Vector3(z: ((!(num3 >= 0f)) ? m_modificableDeDificultadDeMovimientoMinusZ.ModificarValor(num3) : m_modificableDeDificultadDeMovimientoZ.ModificarValor(num3)) + m_currentLocalTarget.z, x: num + m_currentLocalTarget.x, y: num2 + m_currentLocalTarget.y);
			return pelvisLocalPosition;
		}

		public void AddVerticalDelta(float valorDelta)
		{
			valorDelta = ((!(valorDelta >= 0f)) ? m_modificableDeDificultadDeMovimientoMinusY.ModificarValor(valorDelta) : m_modificableDeDificultadDeMovimientoY.ModificarValor(valorDelta));
			if (valorDelta != 0f)
			{
				m_currentLocalTarget.y += valorDelta;
				OnTargetChanged();
			}
		}

		public void AddVertical(float valor)
		{
			AddVerticalDelta(valor * Time.deltaTime);
		}

		public void AddHorizontalDelta(float valorDelta)
		{
			valorDelta = ((!(valorDelta >= 0f)) ? m_modificableDeDificultadDeMovimientoMinusX.ModificarValor(valorDelta) : m_modificableDeDificultadDeMovimientoX.ModificarValor(valorDelta));
			if (valorDelta != 0f)
			{
				m_currentLocalTarget.x += valorDelta;
				OnTargetChanged();
			}
		}

		public void AddHorizontal(float valor)
		{
			AddHorizontalDelta(valor * Time.deltaTime);
		}

		public void AddProfundidadDelta(float valorDelta)
		{
			valorDelta = ((!(valorDelta >= 0f)) ? m_modificableDeDificultadDeMovimientoMinusZ.ModificarValor(valorDelta) : m_modificableDeDificultadDeMovimientoZ.ModificarValor(valorDelta));
			if (valorDelta != 0f)
			{
				m_currentLocalTarget.z += valorDelta;
				OnTargetChanged();
			}
		}

		public void AddProfundidad(float valor)
		{
			AddProfundidadDelta(valor * Time.deltaTime);
		}

		public void ResetTarget()
		{
			m_currentLocalTarget = Vector3.zero;
			OnTargetChanged();
		}

		public void ApplyRanges()
		{
			float valueOrDefault = (m_Character?.escala).GetValueOrDefault(base.transform.localScale.Escala());
			zRange.Limit(ref m_currentLocalTarget.z, valueOrDefault);
			yRange.Limit(ref m_currentLocalTarget.y, valueOrDefault);
			xRange.Limit(ref m_currentLocalTarget.x, valueOrDefault);
		}

		private void OnTargetChanged()
		{
			m_effector.weight = weight;
			ApplyRanges();
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			OnTargetChanged();
		}
	}
}
