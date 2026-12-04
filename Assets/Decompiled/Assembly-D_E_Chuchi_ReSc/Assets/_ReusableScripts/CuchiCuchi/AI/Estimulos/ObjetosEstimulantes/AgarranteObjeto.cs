using Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes
{
	public abstract class AgarranteObjeto : ObjetoEstimulanteDeCharacter
	{
		private IAgarranteCharacter m_owner;

		[SerializeField]
		[ReadOnlyUI]
		private Object m_sosteniendoObj;

		public IAgarranteCharacter owner => m_owner;

		public abstract bool agarrando { get; }

		public abstract bool agarrandoPhysicsAndAgarrandoUserControl { get; }

		public abstract Vector3 currentAgarrandoPosicionCentral { get; }

		public abstract Vector3 currentAgarrandoPosicionA { get; }

		public abstract Vector3 currentAgarrandoPosicionB { get; }

		public abstract Vector3 currentAgarrandoPosicionC { get; }

		public abstract Vector3 currentAgarrandoPosicionD { get; }

		public abstract Vector3 startAgarrandoPosicion { get; }

		public abstract ModificableDeBool puedeAgarrandoPhysicsAND { get; }

		public bool sosteniendo => m_sosteniendoObj != null;

		public Object sosteniendoObj => m_sosteniendoObj;

		public void Init(IAgarranteCharacter Owner)
		{
			m_owner = Owner;
		}

		public abstract bool EstaAgarrando(bool incluirObjectoPhysico, bool incluirSosteniendo, float? userInputToForze);

		public void Sostener(Object obj)
		{
			if (m_sosteniendoObj != null)
			{
				DejarDeSostener();
			}
			if (obj is ISostenibleObjetoEvents)
			{
				((ISostenibleObjetoEvents)obj).OnSostenido(this);
			}
			m_sosteniendoObj = obj;
		}

		public void DejarDeSostener()
		{
			if (m_sosteniendoObj is ISostenibleObjetoEvents)
			{
				((ISostenibleObjetoEvents)m_sosteniendoObj).OnSoltado(this);
			}
			m_sosteniendoObj = null;
		}
	}
}
