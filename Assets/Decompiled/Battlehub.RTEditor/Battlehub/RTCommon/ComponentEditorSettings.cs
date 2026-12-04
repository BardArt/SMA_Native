using System;

namespace Battlehub.RTCommon
{
	[Obsolete]
	public struct ComponentEditorSettings
	{
		public bool ShowResetButton;

		public bool ShowExpander;

		public bool ShowEnableButton;

		public bool ShowRemoveButton;

		public ComponentEditorSettings(bool showExpander, bool showResetButton, bool showEnableButton, bool showRemoveButton)
		{
			ShowResetButton = showResetButton;
			ShowExpander = showExpander;
			ShowEnableButton = showEnableButton;
			ShowRemoveButton = showRemoveButton;
		}
	}
}
