using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.ArmaduresSkins.Adders
{
	public abstract class ToMaleHitSkinsAdder<T_toAdd> : ToHitSkinsAdder<MaleSkins, T_toAdd> where T_toAdd : Component
	{
		protected override bool IsIgnored(IHitSkin hitskin)
		{
			return false;
		}
	}
}
