using System;
using System.Collections.Generic;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public abstract class ToMusclePuppetAdder<T> : BehaviourAdder where T : Component
	{
		private List<T> m_added;

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			PuppetMaster componentEnRoot = this.GetComponentEnRoot<PuppetMaster>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("puppet", "puppet null reference.");
			}
			if (componentEnRoot.initiated)
			{
				OnAddBehaviour();
			}
			else
			{
				componentEnRoot.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(componentEnRoot.OnPostInitiate, new PuppetMaster.UpdateDelegate(base.OnAddBehaviour));
			}
		}

		protected override void AddBehaviour()
		{
			PuppetMaster componentEnRoot = this.GetComponentEnRoot<PuppetMaster>();
			componentEnRoot.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(componentEnRoot.OnPostInitiate, new PuppetMaster.UpdateDelegate(base.OnAddBehaviour));
			m_added = new List<T>();
			for (int i = 0; i < componentEnRoot.muscles.Length; i++)
			{
				Muscle muscle = componentEnRoot.muscles[i];
				if (AddToMuscleChecker(muscle))
				{
					T componentNotNull = muscle.rigidbody.GetComponentNotNull<T>();
					m_added.Add(componentNotNull);
					OnAddedToMuscle(muscle, componentNotNull);
				}
			}
			OnAdded(componentEnRoot, m_added);
		}

		protected virtual bool AddToMuscleChecker(Muscle muscle)
		{
			return muscle != null;
		}

		protected virtual void OnAddedToMuscle(Muscle muscle, T addded)
		{
		}

		protected virtual void OnAdded(PuppetMaster puppet, List<T> added)
		{
		}
	}
}
