using System.Collections.Generic;
using System.Linq;
using Assets.Base.CustomMonoBehaviours.Runtime;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa.Globales
{
	public class ColleccionDeCamillas : InstantiatedSingleton<ColleccionDeCamillas>
	{
		[SerializeField]
		private Transform m_interaccionesDeCeloRoot;

		[SerializeField]
		private Light m_smallCamillaLuz;

		[SerializeField]
		private Light m_bigCamillaLuz;

		[SerializeField]
		private Camilla[] m_camillas;

		private Dictionary<string, Camilla> m_camillaDeId;

		public IReadOnlyList<Camilla> camillas => m_camillas;

		public Transform interaccionesDeCeloRoot => m_interaccionesDeCeloRoot;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_camillaDeId = m_camillas.ToDictionary((Camilla c) => c.id);
		}

		public void UsandoCamillaGrande()
		{
			m_smallCamillaLuz.enabled = false;
			m_bigCamillaLuz.enabled = true;
		}

		public void UsandoCamillaNormal()
		{
			m_smallCamillaLuz.enabled = true;
			m_bigCamillaLuz.enabled = false;
		}

		public Camilla GetCamilla(string id, bool updatedGotos)
		{
			if (m_camillaDeId.TryGetValue(id, out var value))
			{
				if (updatedGotos)
				{
					CamillaGotosPositionsToClientBodyParts componentInChildren = value.GetComponentInChildren<CamillaGotosPositionsToClientBodyParts>();
					CamillaBigGotosPositionsToClientBody componentInChildren2 = value.GetComponentInChildren<CamillaBigGotosPositionsToClientBody>();
					componentInChildren?.UpdateGOTOs();
					componentInChildren2?.UpdateGOTOs();
				}
				return value;
			}
			return null;
		}
	}
}
