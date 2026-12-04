namespace com.ootii.Actors.Attributes
{
	public class BasicAttributeFloat : BasicAttributeTyped<float>
	{
		public float _MinValue = float.MinValue;

		public float _MaxValue = float.MaxValue;

		public float MinValue
		{
			get
			{
				return _MinValue;
			}
			set
			{
				_MinValue = value;
				if (_Value < _MinValue)
				{
					Value = _MinValue;
				}
			}
		}

		public float MaxValue
		{
			get
			{
				return _MaxValue;
			}
			set
			{
				_MaxValue = value;
				if (_Value > _MaxValue)
				{
					Value = _MaxValue;
				}
			}
		}

		public override float Value
		{
			get
			{
				return _Value;
			}
			set
			{
				if (value < _MinValue)
				{
					value = _MinValue;
				}
				else if (value > _MaxValue)
				{
					value = _MaxValue;
				}
				base.Value = value;
			}
		}
	}
}
