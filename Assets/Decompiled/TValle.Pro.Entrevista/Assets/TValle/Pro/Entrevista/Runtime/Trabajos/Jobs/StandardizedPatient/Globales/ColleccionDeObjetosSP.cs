using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.CustomMonoBehaviours.Runtime;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient.Globales
{
	public class ColleccionDeObjetosSP : InstantiatedSingleton<ColleccionDeObjetosSP>
	{
		[Serializable]
		public class Par
		{
			public string id;

			[InspectorName("Object")]
			public GameObject prefab;
		}

		[SerializeField]
		private Par[] m_Objetos;

		private Dictionary<string, GameObject> m_ObjetoDeId;

		public IReadOnlyList<Par> camillas => m_Objetos;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ObjetoDeId = m_Objetos.ToDictionary((Par c) => c.id, (Par p) => p.prefab);
		}

		public GameObject GetObject(string id)
		{
			if (m_ObjetoDeId.TryGetValue(id, out var value))
			{
				return value;
			}
			return null;
		}
	}
}
