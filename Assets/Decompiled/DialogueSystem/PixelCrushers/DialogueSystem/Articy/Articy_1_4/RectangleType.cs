using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_1_4
{
	[Serializable]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/1.4/XmlContentExport_FullProject.xsd")]
	public class RectangleType
	{
		private float minXField;

		private float minYField;

		private float maxXField;

		private float maxYField;

		[XmlAttribute]
		public float MinX
		{
			get
			{
				return minXField;
			}
			set
			{
				minXField = value;
			}
		}

		[XmlAttribute]
		public float MinY
		{
			get
			{
				return minYField;
			}
			set
			{
				minYField = value;
			}
		}

		[XmlAttribute]
		public float MaxX
		{
			get
			{
				return maxXField;
			}
			set
			{
				maxXField = value;
			}
		}

		[XmlAttribute]
		public float MaxY
		{
			get
			{
				return maxYField;
			}
			set
			{
				maxYField = value;
			}
		}
	}
}
