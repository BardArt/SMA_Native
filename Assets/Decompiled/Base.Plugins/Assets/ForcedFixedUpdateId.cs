using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct ForcedFixedUpdateId : IEquatable<ForcedFixedUpdateId>
	{
		[ReadOnlyUI]
		[SerializeField]
		private int m_id;

		public static ForcedFixedUpdateId current => new ForcedFixedUpdateId(FixedFrameCounter.frameCount);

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

		private ForcedFixedUpdateId(int id)
		{
			m_id = id;
		}

		public static bool isCurrent(ForcedFixedUpdateId id)
		{
			if (FixedFrameCounter.frameCount > 0)
			{
				return id.m_id == FixedFrameCounter.frameCount;
			}
			return false;
		}

		public static bool operator ==(ForcedFixedUpdateId x, ForcedFixedUpdateId y)
		{
			return x.m_id == y.m_id;
		}

		public static bool operator !=(ForcedFixedUpdateId x, ForcedFixedUpdateId y)
		{
			return x.m_id != y.m_id;
		}

		public override int GetHashCode()
		{
			return m_id.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (!(obj is ForcedFixedUpdateId forcedFixedUpdateId))
			{
				return false;
			}
			return m_id == forcedFixedUpdateId.m_id;
		}

		public bool Equals(ForcedFixedUpdateId other)
		{
			return m_id == other.m_id;
		}
	}
}
