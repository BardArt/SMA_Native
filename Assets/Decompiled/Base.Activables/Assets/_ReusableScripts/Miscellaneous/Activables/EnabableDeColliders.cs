using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public sealed class EnabableDeColliders : ActivableDeUnityObjects<Collider>, IActivableAndOr
	{
		[CoolArrayItem]
		[SerializeField]
		private List<Collider> m_targets = new List<Collider>();

		protected override List<Collider> targetSerializados => m_targets;

		protected override void SetState(bool active)
		{
			for (int i = 0; i < targetSerializados.Count; i++)
			{
				Collider collider = targetSerializados[i];
				if (collider != null)
				{
					collider.enabled = active;
				}
			}
		}
	}
}
