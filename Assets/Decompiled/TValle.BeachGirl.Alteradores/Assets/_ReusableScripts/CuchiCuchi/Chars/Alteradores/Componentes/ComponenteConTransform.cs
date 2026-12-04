using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes
{
	public abstract class ComponenteConTransform<TAlterador> : ComponenteParaAlterador<TAlterador> where TAlterador : Alterador
	{
		protected readonly Transform transform;

		protected ComponenteConTransform(TAlterador alterador, Transform transform)
			: base(alterador)
		{
			if (transform == null)
			{
				throw new ArgumentNullException("transform", "transform null reference.");
			}
			this.transform = transform;
		}

		protected sealed override bool Updating()
		{
			return transform != null;
		}
	}
}
