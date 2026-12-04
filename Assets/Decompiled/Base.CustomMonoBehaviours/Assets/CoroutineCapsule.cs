using System.Collections;

namespace Assets
{
	public class CoroutineCapsule : BaseCoroutineCapsule<CustomMonobehaviourBase, CoroutineCapsuleConfig>
	{
		public CoroutineCapsule(CustomMonobehaviourBase mono)
			: base(mono, new CoroutineCapsuleConfig())
		{
		}

		public CoroutineCapsule(CustomMonobehaviourBase mono, CoroutineCapsuleConfig config)
			: base(mono, config)
		{
		}

		public CoroutineCapsule(IEnumerator routine, CustomMonobehaviourBase mono, CoroutineCapsuleConfig config)
			: base(routine, mono, config)
		{
		}
	}
}
