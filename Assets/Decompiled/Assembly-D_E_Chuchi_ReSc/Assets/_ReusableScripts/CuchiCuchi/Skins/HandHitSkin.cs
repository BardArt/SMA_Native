using System;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public class HandHitSkin : NonSkinnedHitSkin<HandHitSkin.Colliders>
	{
		[Serializable]
		public class Colliders : BaseColliders
		{
			public CreadorDeCollidersParaManos.Colliders colliders;

			public void Init(HandHitSkin owner)
			{
				colliders = owner.m_Creador.colliders;
			}
		}

		[Serializable]
		public class Medidas : CreadorDeCollidersParaManos.Medidas
		{
			public Medidas()
			{
				handAncho = 0.02f;
				thumbProximal = 0.022f;
				thumbIntermediate = 0.016f;
				thumbDistal = 0.011f;
				indexProximal = 0.012f;
				indexIntermediate = 0.009f;
				indexDistal = 0.008f;
				middleProximal = 0.013f;
				middleIntermediate = 0.01f;
				middleDistal = 0.0085f;
				ringProximal = 0.012f;
				ringIntermediate = 0.009f;
				ringDistal = 0.008f;
				littleProximal = 0.011f;
				littleIntermediate = 0.007f;
				littleDistal = 0.006f;
			}
		}

		[SerializeField]
		private CreadorDeCollidersParaManos m_Creador;

		[ReadOnlyUI]
		[SerializeField]
		private Side m_side;

		public Medidas localMedidas = new Medidas();

		public CreadorDeCollidersParaManos credorDeColliders => m_Creador;

		public sealed override BodyPartEnum parte
		{
			get
			{
				switch (m_side)
				{
				case Side.L:
					return BodyPartEnum.mano_L;
				case Side.R:
					return BodyPartEnum.mano_R;
				case Side.none:
				case Side.F:
				case Side.B:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		public sealed override Side side => m_side;

		public virtual void Init(Side handSide, Skin VisualSkin, IHandBoneMap handBonesMap)
		{
			if (handBonesMap == null)
			{
				throw new ArgumentNullException("handBonesMap", "handBonesMap null reference.");
			}
			Init(handSide, Vector3.forward, VisualSkin, handBonesMap);
		}

		public virtual void Init(Side handSide, Skin VisualSkin)
		{
			Init(handSide, Vector3.forward, VisualSkin);
		}

		public virtual void Init(Side handSide, Vector3 localForward, Skin VisualSkin, IHandBoneMap handBonesMap = null)
		{
			Transform boneTransform;
			HitPartEnum hitPartEnum;
			CreadorDeCollidersParaManos.Side side;
			switch (handSide)
			{
			case Side.L:
				boneTransform = base.owner.animator.GetBoneTransform(HumanBodyBones.LeftHand);
				hitPartEnum = HitPartEnum.mano_L;
				side = CreadorDeCollidersParaManos.Side.l;
				break;
			case Side.R:
				boneTransform = base.owner.animator.GetBoneTransform(HumanBodyBones.RightHand);
				hitPartEnum = HitPartEnum.mano_R;
				side = CreadorDeCollidersParaManos.Side.r;
				break;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			m_side = handSide;
			m_Creador = new CreadorDeCollidersParaManos(side, base.owner.animator, this, boneTransform);
			m_Creador.overrideUpdateEvent = GlobalUpdater.UpdateType.onDynamicColliders;
			m_Creador.handBonesMap = handBonesMap;
			m_Creador.localForward = localForward;
			m_Creador.localMedidas = localMedidas;
			m_Creador.Crear();
			base.colliders.Init(this);
			Init(hitPartEnum, boneTransform, VisualSkin);
			m_Creador.Follow();
		}
	}
}
