using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public sealed class EnabableDe : ActivableDeUnityObjects<Behaviour>, IActivableAndOr
	{
		[CoolArrayItem]
		[SerializeField]
		private List<Behaviour> m_targets = new List<Behaviour>();

		protected override List<Behaviour> targetSerializados => m_targets;

		protected override void SetState(bool active)
		{
			for (int i = 0; i < targetSerializados.Count; i++)
			{
				Behaviour behaviour = targetSerializados[i];
				if (behaviour != null)
				{
					behaviour.enabled = active;
				}
			}
		}
	}
}
