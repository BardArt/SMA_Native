using System.Collections.Generic;
using Assets._ReusableScripts.Miscellaneous.Activables;
using UnityEngine;

namespace Assets.Base.Activables.Runtime
{
	public class EnabableDeRenderers : ActivableDeUnityObjects<Renderer>, IActivableAndOr
	{
		[CoolArrayItem]
		[SerializeField]
		private List<Renderer> m_targets = new List<Renderer>();

		protected override List<Renderer> targetSerializados => m_targets;

		protected override void SetState(bool active)
		{
			for (int i = 0; i < targetSerializados.Count; i++)
			{
				Renderer renderer = targetSerializados[i];
				if (renderer != null)
				{
					renderer.enabled = active;
				}
			}
		}
	}
}
