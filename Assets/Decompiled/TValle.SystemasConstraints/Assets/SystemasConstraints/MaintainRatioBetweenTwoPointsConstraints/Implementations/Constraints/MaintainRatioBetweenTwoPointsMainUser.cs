using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Abstracts.Constraints;
using UnityEngine;

namespace Assets.SystemasConstraints.MaintainRatioBetweenTwoPointsConstraints.Implementations.Constraints
{
	public class MaintainRatioBetweenTwoPointsMainUser : MaintainRatioBetweenTwoPointsBaseUser<MaintainRatioBetweenTwoPointsMainUser, ISystemaMainMaintainRatioBetweenTwoPointsUser, SystemaMainMaintainRatioBetweenTwoPoints>, ISystemaMainMaintainRatioBetweenTwoPointsUser, IUserDeSystema<SystemaMainMaintainRatioBetweenTwoPoints>, IUserDeSystema
	{
		protected override void ObtenerInitialData(out Vector3 initialTarget1Position, out Vector3 initialTarget2Position, out Vector3 initialConstrainedPosition)
		{
			initialTarget1Position = m_target1.position;
			initialTarget2Position = m_target2.position;
			initialConstrainedPosition = m_constrained.position;
		}

		bool IUserDeSystema.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}
