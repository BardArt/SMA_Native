using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.DampedTrackConstraints.Abstracts;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints.StretchToConstraints.Abstracts.Constraints
{
	public abstract class StretchToBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : StretchToBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseStretchTo<TSystema, TUser>
	{
		[Header("StretchTo References")]
		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected Transform m_target;

		[Header("StretchTo Configs")]
		public bool flagUpdateConfig;

		public DampedTrackConfig dampedTrackConfig = new DampedTrackConfig();

		public StretchToConfig stretchToConfig = new StretchToConfig();

		private Quaternion m_initialLocalRotation;

		[SerializeField]
		private float m_restLength;

		private Vector3 m_initialLocalScale;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_userScale;

		private ModificableDeFloat m_userScaleModificableX = new ModificableDeFloat(1f);

		private ModificableDeFloat m_userScaleModificableY = new ModificableDeFloat(1f);

		private ModificableDeFloat m_userScaleModificableZ = new ModificableDeFloat(1f);

		public float userScaleX = 1f;

		public float userScaleY = 1f;

		public float userScaleZ = 1f;

		public Transform constrained => m_constrained;

		public Transform target => m_target;

		public ModificableDeFloat userScaleModificableX => m_userScaleModificableX;

		public ModificableDeFloat userScaleModificableY => m_userScaleModificableY;

		public ModificableDeFloat userScaleModificableZ => m_userScaleModificableZ;

		private void OnValidate()
		{
			flagUpdateConfig = true;
		}

		protected override bool PuedeAutoInit()
		{
			if (m_constrained == null || m_target == null)
			{
				return false;
			}
			return true;
		}

		protected override void Initiating()
		{
			ObtenerInitialData(out m_initialLocalRotation, out m_restLength, out m_initialLocalScale);
		}

		protected override void Initiated()
		{
		}

		protected abstract void ObtenerInitialData(out Quaternion initialLocalRotation, out float restLength, out Vector3 initialLocalScale);

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained, m_target);
				system.UpdateInitialStretchData((TUser)(TConstraint)this, m_initialLocalScale, m_restLength);
				system.UpdateUserInitialDampedTrackData((TUser)(TConstraint)this, m_initialLocalRotation);
			}
			if (firstSchedulingForUser || flagUpdateConfig)
			{
				flagUpdateConfig = false;
				m_userScale = new Vector3(m_userScaleModificableX.ModificarValor(userScaleX), m_userScaleModificableY.ModificarValor(userScaleY), m_userScaleModificableZ.ModificarValor(userScaleZ));
				system.UpdateDampedConfigData((TUser)(TConstraint)this, dampedTrackConfig.forwardAxis);
				system.UpdateStretchConfigData((TUser)(TConstraint)this, stretchToConfig.upwardAxis, stretchToConfig.volumenVariation, stretchToConfig.maxScale, m_userScale, stretchToConfig.minZScale, stretchToConfig.maxZScale);
			}
		}

		protected override void Completed(TSystema system)
		{
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying)
			{
				if (!base.initiated)
				{
					return;
				}
			}
			else if (m_constrained == null || m_target == null)
			{
				return;
			}
			Gizmos.color = Color.cyan;
			Gizmos.DrawLine(m_constrained.position, m_target.position);
		}
	}
}
