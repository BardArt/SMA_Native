using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public static class ___RopaTipoDeSingletonEXT___
	{
		[Obsolete("Se unificaron los mapas", true)]
		public static IRopaParaAvatar ObtenerMapaDeRopa(this RopaTipoDeSingleton tipo)
		{
			switch (tipo)
			{
			case RopaTipoDeSingleton.femenine:
				return AsyncSingleton<RopaParaAvatarUnificado>.instance;
			case RopaTipoDeSingleton.masculine:
				return AsyncSingleton<RopaParaAvatarMasculino>.instance;
			default:
				Debug.LogException(new ArgumentOutOfRangeException(tipo.ToString()));
				return null;
			}
		}
	}
}
