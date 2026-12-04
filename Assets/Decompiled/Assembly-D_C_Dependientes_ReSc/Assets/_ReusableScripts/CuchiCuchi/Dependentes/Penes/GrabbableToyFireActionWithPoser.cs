using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Props;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Penes
{
	public abstract class GrabbableToyFireActionWithPoser : GrabbablePropFireActionWithPoser
	{
		protected GrabbableToy m_GrabbableToy;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GrabbableToy = GetComponent<GrabbableToy>();
			if (m_GrabbableToy == null)
			{
				throw new ArgumentNullException("m_GrabbableToy", "m_GrabbableToy null reference.");
			}
			SetYieldStart();
		}

		protected sealed override IEnumerator YieldStartUnityEvent()
		{
			while (m_GrabbableToy.toy == null || !m_GrabbableToy.toy.isStared)
			{
				yield return null;
			}
			OnToyStared();
		}

		protected abstract void OnToyStared();
	}
}
