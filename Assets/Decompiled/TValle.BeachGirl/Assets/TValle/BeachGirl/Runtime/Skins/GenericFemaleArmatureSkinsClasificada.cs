using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Skins
{
	public class GenericFemaleArmatureSkinsClasificada : ArmatureSkinsClasificada
	{
		protected override void PoblarPartes(SkinPartes skinPartes, List<Skin> Skins, List<SkinnedMeshRenderer> mainRenderers)
		{
			MapaSingletonDeFemaleMainSkinsConfig instance = MapaSingleton<MapaSingletonDeFemaleMainSkinsConfig>.instance;
			FindSkinAndAdd(instance.head.ObtenerSkinName(), ref skinPartes.head, Skins);
			FindSkinAndAdd(instance.body.ObtenerSkinName(), ref skinPartes.body, Skins);
			FindSkinAndAdd(instance.scalp.ObtenerSkinName(), ref skinPartes.scalp, Skins);
			FindSkinAndAdd(instance.cejas.ObtenerSkinName(), ref skinPartes.cejas, Skins);
			FindSkinAndAdd(instance.ojos.ObtenerSkinName(), ref skinPartes.ojos, Skins);
			FindSkinAndAdd(instance.lengua.ObtenerSkinName(), ref skinPartes.lengua, Skins);
			FindSkinAndAdd(instance.dientes.ObtenerSkinName(), ref skinPartes.dientes, Skins);
			FindSkinAndAdd(instance.pesones.ObtenerSkinName(), ref skinPartes.pesones, Skins);
		}

		private void FindSkinAndAdd(string name, ref Skin r, List<Skin> Skins)
		{
			Skin skin = Skins.FirstOrDefault((Skin sk) => sk.name == name);
			r = skin;
		}
	}
}
