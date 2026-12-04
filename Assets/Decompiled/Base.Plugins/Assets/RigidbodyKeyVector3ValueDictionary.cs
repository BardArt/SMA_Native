using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public sealed class RigidbodyKeyVector3ValueDictionary : SerializableDictionary<Rigidbody, Vector3>
	{
		public RigidbodyKeyVector3ValueDictionary()
		{
		}

		public RigidbodyKeyVector3ValueDictionary(IEqualityComparer<Rigidbody> comparer)
			: base(comparer)
		{
		}
	}
}
