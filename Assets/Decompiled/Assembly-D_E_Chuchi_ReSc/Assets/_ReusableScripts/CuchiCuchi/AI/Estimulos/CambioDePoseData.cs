using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	[Serializable]
	public struct CambioDePoseData
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_ejecutarAnimacionForzando;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_unaSolaVez;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_fueConsentido_O_Obligado;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_cambiaPoseActual;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_tryUsarTransicion;

		[ReadOnlyUI]
		[SerializeField]
		private ParteQuePuedeEstimular m_estimulante;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_CambioConVelocidad;

		[ReadOnlyUI]
		[SerializeField]
		private float m_VelocidadDeCambio;

		[NonSerialized]
		private IReadOnlyList<ParteDelCuerpoHumano> m_referenciaDeExponiendoPartes;

		[NonSerialized]
		private IReadOnlyCollection<int> m_referenciaDeExponiendoPartesSet;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_transformEstimulado;

		[ReadOnlyUI]
		[SerializeField]
		private Character m_por;

		[ReadOnlyUI]
		[SerializeField]
		private int m_poseID;

		public bool unaSolaVez => m_unaSolaVez;

		public ParteQuePuedeEstimular estimulante => m_estimulante;

		public Character por => m_por;

		public int poseID => m_poseID;

		public Transform transformEstimulado => m_transformEstimulado;

		public IReadOnlyCollection<int> referenciaDeExponiendoPartesSet => m_referenciaDeExponiendoPartesSet;

		public IReadOnlyList<ParteDelCuerpoHumano> referenciaDeExponiendoPartes => m_referenciaDeExponiendoPartes;

		public bool ejecutarAnimacionForzando => m_ejecutarAnimacionForzando;

		public bool cambioConVelocidad => m_CambioConVelocidad;

		public float velocidadDeCambio => m_VelocidadDeCambio;

		public bool fueConsentido => m_fueConsentido_O_Obligado;

		public bool cambiaPoseActual => m_cambiaPoseActual;

		public bool tryUsarTransicion => m_tryUsarTransicion;

		public bool ExponiendoPartesEsValido
		{
			get
			{
				if (m_referenciaDeExponiendoPartesSet != null && m_referenciaDeExponiendoPartes != null && m_referenciaDeExponiendoPartesSet.Count > 0)
				{
					return m_referenciaDeExponiendoPartes.Count > 0;
				}
				return false;
			}
		}

		public CambioDePoseData(Character PorCharacter, bool UnaSolaVez, int PoseID, Transform Estimulado, bool FueConsentimiento, bool EjecutarAnimacionForzando, bool CambiaPoseActual, bool TryUsarTransicion, float? VelocidadDeCambio, ParteQuePuedeEstimular Estimulante, IReadOnlyList<ParteDelCuerpoHumano> ReferenciaDeExponiendoPartes, IReadOnlyCollection<int> ReferenciaDeExponiendoPartesSet)
		{
			if (PorCharacter == null)
			{
				throw new ArgumentNullException("PorCharacter", "PorCharacter null reference.");
			}
			if (Estimulado == null)
			{
				throw new ArgumentNullException("Estimulado", "Estimulado null reference.");
			}
			if (ReferenciaDeExponiendoPartes.Count == 0)
			{
				throw new InvalidOperationException("ReferenciaDeExponiendoPartes count 0.");
			}
			if (ReferenciaDeExponiendoPartesSet.Count != ReferenciaDeExponiendoPartes.Count)
			{
				Debug.LogError("Cantidad de partes expuestas no es la misma entre Set y Lista");
			}
			if (PoseID == 0)
			{
				throw new InvalidOperationException("Pose id no puede ser zero");
			}
			m_referenciaDeExponiendoPartesSet = ReferenciaDeExponiendoPartesSet;
			m_referenciaDeExponiendoPartes = ReferenciaDeExponiendoPartes;
			m_ejecutarAnimacionForzando = EjecutarAnimacionForzando;
			m_fueConsentido_O_Obligado = FueConsentimiento;
			m_unaSolaVez = UnaSolaVez;
			m_transformEstimulado = Estimulado;
			m_por = PorCharacter;
			m_poseID = PoseID;
			m_cambiaPoseActual = CambiaPoseActual;
			m_estimulante = Estimulante;
			m_tryUsarTransicion = TryUsarTransicion;
			m_CambioConVelocidad = VelocidadDeCambio.HasValue;
			m_VelocidadDeCambio = VelocidadDeCambio.GetValueOrDefault();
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
