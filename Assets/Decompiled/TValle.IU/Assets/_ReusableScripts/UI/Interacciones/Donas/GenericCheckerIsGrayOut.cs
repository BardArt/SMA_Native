using System.Collections.Generic;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	public class GenericCheckerIsGrayOut : CustomMonobehaviour
	{
		public bool greyedOutEsHidden;

		private static List<ICheckerIsGreyOut> m_Checkers = new List<ICheckerIsGreyOut>();

		public void OnCheckGreyOut(EsGreyOutEventArgs args, object sender)
		{
			if (args.esGreyOut)
			{
				return;
			}
			try
			{
				base.transform.GetComponents(m_Checkers);
				for (int i = 0; i < m_Checkers.Count; i++)
				{
					if (m_Checkers[i]?.isGreyOut ?? false)
					{
						args.esGreyOut = true;
						if (greyedOutEsHidden)
						{
							args.greyedOutEsInvisible = true;
						}
						break;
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
