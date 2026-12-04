using System;
using System.Collections.Generic;
using Assets.Base.RootMotion.BeachGirl.Runtime;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public sealed class FemaleIKUpdater : IKBeforePhysicsBase
	{
		private IFemaleFullBodyBipedIKs m_femaleFullBodyBipedIKs;

		private IFemaleFullBodyBipedIKs FemaleFullBodyBipedIKs
		{
			get
			{
				if (m_femaleFullBodyBipedIKs == null)
				{
					m_femaleFullBodyBipedIKs = GetComponentInChildren<IFemaleFullBodyBipedIKs>();
				}
				return m_femaleFullBodyBipedIKs;
			}
		}

		public sealed override FullBodyBipedIK userFullBodyBipedIK => FemaleFullBodyBipedIKs?.user;

		public sealed override int cantidadDeIKs => (FemaleFullBodyBipedIKs?.cantidadDeIKs).GetValueOrDefault();

		public override int cantidadDeLayers => (FemaleFullBodyBipedIKs?.cantidadDeLayers).GetValueOrDefault();

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public sealed override int IDDeIK(Component IK)
		{
			if (FemaleFullBodyBipedIKs == null)
			{
				return -1;
			}
			return FemaleFullBodyBipedIKs.GetId(IK as FullBodyBipedIK);
		}

		public override int LayerDeIK(Component IK)
		{
			if (FemaleFullBodyBipedIKs == null)
			{
				return -1;
			}
			return FemaleFullBodyBipedIKs.GetLayerDeIK(IK as FullBodyBipedIK);
		}

		public override int IndexEnLayerDeIK(Component IK, out bool ultimoDeLayer)
		{
			ultimoDeLayer = true;
			if (FemaleFullBodyBipedIKs == null)
			{
				return -1;
			}
			return FemaleFullBodyBipedIKs.GetIndexInLayerDeIK(IK as FullBodyBipedIK, out ultimoDeLayer);
		}

		public sealed override FullBodyBipedIK ObtenerFullBodyBipedIKDeID(int id)
		{
			if (FemaleFullBodyBipedIKs == null)
			{
				return null;
			}
			return FemaleFullBodyBipedIKs.ObtenerCurrentFullBodyBipedIKDeID(id);
		}

		public override void SwitchLayerIks(int layer)
		{
			if (FemaleFullBodyBipedIKs != null)
			{
				switch (layer)
				{
				case 0:
					FemaleFullBodyBipedIKs.SwitchPrimarios();
					break;
				case 1:
					FemaleFullBodyBipedIKs.SwitchSegundarios();
					break;
				default:
					throw new ArgumentOutOfRangeException(layer.ToString());
				}
			}
		}

		public override FullBodyBipedIK ObtenerFullBodyBipedIKLayer(int layer)
		{
			if (FemaleFullBodyBipedIKs == null)
			{
				return null;
			}
			return FemaleFullBodyBipedIKs.ObtenerCurrentFullBodyBipedIKDeLayer(layer);
		}

		public override IReadOnlyList<Component> SortedIKsDeLayer(int layer)
		{
			if (FemaleFullBodyBipedIKs == null)
			{
				return null;
			}
			return FemaleFullBodyBipedIKs.ObtenerFullBodyBipedIKsDeLayer(layer);
		}

		protected override IReadOnlyList<FullBodyBipedIK> ObtenerAllFullBodyBipedIKSortedNonAlloc()
		{
			if (FemaleFullBodyBipedIKs == null)
			{
				return null;
			}
			return FemaleFullBodyBipedIKs.allFullBodyBipedIKs;
		}

		public sealed override int CantidadDePasadasDeIK(int IKID)
		{
			Component component = IKDeID(IKID);
			return FemaleFullBodyBipedIKs.CantidadDePasadasDeIK(component as FullBodyBipedIK);
		}
	}
}
