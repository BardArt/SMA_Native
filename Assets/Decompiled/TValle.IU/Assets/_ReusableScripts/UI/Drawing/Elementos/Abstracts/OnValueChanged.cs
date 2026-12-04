using System;
using UnityEngine.Events;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	[Serializable]
	public class OnValueChanged : UnityEvent<IUIElementoConValor>
	{
	}
}
