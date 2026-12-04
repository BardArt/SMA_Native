using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct ForcedUpdateId : IEquatable<ForcedUpdateId>
	{
		[ReadOnlyUI]
		[SerializeField]
		private int m_id;

		public static ForcedUpdateId current => new ForcedUpdateId(Time.frameCount);

		public int id
		{
			get
			{
				return m_id;
			}
			private set
			{
				m_id = value;
			}
		}

		public static ForcedUpdateId Create(int id)
		{
			return new ForcedUpdateId(id);
		}

		private ForcedUpdateId(int id)
		{
			m_id = id;
		}

		public static bool isCurrent(ForcedUpdateId id)
		{
			if (Time.frameCount > 0)
			{
				return id.m_id == Time.frameCount;
			}
			return false;
		}

		public static bool operator ==(ForcedUpdateId x, ForcedUpdateId y)
		{
			return x.m_id == y.m_id;
		}

		public static bool operator !=(ForcedUpdateId x, ForcedUpdateId y)
		{
			return x.m_id != y.m_id;
		}

		public override int GetHashCode()
		{
			return m_id.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (!(obj is ForcedUpdateId forcedUpdateId))
			{
				return false;
			}
			return m_id == forcedUpdateId.m_id;
		}

		public bool Equals(ForcedUpdateId other)
		{
			return m_id == other.m_id;
		}
	}
}
