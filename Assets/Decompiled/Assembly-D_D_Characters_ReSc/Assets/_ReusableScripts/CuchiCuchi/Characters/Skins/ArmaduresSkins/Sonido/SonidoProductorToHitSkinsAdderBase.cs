using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Adders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.ArmaduresSkins.Sonido
{
	public abstract class SonidoProductorToHitSkinsAdderBase<TProductor> : SonidoBehaviourAdder<TProductor> where TProductor : SonidoProductor
	{
		private List<TProductor> m_added;

		public List<HitPartEnum> ignorarSkins = new List<HitPartEnum>();

		public List<HitSkinTexturaPar> texturaOverrides = new List<HitSkinTexturaPar>();

		public List<HitSkinFormaPar> formaOverrides = new List<HitSkinFormaPar>();

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			textura = TexturaDeObjetoSonoro.skin;
			forma = FormaDeObjetoSonoro.macisa;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			FemaleSkins componentEnRoot = this.GetComponentEnRoot<FemaleSkins>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("femaleSkins", "femaleSkins null reference.");
			}
			if (componentEnRoot.isStared)
			{
				FemaleSkinsStared(componentEnRoot);
			}
			else
			{
				componentEnRoot.stared += FemaleSkinsStared;
			}
		}

		private void FemaleSkinsStared(object sender)
		{
			if (((FemaleSkins)sender).hitSkins.useSkins)
			{
				OnAddBehaviour();
			}
		}

		protected override void AddBehaviour()
		{
			FemaleSkins componentEnRoot = this.GetComponentEnRoot<FemaleSkins>();
			m_added = new List<TProductor>();
			for (int i = 0; i < componentEnRoot.hitSkins.hitSkins.Count; i++)
			{
				HitSkin s = componentEnRoot.hitSkins.hitSkins[i] as HitSkin;
				if (s == null || ignorarSkins.Contains(s.hitParte))
				{
					continue;
				}
				Rigidbody rigid = s.rigid;
				TProductor val = (((object)rigid != null) ? rigid.GetComponentNotNull<TProductor>() : null);
				if (!(val == null))
				{
					SetConfig(val);
					HitSkinTexturaPar hitSkinTexturaPar = texturaOverrides.FirstOrDefault((HitSkinTexturaPar par) => par.hitSkin == s.hitParte);
					HitSkinFormaPar hitSkinFormaPar = formaOverrides.FirstOrDefault((HitSkinFormaPar par) => par.hitSkin == s.hitParte);
					if (hitSkinTexturaPar != null)
					{
						val.textura = hitSkinTexturaPar.textura;
					}
					if (hitSkinFormaPar != null)
					{
						val.forma = hitSkinFormaPar.forma;
					}
					m_added.Add(val);
					OnSonidoProductorAdded(val);
				}
			}
		}

		protected abstract void OnSonidoProductorAdded(TProductor added);
	}
}
