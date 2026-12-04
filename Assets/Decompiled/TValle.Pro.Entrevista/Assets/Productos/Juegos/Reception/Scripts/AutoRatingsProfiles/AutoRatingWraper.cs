using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	[Serializable]
	public class AutoRatingWraper
	{
		[HideInInspector]
		public int modo;

		public InterpretacionSimple simple;

		public InterpretacionCompletaDeFemale completa;
	}
}
