using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct UpdateAutoId : IEquatable<UpdateAutoId>
	{
		[ReadOnlyUI]
		[SerializeField]
		private int m_id;

		public static UpdateAutoId zero => new UpdateAutoId(0);

		public static UpdateAutoId current
		{
			get
			{
				if (Time.inFixedTimeStep)
				{
					return new UpdateAutoId(FixedFrameCounter.frameCount);
				}
				return new UpdateAutoId(Time.frameCount);
			}
		}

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

		public UpdateAutoId(int id)
		{
			m_id = id;
		}

		public static bool isCurrent(UpdateAutoId id)
		{
			if (Time.inFixedTimeStep)
			{
				if (FixedFrameCounter.frameCount > 0)
				{
					return id.m_id == FixedFrameCounter.frameCount;
				}
				return false;
			}
			if (Time.frameCount > 0)
			{
				return id.m_id == Time.frameCount;
			}
			return false;
		}

		public static bool operator ==(UpdateAutoId x, UpdateAutoId y)
		{
			return x.m_id == y.m_id;
		}

		public static bool operator !=(UpdateAutoId x, UpdateAutoId y)
		{
			return x.m_id != y.m_id;
		}

		public override int GetHashCode()
		{
			return m_id.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (!(obj is UpdateAutoId updateAutoId))
			{
				return false;
			}
			return m_id == updateAutoId.m_id;
		}

		public bool Equals(UpdateAutoId other)
		{
			return m_id == other.m_id;
		}
	}
}
