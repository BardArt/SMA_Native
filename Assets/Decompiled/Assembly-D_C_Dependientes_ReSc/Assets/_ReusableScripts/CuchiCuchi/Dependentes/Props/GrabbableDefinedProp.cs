using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Props
{
	public class GrabbableDefinedProp : GrabbableProp, IDefinedProp
	{
		[Header("Tipo De Prop")]
		[SerializeField]
		protected TipoDeProp m_tipoDeProrp;

		TipoDeProp IDefinedProp.tipo => m_tipoDeProrp;
	}
}
