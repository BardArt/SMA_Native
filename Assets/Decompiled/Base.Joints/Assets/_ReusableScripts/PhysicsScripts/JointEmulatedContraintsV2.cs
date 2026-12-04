using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts.EmulatedConstraintsV2;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointEmulatedContraintsV2 : BaseJointAdminOneUpdateEvent<JointEmulatedContraintsV2.Configuracion>
	{
		[Serializable]
		public class Configuracion : BaseConfig
		{
			[NonSerialized]
			public GlobalUpdater.UpdateType constraintEvent = GlobalUpdater.UpdateType.yieldFixedUpdate1;

			public int iterations = 1;

			public bool isInverted;

			public bool constraintX;

			public bool constraintY;

			public bool constraintZ;

			public bool constraintIfLocked;

			public float linearLimitModPositivoX = 6f;

			public float linearLimitModNegativoX = 1.5f;

			public float linearLimitModPositivoY = 6f;

			public float linearLimitModNegativoY = 1.5f;

			public float linearLimitModPositivoZ = 6f;

			public float linearLimitModNegativoZ = 1.5f;

			[Range(0f, 1f)]
			public float reduccionDeDistanciaLimiteAlAplicar = 0.988f;
		}

		private JointDistancesAdmin m_JointDistancesAdmin;

		private JointLinearMotionConstraint xConstraint;

		private JointLinearMotionConstraint yConstraint;

		private JointLinearMotionConstraint zConstraint;

		public override GlobalUpdater.UpdateType updateEvent1
		{
			get
			{
				if (base.configuracion != null)
				{
					return base.configuracion.constraintEvent;
				}
				return (GlobalUpdater.UpdateType)(-1);
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		public override int updateEvent1ExtraCalls
		{
			get
			{
				if (base.configuracion != null)
				{
					return Mathf.Clamp(base.configuracion.iterations, 1, 4) - 1;
				}
				return 0;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_JointDistancesAdmin = GetComponent<JointDistancesAdmin>();
			if (m_JointDistancesAdmin == null)
			{
				throw new ArgumentNullException("m_JointDistancesAdmin", "m_JointDistancesAdmin null reference.");
			}
			Transform transform = base.ownTransform.CreateChild("EmulatedConstraints");
			xConstraint = transform.gameObject.AddComponent<JointLinearMotionConstraint>();
			yConstraint = transform.gameObject.AddComponent<JointLinearMotionConstraint>();
			zConstraint = transform.gameObject.AddComponent<JointLinearMotionConstraint>();
			AddConfig(xConstraint, JointLinearMotionConstraintBase.MotionConstraint.X);
			AddConfig(yConstraint, JointLinearMotionConstraintBase.MotionConstraint.Y);
			AddConfig(zConstraint, JointLinearMotionConstraintBase.MotionConstraint.Z);
		}

		public override void OnUpdateEvent1()
		{
			xConstraint.DoUpdate();
			yConstraint.DoUpdate();
			zConstraint.DoUpdate();
		}

		private void AddConfig(JointLinearMotionConstraint constraint, JointLinearMotionConstraintBase.MotionConstraint motionConstraint)
		{
			constraint.joint = base.joint;
			constraint.distanceAdmin = m_JointDistancesAdmin;
			constraint.motionConstraint = motionConstraint;
			FixConfig(constraint, motionConstraint);
		}

		private void FixConfig(JointLinearMotionConstraint constraint, JointLinearMotionConstraintBase.MotionConstraint motionConstraint)
		{
			constraint.isInverted = base.configuracion.isInverted;
			switch (motionConstraint)
			{
			case JointLinearMotionConstraintBase.MotionConstraint.X:
				constraint.limitModPositivo = base.configuracion.linearLimitModPositivoX;
				constraint.limitModNegativo = base.configuracion.linearLimitModNegativoX;
				break;
			case JointLinearMotionConstraintBase.MotionConstraint.Y:
				constraint.limitModPositivo = base.configuracion.linearLimitModPositivoY;
				constraint.limitModNegativo = base.configuracion.linearLimitModNegativoY;
				break;
			case JointLinearMotionConstraintBase.MotionConstraint.Z:
				constraint.limitModPositivo = base.configuracion.linearLimitModPositivoZ;
				constraint.limitModNegativo = base.configuracion.linearLimitModNegativoZ;
				break;
			default:
				throw new ArgumentOutOfRangeException(motionConstraint.ToString());
			}
			constraint.reduccionDeDistanciaLimiteAlAplicar = base.configuracion.reduccionDeDistanciaLimiteAlAplicar;
			constraint.activarSiEstaLocked = base.configuracion.constraintIfLocked;
		}

		protected override void OnFix()
		{
			FixConfig(xConstraint, JointLinearMotionConstraintBase.MotionConstraint.X);
			FixConfig(yConstraint, JointLinearMotionConstraintBase.MotionConstraint.Y);
			FixConfig(zConstraint, JointLinearMotionConstraintBase.MotionConstraint.Z);
		}
	}
}
