using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Penes
{
	public abstract class ToPenetratorPartsAdder<T, T_Penetrator> : BehaviourAdder where T : Component where T_Penetrator : Penetrador
	{
		private List<T> m_added;

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		public override int updateEvent1Index => 0;

		public override void OnUpdateEvent1()
		{
			TryAdd();
		}

		private void TryAdd()
		{
			T_Penetrator componentEnRoot = this.GetComponentEnRoot<T_Penetrator>();
			if (componentEnRoot == null || !componentEnRoot.isStared)
			{
				return;
			}
			m_added = new List<T>();
			foreach (PenisPart item in componentEnRoot.enumerator)
			{
				m_added.Add(item.physicBone.GetComponentNotNull<T>());
			}
			OnAddBehaviour();
		}

		protected override void AddBehaviour()
		{
		}
	}
}
