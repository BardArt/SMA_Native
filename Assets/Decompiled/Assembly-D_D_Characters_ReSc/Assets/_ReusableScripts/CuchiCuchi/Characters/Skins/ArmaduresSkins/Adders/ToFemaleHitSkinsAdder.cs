using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.ArmaduresSkins.Adders
{
	public abstract class ToFemaleHitSkinsAdder<T_toAdd> : ToHitSkinsAdder<FemaleSkins, T_toAdd> where T_toAdd : Component
	{
		public List<HitPartEnum> ignorarSkins = new List<HitPartEnum>();

		protected override bool IsIgnored(IHitSkin hitskin)
		{
			HitSkin hitSkin = hitskin as HitSkin;
			if (!(hitSkin == null))
			{
				return ignorarSkins.Contains(hitSkin.hitParte);
			}
			return true;
		}
	}
}
