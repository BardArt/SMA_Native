using System;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	[Obsolete("", true)]
	public abstract class UIElementoConLabelYDescripcion : UIElementoConLabel
	{
		public Text descripcion;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (descripcion == null)
			{
				throw new ArgumentNullException("descripcion", "descripcion null reference.");
			}
		}
	}
}
