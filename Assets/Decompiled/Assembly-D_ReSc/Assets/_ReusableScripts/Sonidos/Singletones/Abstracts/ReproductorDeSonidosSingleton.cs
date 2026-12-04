using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Sonidos.Singletones.Abstracts
{
	public abstract class ReproductorDeSonidosSingleton<TReproductorDeSonidoSingleton, TReproductor> : Singleton<TReproductorDeSonidoSingleton> where TReproductorDeSonidoSingleton : ReproductorDeSonidosSingleton<TReproductorDeSonidoSingleton, TReproductor> where TReproductor : IReproductorDeSonidos
	{
		[SerializeField]
		private TReproductor m_reproductor;

		public TReproductor reproductor => m_reproductor;

		protected override void DoAwake()
		{
			base.DoAwake();
			if (m_reproductor == null)
			{
				throw new ArgumentNullException("m_reproductor", "m_reproductor null reference.");
			}
		}
	}
}
