using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class ColliderKeyColliderValueDictionary : SerializableDictionary<Collider, Collider>
	{
		public ColliderKeyColliderValueDictionary()
		{
		}

		public ColliderKeyColliderValueDictionary(IEqualityComparer<Collider> comparer)
			: base(comparer)
		{
		}
	}
}
