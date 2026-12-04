using System.Collections;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public class IKBeforePhysicsLookAtOrder : MonoBehaviour
	{
		[CoolArrayItem]
		[SerializeField]
		private List<LookAtIK> m_Order = new List<LookAtIK>();

		public IEnumerable GetEnumerable()
		{
			return m_Order;
		}

		public void AddTo(IList<LookAtIK> target)
		{
			for (int i = 0; i < m_Order.Count; i++)
			{
				target.Add(m_Order[i]);
			}
		}
	}
}
