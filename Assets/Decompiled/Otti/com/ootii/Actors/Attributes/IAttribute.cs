using System;

namespace com.ootii.Actors.Attributes
{
	public interface IAttribute
	{
		string ID { get; }

		Type ValueType { get; }

		bool IsValid { get; set; }

		T1 GetValue<T1>();

		void SetValue<T1>(T1 rValue);
	}
}
