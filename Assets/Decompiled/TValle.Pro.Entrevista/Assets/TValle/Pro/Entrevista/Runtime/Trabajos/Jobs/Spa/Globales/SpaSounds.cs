using Assets.Base.CustomMonoBehaviours.Runtime;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa.Globales
{
	public class SpaSounds : InstantiatedSingleton<SpaSounds>
	{
		[SerializeField]
		private AudioSource m_tip;

		[SerializeField]
		private AudioSource m_alarm;

		public AudioSource tip => m_tip;

		public AudioSource alarm => m_alarm;
	}
}
