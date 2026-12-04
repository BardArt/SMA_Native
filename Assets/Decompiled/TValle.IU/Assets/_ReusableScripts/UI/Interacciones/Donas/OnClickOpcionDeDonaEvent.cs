using System;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using UnityEngine.Events;

namespace Assets._ReusableScripts.UI.Interacciones.Donas
{
	[Serializable]
	public class OnClickOpcionDeDonaEvent : UnityEvent<BotonElementConValor, DonaDeInteraccion>
	{
	}
}
