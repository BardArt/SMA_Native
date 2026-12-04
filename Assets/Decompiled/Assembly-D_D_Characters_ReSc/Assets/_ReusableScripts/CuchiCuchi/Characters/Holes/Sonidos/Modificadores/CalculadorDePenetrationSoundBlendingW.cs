using Assets._ReusableScripts.CuchiCuchi.Holes.Sonidos;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	[RequireComponent(typeof(ReporductorDeSonidosConstantesDeHolePenetracion))]
	public abstract class CalculadorDePenetrationSoundBlendingW : CalculadorDePenetrationSoundBlendingWBase
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			base.reproductor.calculandoBlendingWeight += OnCalculandoBlendingWeight;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (base.reproductor != null)
			{
				base.reproductor.calculandoBlendingWeight -= OnCalculandoBlendingWeight;
			}
		}

		protected abstract void OnCalculandoBlendingWeight(SonidoBlendingExtraData data, SonidoProductor productor, ReporductorDeSonidosConstantesDeHolePenetracion sender);
	}
}
