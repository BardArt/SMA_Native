using System;
using System.Xml;

namespace com.ootii.Helpers
{
	public class XMLHelper
	{
		public static void SetAttribute(XmlNode rXML, string rName, string rValue)
		{
			if (rXML != null)
			{
				((XmlElement)rXML).SetAttribute(rName, rValue);
			}
		}

		public static T GetAttribute<T>(XmlNode rXML, string rName)
		{
			T result = default(T);
			if (rXML == null)
			{
				return result;
			}
			XmlElement xmlElement = (XmlElement)rXML;
			if (!xmlElement.HasAttribute(rName))
			{
				return result;
			}
			return (T)Convert.ChangeType(xmlElement.GetAttribute(rName), typeof(T));
		}

		public static string GetAttribute(string rXML, string rName)
		{
			int num = rXML.IndexOf("t=\"");
			if (num >= 0)
			{
				int num2 = rXML.IndexOf("\"", num + 3);
				if (num2 >= 0)
				{
					return rXML.Substring(num + 3, num2 - (num + 3));
				}
			}
			return "";
		}
	}
}
