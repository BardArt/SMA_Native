using System;
using UnityEngine;

namespace TValleCustomClases
{
	[Serializable]
	public class RealModificablePercentage : BaseModificable
	{
		public const float MaxValue = 100f;

		public const float MinValue = -100f;

		[Range(-100f, 100f)]
		[SerializeField]
		protected float m_Base;

		[Range(-100f, 100f)]
		[SerializeField]
		protected float m_Moded;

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
				return 1f;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public override float maxValue => 100f;

		public override float minValue => -100f;

		public RealModificablePercentage(float baseAmount)
			: base(baseAmount)
		{
		}

		public RealModificablePercentage()
		{
		}
	}
}
