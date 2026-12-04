using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins
{
	public abstract class ArmatureSkinsClasificada : ArmatureSkins
	{
		[Serializable]
		public class SkinPartes
		{
			public Skin head;

			public Skin body;

			public Skin scalp;

			public Skin cejas;

			[Obsolete("", true)]
			public Skin cejaR;

			[Obsolete("", true)]
			public Skin cejaL;

			public Skin ojos;

			public Skin lengua;

			public Skin dientes;

			public Skin pesones;
		}

		[ReadOnlyUI]
		[SerializeField]
		private SkinPartes m_SkinPartes = new SkinPartes();

		public SkinPartes skinPartes => m_SkinPartes;

		public sealed override Skin mainSkin => m_SkinPartes.body;

		protected override void OnMainSkinsCreated(List<Skin> Skins, List<SkinnedMeshRenderer> mainRenderers)
		{
			base.OnMainSkinsCreated(Skins, mainRenderers);
			PoblarPartes(m_SkinPartes, Skins, mainRenderers);
		}

		protected abstract void PoblarPartes(SkinPartes skinPartes, List<Skin> Skins, List<SkinnedMeshRenderer> mainRenderers);
	}
}
