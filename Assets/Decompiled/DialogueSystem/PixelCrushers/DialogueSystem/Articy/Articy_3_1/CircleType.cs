using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_3_1
{
	[Serializable]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/3.1/XmlContentExport_FullProject.xsd")]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.1055.0")]
	public class CircleType
	{
		private float centerXField;

		private float centerYField;

		private float radiusField;

		[XmlAttribute]
		public float CenterX
		{
			get
			{
				return centerXField;
			}
			set
			{
				centerXField = value;
			}
		}

		[XmlAttribute]
		public float CenterY
		{
			get
			{
				return centerYField;
			}
			set
			{
				centerYField = value;
			}
		}

		[XmlAttribute]
		public float Radius
		{
			get
			{
				return radiusField;
			}
			set
			{
				radiusField = value;
			}
		}
	}
}
