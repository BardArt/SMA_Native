using UnityEngine;

namespace Assets._ReusableScripts.Consolidaciones
{
	public interface IConsolidable
	{
		void Destruir();

		void Consolidar(Object contexto);

		bool VerificarOnEDITOR(Object contexto);
	}
}
