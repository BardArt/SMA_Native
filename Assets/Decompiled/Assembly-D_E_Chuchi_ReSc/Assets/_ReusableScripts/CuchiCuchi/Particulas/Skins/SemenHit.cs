using System;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Particulas.Skins
{
	[Serializable]
	public class SemenHit : IClearable
	{
		public ParteDelCuerpoHumano parteImpactada;

		public TipoDeSemen tipo;

		public float velocidad;

		public IPeneSimple pene;

		public Vector3 intersection;

		public Vector3 normal;

		public void Clear()
		{
			parteImpactada = ParteDelCuerpoHumano.pecho;
			tipo = TipoDeSemen.semen;
			velocidad = 0f;
			pene = null;
			intersection = Vector3.zero;
			normal = Vector3.zero;
		}
	}
}
