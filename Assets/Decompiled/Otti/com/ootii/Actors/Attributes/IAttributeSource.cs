using System;

namespace com.ootii.Actors.Attributes
{
	public interface IAttributeSource
	{
		bool AttributeExists(string rAttributeID);

		bool AttributesExist(string rAttributeIDs, bool rRequireAll = true);

		Type GetAttributeType(string rAttributeID);

		T GetAttributeValue<T>(string rAttributeID, T rDefault = default(T));

		void SetAttributeValue<T>(string rAttributeID, T rValue);
	}
}
