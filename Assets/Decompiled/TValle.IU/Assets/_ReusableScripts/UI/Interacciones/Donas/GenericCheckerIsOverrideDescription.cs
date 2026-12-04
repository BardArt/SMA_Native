using System.Collections.Generic;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	public class GenericCheckerIsOverrideDescription : CustomMonobehaviour
	{
		private static List<IOverriderDescription> m_Checkers = new List<IOverriderDescription>();

		public void OnCheckIsOverrideDescription(DescriptionOverridedEventArgs args, object sender)
		{
			try
			{
				base.transform.GetComponents(m_Checkers);
				for (int i = 0; i < m_Checkers.Count; i++)
				{
					string text = m_Checkers[i]?.descriptionOverriding;
					if (!string.IsNullOrWhiteSpace(text))
					{
						if (!string.IsNullOrWhiteSpace(args.description))
						{
							args.description = args.description + "\n" + text;
						}
						else
						{
							args.description = text;
						}
					}
				}
			}
			finally
			{
				m_Checkers.Clear();
			}
		}
	}
}
