using System;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica
{
	[Serializable]
	public struct GeneItem
	{
		public object identificador;

		public float valor;

		public bool sensible;

		public bool volatil;

		public bool EsIgualA(ref GeneItem other, float umbral, out float score)
		{
			if (sensible)
			{
				umbral *= 1.75f;
			}
			if (other.sensible)
			{
				umbral *= 1.75f;
			}
			float num = Mathf.Abs(valor - other.valor);
			score = Mathf.InverseLerp(umbral, 0f, num).OutPow(3f);
			return num <= umbral;
		}
	}
}
