using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public abstract class Linear7BoneChain<T> : Linear7BoneChainBase where T : ChainPointStretcherJoint
	{
		private ReadOnlyCollection<T> m_puntos;

		private ReadOnlyCollection<ChainPointStretcherJoint> m_puntosBase;

		public abstract T _000 { get; }

		public abstract T _001 { get; }

		public abstract T _002 { get; }

		public abstract T _003 { get; }

		public abstract T _004 { get; }

		public abstract T _005 { get; }

		public abstract T _006 { get; }

		public sealed override ChainPointStretcherJoint _000Base => _000;

		public sealed override ChainPointStretcherJoint _001Base => _001;

		public sealed override ChainPointStretcherJoint _002Base => _002;

		public sealed override ChainPointStretcherJoint _003Base => _003;

		public sealed override ChainPointStretcherJoint _004Base => _004;

		public sealed override ChainPointStretcherJoint _005Base => _005;

		public sealed override ChainPointStretcherJoint _006Base => _006;

		public sealed override IList<ChainPointStretcherJoint> puntosBase => m_puntosBase;

		public IList<T> puntos => m_puntos;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			List<T> list = new List<T>(7);
			List<ChainPointStretcherJoint> list2 = new List<ChainPointStretcherJoint>(7);
			list.Add(_000);
			list2.Add(_000);
			list.Add(_001);
			list2.Add(_001);
			list.Add(_002);
			list2.Add(_002);
			list.Add(_003);
			list2.Add(_003);
			list.Add(_004);
			list2.Add(_004);
			list.Add(_005);
			list2.Add(_005);
			list.Add(_006);
			list2.Add(_006);
			m_puntos = new ReadOnlyCollection<T>(list);
			m_puntosBase = new ReadOnlyCollection<ChainPointStretcherJoint>(list2);
		}
	}
}
