using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	public abstract class BasePar
	{
		[Range(0f, 100f)]
		public float puntaje = 100f;

		public BasePar()
		{
			puntaje = 100f;
		}
	}
}
