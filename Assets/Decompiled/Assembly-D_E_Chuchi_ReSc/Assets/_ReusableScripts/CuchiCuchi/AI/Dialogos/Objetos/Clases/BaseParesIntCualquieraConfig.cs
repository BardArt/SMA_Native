using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	[Serializable]
	public class BaseParesIntCualquieraConfig
	{
		[Header("Si es true, a la hora de calcular el puntaje, se retorna el puntajeParaCualquiera, en lugar del puntaje minimo que tiende a ser igual a zero")]
		public bool cualquieraFlag = true;

		public float puntajeParaCualquiera = 100f;
	}
}
