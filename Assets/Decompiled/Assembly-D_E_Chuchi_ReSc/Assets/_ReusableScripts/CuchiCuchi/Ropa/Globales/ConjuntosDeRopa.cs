using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa.Globales
{
	public class ConjuntosDeRopa : AsyncSingleton<ConjuntosDeRopa>
	{
		[Serializable]
		public class ConjuntoPar
		{
			public string id;

			public MapaConjuntoDeRopa conjunto;
		}

		[SerializeField]
		private List<ConjuntoPar> m_Conjuntos = new List<ConjuntoPar>();

		private Dictionary<string, ConjuntoPar> m_ConjuntoPorKey;

		protected override void InitSyncData(bool esEditorTime)
		{
			base.InitSyncData(esEditorTime);
		}

		protected override IEnumerator PostInitData()
		{
			m_ConjuntoPorKey = m_Conjuntos.ToDictionary((ConjuntoPar m) => m.id);
			yield break;
		}

		public MapaConjuntoDeRopa GetConjunto(string id)
		{
			if (!m_ConjuntoPorKey.TryGetValue(id, out var value))
			{
				Debug.LogError("No se encontro conversacion de id " + id);
				return null;
			}
			return value.conjunto;
		}
	}
}
