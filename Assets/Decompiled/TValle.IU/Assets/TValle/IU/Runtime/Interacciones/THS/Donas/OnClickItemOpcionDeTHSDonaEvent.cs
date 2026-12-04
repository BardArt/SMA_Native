using System;
using UnityEngine.Events;

namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	[Serializable]
	public class OnClickItemOpcionDeTHSDonaEvent : UnityEvent<THSDonaController.CurrentUserData, THSDonaController, THSDonaController.RadialItemData, object>
	{
	}
}
