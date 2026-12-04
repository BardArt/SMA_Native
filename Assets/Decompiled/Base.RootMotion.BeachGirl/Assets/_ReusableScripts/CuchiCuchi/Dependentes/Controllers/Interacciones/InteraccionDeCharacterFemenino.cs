using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public abstract class InteraccionDeCharacterFemenino : InteraccionDeCharacter
	{
		[NonSerialized]
		[Obsolete("", true)]
		public TipoDePose posesValidas = (TipoDePose)(-1);

		[Header("Va a ser reemplazado por Interaction Checkers")]
		public TipoDePose posesNoValidas;
	}
}
