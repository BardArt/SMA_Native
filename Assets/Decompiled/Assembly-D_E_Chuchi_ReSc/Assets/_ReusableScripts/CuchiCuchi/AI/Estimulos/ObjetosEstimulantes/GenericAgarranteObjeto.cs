using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes
{
	public class GenericAgarranteObjeto : AgarranteObjeto
	{
		private ModificableDeBool m_puedeAgarrandoPhysicsAND = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_startWorldPresionPoint;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_WorldPresionPointCentral;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_agarrando;

		public override bool agarrando => m_agarrando;

		public override bool agarrandoPhysicsAndAgarrandoUserControl => m_puedeAgarrandoPhysicsAND.And(m_agarrando);

		public override Vector3 currentAgarrandoPosicionCentral => m_WorldPresionPointCentral;

		public override Vector3 currentAgarrandoPosicionA => m_WorldPresionPointCentral;

		public override Vector3 currentAgarrandoPosicionB => m_WorldPresionPointCentral;

		public override Vector3 currentAgarrandoPosicionC => m_WorldPresionPointCentral;

		public override Vector3 currentAgarrandoPosicionD => m_WorldPresionPointCentral;

		public override Vector3 startAgarrandoPosicion => m_startWorldPresionPoint;

		public override ModificableDeBool puedeAgarrandoPhysicsAND => m_puedeAgarrandoPhysicsAND;

		public override bool EstaAgarrando(bool incluirObjectoPhysico, bool incluirSosteniendo, float? userInputToForze)
		{
			if (incluirSosteniendo && base.sosteniendo)
			{
				return true;
			}
			return m_agarrando;
		}

		public void ComenzarAgarrar(Vector3 startWorldPosition)
		{
			m_agarrando = true;
			m_startWorldPresionPoint = (m_WorldPresionPointCentral = startWorldPosition);
		}

		public void ActualizarAgarrarPosition(Vector3 worldPosition)
		{
			if (m_agarrando)
			{
				m_WorldPresionPointCentral = worldPosition;
			}
		}

		public void FinalizarAgarrado()
		{
			m_agarrando = false;
		}
	}
}
