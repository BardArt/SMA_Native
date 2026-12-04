using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets.TValle.BeachGirl
{
	public interface IFemaleSkins : IHitSkinnedCharacter, ISkinnedCharacter, IComponentStartable, IComponentAwakeable
	{
		SkinnedMeshRenderer amigdalas { get; }

		event Action<object> mainSkinsAdded;

		event Action<ArmatureSkins, Skin> skinAdded;

		event Action<ArmatureSkins, Skin> skinRemoved;
	}
}
