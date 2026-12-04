using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous.Activables
{
	public abstract class ActivableDeInterfaceBase<T_Target> : ActivableDeBase<T_Target> where T_Target : class
	{
		protected abstract List<Object> targetSerializados { get; }

		protected override void AddTargetIfValid(T_Target target)
		{
			Object obj = target as Object;
			if (obj != null)
			{
				targetSerializados.Add(obj);
			}
		}
	}
}
