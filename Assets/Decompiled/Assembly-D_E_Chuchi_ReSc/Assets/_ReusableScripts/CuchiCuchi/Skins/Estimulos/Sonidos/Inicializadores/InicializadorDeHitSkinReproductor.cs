using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Estimulos.Sonidos.Inicializadores
{
	[RequireComponent(typeof(IReproductorDeSonidoDeToques))]
	public class InicializadorDeHitSkinReproductor : CustomUpdatedMonobehaviourBase
	{
		public bool paraPadre;

		public List<HitPartEnum> paraHitSkins = new List<HitPartEnum>();

		public List<BodyPartEnum> paraEmulatedHitSkins = new List<BodyPartEnum>();

		[Header("DEbuging")]
		public RerpoductorHitSkinsTouchParaManyHelpler.TipoDeHitSkinsDebug usarDebug;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			GetComponent<IReproductorDeSonidoDeToques>().TrySetEstimulables(paraHitSkins, paraEmulatedHitSkins, paraPadre);
		}
	}
}
