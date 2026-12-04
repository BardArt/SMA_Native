using System;
using UnityEngine;

namespace Assets._ReusableScripts.Tiempo
{
	[Serializable]
	public class EventoUnico : Evento
	{
		[Tooltip("inclusivo")]
		public UDateTime startDateTime;

		[Tooltip("exclusivo")]
		public UDateTime endDateTime;

		public override DateTime StartDateTime => startDateTime;

		public override DateTime EndDateTime => endDateTime;

		public float GetLifeTimeWeight(DateTime now)
		{
			double totalSeconds = (EndDateTime - StartDateTime).TotalSeconds;
			if (totalSeconds <= 0.0)
			{
				return 0f;
			}
			return (float)Math.Clamp((now - StartDateTime).TotalSeconds / totalSeconds, 0.0, 1.0);
		}
	}
}
