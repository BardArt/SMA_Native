using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals
{
	public sealed class VagExternals : HoleExternal
	{
		[Serializable]
		public class CopyScalePar
		{
			public float w = 1f;

			public float zW;

			public Transform self;

			public Transform other;

			public void Copy(Transform overcanalRoot)
			{
				float num = overcanalRoot.localScale.Escala();
				Vector3 vector = other.localScale * num;
				float num2 = (vector.y + vector.x) / 2f;
				Vector3 b = new Vector3(num2, num2, Mathf.LerpUnclamped(1f, num2, zW));
				self.localScale = Vector3.LerpUnclamped(Vector3.one, b, w);
			}
		}

		[SerializeField]
		private Transform m_internalsOvercanalRoot;

		[SerializeField]
		private CopyScalePar m_overcanal000 = new CopyScalePar();

		[SerializeField]
		private CopyScalePar m_overcanal001 = new CopyScalePar();

		[SerializeField]
		private CopyScalePar m_overcanal002 = new CopyScalePar();

		[SerializeField]
		private CopyScalePar m_overcanal003 = new CopyScalePar();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterPhyscisConstraints;

		public override int updateEvent1ExtraCalls => 1;

		public override void OnUpdateEvent1()
		{
			if (GlobalUpdater.CurrentUserCallCount(base.updaterUser) == 2)
			{
				m_overcanal000.Copy(m_internalsOvercanalRoot);
				m_overcanal001.Copy(m_internalsOvercanalRoot);
				m_overcanal002.Copy(m_internalsOvercanalRoot);
				m_overcanal003.Copy(m_internalsOvercanalRoot);
			}
		}
	}
}
