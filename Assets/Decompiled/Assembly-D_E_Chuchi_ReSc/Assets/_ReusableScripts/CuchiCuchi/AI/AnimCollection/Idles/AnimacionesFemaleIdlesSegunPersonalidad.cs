using System;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics.AnimCollection;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.AnimCollection.Idles
{
	[Obsolete("", true)]
	public class AnimacionesFemaleIdlesSegunPersonalidad : ColleccionDeAnimacionesEvaluablesBase<AnimacionesFemaleIdlesSegunPersonalidad, AnimacionesFemaleIdlesSegunPersonalidad.Item>
	{
		[Serializable]
		public class Item : AnimacionEvaluableItemBase
		{
			[HideInInspector]
			[SerializeField]
			private int m_ID;

			public PersonalidadDinamica para = new PersonalidadDinamica();

			[Obsolete("", true)]
			public override int ID => m_ID;
		}
	}
}
