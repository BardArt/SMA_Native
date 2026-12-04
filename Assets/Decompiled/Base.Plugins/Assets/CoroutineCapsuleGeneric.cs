using UnityEngine;

namespace Assets
{
	public sealed class CoroutineCapsuleGeneric<TMono> : BaseCoroutineCapsule<TMono, CoroutineCapsuleConfig> where TMono : MonoBehaviour, IComponentEnabable, IComponentStartable
	{
		public CoroutineCapsuleGeneric(TMono mono)
			: base(mono, new CoroutineCapsuleConfig())
		{
		}

		public CoroutineCapsuleGeneric(TMono mono, CoroutineCapsuleConfig config)
			: base(mono, config)
		{
		}
	}
}
