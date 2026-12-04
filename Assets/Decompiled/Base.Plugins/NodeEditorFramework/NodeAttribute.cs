using System;

namespace NodeEditorFramework
{
	public class NodeAttribute : Attribute
	{
		public bool hide { get; private set; }

		public string contextText { get; private set; }

		public NodeAttribute(bool HideNode, string ReplacedContextText)
		{
			hide = HideNode;
			contextText = ReplacedContextText;
		}
	}
}
