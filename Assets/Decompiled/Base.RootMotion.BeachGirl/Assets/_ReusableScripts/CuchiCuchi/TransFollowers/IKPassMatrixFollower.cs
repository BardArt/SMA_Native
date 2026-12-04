using System;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.TransFollowers
{
	public abstract class IKPassMatrixFollower : MatrixFollowerBase
	{
		[Flags]
		public enum Pass
		{
			None = 0,
			primero = 1,
			segundo = 2,
			tercero = 4,
			cuarto = 8,
			ultimo = 0x10
		}

		[Header("IKPass Config")]
		public int ikId = -1;

		public Pass pass = Pass.ultimo;

		protected IIKUpdater m_updater;

		[Range(0f, 1f)]
		public float postPhysicsIKWeight;

		[NonSerialized]
		protected bool m_internalUsePhysicsIKUpdated = true;

		protected override void AwakeUnityEvent()
		{
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Subscribe();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Unsubscribe();
		}

		private void Subscribe()
		{
			if (m_updater != null)
			{
				m_updater.onSingleIKUpdatingPass1 += M_updater_passing;
				m_updater.onPhysicsIKUpdated += M_updater_physicsIKUpdated;
			}
		}

		private void M_updater_physicsIKUpdated(IIKUpdater obj)
		{
			if (base.isActiveAndEnabled && m_internalUsePhysicsIKUpdated && !(postPhysicsIKWeight < 0f))
			{
				if (postPhysicsIKWeight == 1f)
				{
					Follow();
				}
				else
				{
					FollowLimited(postPhysicsIKWeight);
				}
			}
		}

		private void Unsubscribe()
		{
			if (m_updater != null)
			{
				m_updater.onSingleIKUpdatingPass1 -= M_updater_passing;
				m_updater.onPhysicsIKUpdated -= M_updater_physicsIKUpdated;
			}
		}

		private static Pass IndexToMasK(int index)
		{
			return index switch
			{
				0 => Pass.primero, 
				1 => Pass.segundo, 
				2 => Pass.tercero, 
				3 => Pass.cuarto, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		private void M_updater_passing(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (!base.isActiveAndEnabled || ikId != IKEventData.id)
			{
				return;
			}
			if (PassEventData.esUltimo && pass == Pass.ultimo)
			{
				Follow();
				return;
			}
			Pass flags = pass;
			int enumValue = (int)IndexToMasK(PassEventData.index);
			if (((int)flags).HasFlag(enumValue))
			{
				Follow();
			}
		}
	}
}
