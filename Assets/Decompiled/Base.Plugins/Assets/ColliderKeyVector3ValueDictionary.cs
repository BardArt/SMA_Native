using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class ColliderKeyVector3ValueDictionary : SerializableDictionary<Collider, Vector3>
	{
		public ColliderKeyVector3ValueDictionary()
		{
		}

		public ColliderKeyVector3ValueDictionary(IEqualityComparer<Collider> comparer)
			: base(comparer)
		{
		}
	}
}
