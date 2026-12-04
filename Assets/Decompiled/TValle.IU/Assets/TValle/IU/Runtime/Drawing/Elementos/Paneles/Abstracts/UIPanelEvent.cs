using System;
using UnityEngine.Events;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts
{
	[Serializable]
	public class UIPanelEvent : UnityEvent<string, object, IUIPanelConEventos>
	{
	}
}
