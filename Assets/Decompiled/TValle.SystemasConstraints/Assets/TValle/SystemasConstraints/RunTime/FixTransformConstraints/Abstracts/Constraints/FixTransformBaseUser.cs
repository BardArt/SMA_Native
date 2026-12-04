using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.TValle.SystemasConstraints.RunTime.FixTransformConstraints.Abstracts.Constraints
{
	public abstract class FixTransformBaseUser<TConstraint, TUser, TSystema> : BaseConstraint<TConstraint, TUser, TSystema> where TConstraint : FixTransformBaseUser<TConstraint, TUser, TSystema>, TUser where TUser : IUserDeSystema<TSystema> where TSystema : SystemaBaseFixTransform<TSystema, TUser>
	{
		[Header("References")]
		[SerializeField]
		protected Transform m_constrained;

		[Header("Configs")]
		public bool flagUpdateConfig;

		public FixTransformConfig config = new FixTransformConfig();

		private Matrix4x4 m_initialLocalToLocalParent;

		private void OnValidate()
		{
			flagUpdateConfig = true;
		}

		protected override bool PuedeAutoInit()
		{
			if (m_constrained == null)
			{
				return false;
			}
			return true;
		}

		protected override void Initiating()
		{
			ObtenerInitialData(out m_initialLocalToLocalParent);
		}

		protected override void Initiated()
		{
		}

		protected abstract void ObtenerInitialData(out Matrix4x4 initialLocalToLocalParent);

		protected override void Scheduling(TSystema system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserTransforms((TUser)(TConstraint)this, m_constrained);
				system.UpdateUserInitialLocalToLocal((TUser)(TConstraint)this, m_initialLocalToLocalParent);
			}
			if (firstSchedulingForUser || flagUpdateConfig)
			{
				flagUpdateConfig = false;
				system.UpdateConfigData((TUser)(TConstraint)this, config.usarPosicion, config.usarRotacion, config.usarScala);
			}
		}

		protected override void Completed(TSystema system)
		{
		}
	}
}
