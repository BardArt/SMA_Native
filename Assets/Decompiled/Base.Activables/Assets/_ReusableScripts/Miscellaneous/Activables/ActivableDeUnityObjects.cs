using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public abstract class ActivableDeUnityObjects<T_Target> : ActivableDeBase<T_Target> where T_Target : Object
	{
		protected abstract List<T_Target> targetSerializados { get; }

		protected override void AddTargetIfValid(T_Target target)
		{
			if (target != null)
			{
				targetSerializados.Add(target);
			}
		}
	}
}
