using UnityEngine;

namespace Assets
{
	public sealed class CoroutineCapsuleMonoGeneric : BaseCoroutineCapsule<MonoBehaviour>
	{
		public CoroutineCapsuleMonoGeneric(MonoBehaviour mono)
			: base(mono)
		{
		}

		protected override void OnConstruct()
		{
		}
	}
}
