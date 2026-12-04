using Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	public class TocanteObjeto : ObjetoEstimulanteDeCharacter
	{
		[SerializeField]
		private bool m_deshabilitadoParaTocar;

		[SerializeField]
		private ModificableDeBool m_deshabilitadoOR = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		public bool deshabilitadoParaTocar => m_deshabilitadoOR.Or(m_deshabilitadoParaTocar);

		public ModificableDeBool deshabilitadoParaTocarOR => m_deshabilitadoOR;
	}
}
