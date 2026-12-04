using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine.UI;

namespace Assets.Tiempo.UI
{
	public class EventMessagesUI : Singleton<EventMessagesUI>
	{
		public Image mainMessaje;

		public Text mainMessajeText;

		public Text subMessajeText;

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
			if (mainMessaje == null)
			{
				throw new ArgumentNullException("mainMessaje", "mainMessaje null reference.");
			}
			if (mainMessajeText == null)
			{
				throw new ArgumentNullException("mainMessajeText", "mainMessajeText null reference.");
			}
			if (subMessajeText == null)
			{
				throw new ArgumentNullException("subMessajeText", "subMessajeText null reference.");
			}
		}
	}
}
