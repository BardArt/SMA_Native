using System;

namespace com.ootii.Actors.Attributes
{
	[Serializable]
	public abstract class BasicAttribute : IAttribute
	{
		public string _ID = "";

		protected bool mIsValid = true;

		[NonSerialized]
		protected BasicAttributes mAttributes;

		public string ID => _ID;

		public virtual Type ValueType => null;

		public bool IsValid
		{
			get
			{
				return mIsValid;
			}
			set
			{
				mIsValid = value;
			}
		}

		public BasicAttributes Attributes
		{
			get
			{
				return mAttributes;
			}
			set
			{
				mAttributes = value;
			}
		}

		public virtual T1 GetValue<T1>()
		{
			return default(T1);
		}

		public virtual void SetValue<T1>(T1 rValue)
		{
		}
	}
}
