using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	[Serializable]
	public struct ManipulacionDeBoneData
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_ForzandoMovimientoDeBone;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_FueConsentido;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_transformEstimulado;

		[ReadOnlyUI]
		[SerializeField]
		private Character m_por;

		[ReadOnlyUI]
		[SerializeField]
		private ParteDelCuerpoHumano m_manipulando;

		public Character por => m_por;

		public Transform transformEstimulado => m_transformEstimulado;

		public ParteDelCuerpoHumano manipulando => m_manipulando;

		public bool forzandoMovimientoDeBone => m_ForzandoMovimientoDeBone;

		public bool fueConsentido => m_FueConsentido;

		public ManipulacionDeBoneData(Character PorCharacter, Transform Estimulado, bool FueConsentido, bool ForzandoMovimientoDeBone, ParteDelCuerpoHumano Manipulando)
		{
			if (PorCharacter == null)
			{
				throw new ArgumentNullException("PorCharacter", "PorCharacter null reference.");
			}
			if (Estimulado == null)
			{
				throw new ArgumentNullException("Estimulado", "Estimulado null reference.");
			}
			m_manipulando = Manipulando;
			m_ForzandoMovimientoDeBone = ForzandoMovimientoDeBone;
			m_FueConsentido = FueConsentido;
			m_transformEstimulado = Estimulado;
			m_por = PorCharacter;
		}

		public static bool TryObtenerCharacter(UnityEngine.Object por, out Character result)
		{
			Character character = por as Character;
			if (character != null)
			{
				result = character;
				return true;
			}
			result = por.GetComponentEnRoot<Character>();
			if (result != null)
			{
				return true;
			}
			Debug.LogWarning(por.GetType().Name + " no es compatible para añadir a EstimuledBy", por);
			result = null;
			return false;
		}
	}
}
