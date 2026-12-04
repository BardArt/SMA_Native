using System;
using UnityEngine.Events;

namespace Assets.TValle.IU.Runtime.Interacciones.THS.Donas
{
	[Serializable]
	public class OnInteractDeTHSDonaEvent : UnityEvent<THSDonaController.CurrentUserData, THSDonaController, object>
	{
	}
}
