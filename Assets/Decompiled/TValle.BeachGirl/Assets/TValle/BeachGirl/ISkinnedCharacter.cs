using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets.TValle.BeachGirl
{
	public interface ISkinnedCharacter : IComponentStartable, IComponentAwakeable
	{
		IReadOnlyList<SkinnedMeshRenderer> mainSkinsRenderers { get; }

		TSkinAbstract AddSkin<TSkinAbstract, TSkin>(SkinnedMeshRenderer render, SkinConfig config, bool changeTransform, bool skinEsRendererParent, ICharacterSkinMeshConfig charConfig = null, Action<TSkinAbstract> beforeAdded = null, object extraData = null) where TSkinAbstract : Skin where TSkin : TSkinAbstract;

		TSkinAbstract AddSkin<TSkinAbstract>(Type skinType, SkinnedMeshRenderer render, SkinConfig config, bool changeTransform, bool skinEsRendererParent, ICharacterSkinMeshConfig charConfig = null, Action<TSkinAbstract> beforeAdded = null, object extraData = null, Transform ownArmature = null) where TSkinAbstract : Skin;
	}
}
