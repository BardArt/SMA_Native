using System.Collections.Generic;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public sealed class ActivableDe : ActivableDeInterfaceBase<IActivable>, IActivableAndOr
	{
		[SerializeField]
		[ConstraintType(typeof(IActivable))]
		private List<Object> m_targetsObjects = new List<Object>();

		protected override List<Object> targetSerializados => m_targetsObjects;

		protected override void SetState(bool active)
		{
			for (int i = 0; i < targetSerializados.Count; i++)
			{
				if (targetSerializados[i] is IActivable activable)
				{
					activable.activado = active;
				}
			}
		}
	}
}
