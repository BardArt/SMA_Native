using Assets._ReusableScripts.Activables;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Miscellaneous
{
	public class ConeColliderActivatorWithMainCharacter : ConeActivator
	{
		private Character m_own;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_own = this.GetComponentEnRoot<Character>();
		}

		protected override float GetRadiusMod()
		{
			if (m_own == null)
			{
				return 1f;
			}
			return m_own.escala;
		}

		protected override Transform GetTarget()
		{
			Character current = MainChar.current;
			if (current == null)
			{
				return null;
			}
			Transform transform = current.cameraAtadaTransform;
			if (transform == null)
			{
				transform = current.trasnformParaObservar;
			}
			return transform;
		}
	}
}
