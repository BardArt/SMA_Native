using System;
using UnityEngine;

namespace TValleCustomClases
{
	[Serializable]
	public class RealAngleModificable : BaseModificable
	{
		public const float MaxValue = 180f;

		public const float MinValue = -180f;

		[Range(-180f, 180f)]
		[SerializeField]
		protected float m_Base;

		[Range(-180f, 180f)]
		[SerializeField]
		protected float m_Moded;

		[Range(-1000000f, 1000000f)]
		[SerializeField]
		protected float m_PercentModed;

		protected override float Base
		{
			get
			{
				return m_Base;
			}
			set
			{
				m_Base = value;
			}
		}

		protected override float Moded
		{
			get
			{
				return m_Moded;
			}
			set
			{
				m_Moded = value;
			}
		}

		protected override float PercentModed
		{
			get
			{
				return m_PercentModed;
			}
			set
			{
				m_PercentModed = value;
			}
		}

		public override float maxValue => 180f;

		public override float minValue => -180f;

		public RealAngleModificable(float baseAmount)
			: base(baseAmount)
		{
		}

		public RealAngleModificable()
		{
		}
	}
}
