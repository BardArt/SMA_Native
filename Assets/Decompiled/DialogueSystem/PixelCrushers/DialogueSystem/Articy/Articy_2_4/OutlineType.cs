using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PixelCrushers.DialogueSystem.Articy.Articy_2_4
{
	[Serializable]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://www.nevigo.com/schemas/articydraft/2.4/XmlContentExport_FullProject.xsd")]
	[GeneratedCode("xsd", "2.0.50727.3038")]
	public class OutlineType
	{
		private string colorField;

		private int sizeField;

		private StrokeStyleType styleField;

		[XmlAttribute]
		public string Color
		{
			get
			{
				return colorField;
			}
			set
			{
				colorField = value;
			}
		}

		[DefaultValue(1)]
		[XmlAttribute]
		public int Size
		{
			get
			{
				return sizeField;
			}
			set
			{
				sizeField = value;
			}
		}

		[DefaultValue(StrokeStyleType.Solid)]
		[XmlAttribute]
		public StrokeStyleType Style
		{
			get
			{
				return styleField;
			}
			set
			{
				styleField = value;
			}
		}

		public OutlineType()
		{
			sizeField = 1;
			styleField = StrokeStyleType.Solid;
		}
	}
}
