using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using RootMotion.FinalIK;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public class AtadurasPorUsuarioController : CustomUpdatedMonobehaviourBase
	{
		private IUserFullBodyBipedIK m_IIKUpdater;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IIKUpdater = this.GetComponentEnRoot<IUserFullBodyBipedIK>();
			if (m_IIKUpdater == null)
			{
				throw new ArgumentNullException("m_IIKUpdater", "m_IIKUpdater null reference.");
			}
		}

		public bool EstaAtado(FullBodyBipedEffector effectorEnum)
		{
			IKEffector iKEffector = m_IIKUpdater?.IK?.solver?.GetEffector(effectorEnum);
			if (iKEffector == null)
			{
				return false;
			}
			if (m_IIKUpdater.IK.solver.IKPositionWeight > 0f)
			{
				if (!(iKEffector.positionWeight > 0f))
				{
					return iKEffector.rotationWeight > 0f;
				}
				return true;
			}
			return false;
		}

		public bool EstanTodosAtados()
		{
			IReadOnlyList<int> enumValoresInt = typeof(FullBodyBipedEffector).GetEnumValoresInt();
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				if (!EstaAtado((FullBodyBipedEffector)enumValoresInt[i]))
				{
					return false;
				}
			}
			return true;
		}
	}
}
