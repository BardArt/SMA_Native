using System;
using System.Runtime.CompilerServices;

namespace Assets.TValle.Tools.Runtime.UI
{
	public abstract class TValleUIAttribute : Attribute
	{
		private readonly int order_;

		private int? m_orderOverriden;

		public int Order
		{
			get
			{
				if (!m_orderOverriden.HasValue)
				{
					return order_;
				}
				return m_orderOverriden.Value;
			}
		}

		public int orderOverriden
		{
			get
			{
				return m_orderOverriden.GetValueOrDefault();
			}
			set
			{
				m_orderOverriden = value;
			}
		}

		public TValleUIAttribute([CallerLineNumber] int order = 0)
		{
			order_ = order;
		}
	}
}
