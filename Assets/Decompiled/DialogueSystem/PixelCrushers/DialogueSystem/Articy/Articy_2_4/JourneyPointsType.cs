using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_4
{
	[Serializable]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.4/XmlContentExport_FullProject.xsd")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[DebuggerStepThrough]
	public class JourneyPointsType
	{
		private JourneyPointType[] journeyPointField;

		private int countField;

		[XmlElement("JourneyPoint")]
		public JourneyPointType[] JourneyPoint
		{
			get
			{
				return journeyPointField;
			}
			set
			{
				journeyPointField = value;
			}
		}

		[XmlAttribute]
		public int Count
		{
			get
			{
				return countField;
			}
			set
			{
				countField = value;
			}
		}
	}
}
