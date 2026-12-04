using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Puppet
{
	public class IKBeforePhysicsSingleIK : IKBeforePhysicsBase, IIKUpdater
	{
		private MonoBehaviour character;

		[Obsolete("ahora hay dos", true)]
		private FullBodyBipedIK m_fullBodyBipedIK;

		[SerializeField]
		private FullBodyBipedIK m_primario;

		private List<FullBodyBipedIK> m_layerZero = new List<FullBodyBipedIK>();

		private List<FullBodyBipedIK> m_fullBodyBipedIKs = new List<FullBodyBipedIK>();

		[Obsolete("ahora hay dos", true)]
		public FullBodyBipedIK fullBodyBipedIK
		{
			get
			{
				if (m_fullBodyBipedIK == null)
				{
					m_fullBodyBipedIK = GetComponentInChildren<FullBodyBipedIK>();
				}
				return m_fullBodyBipedIK;
			}
		}

		public sealed override FullBodyBipedIK userFullBodyBipedIK => m_primario;

		public override int cantidadDeIKs => 1;

		public override int cantidadDeLayers => 1;

		public event Action<CustomUpdatedMonobehaviourBase> updatingFBBIKUltimaVuelta;

		[Obsolete("", true)]
		public event Action<IKBeforePhysicsV2> fullBodyBipedIKPrimerPasoUpdating;

		[Obsolete("", true)]
		public event Action<IKBeforePhysicsV2> fullBodyBipedIKPrimerPasoUpdated;

		[Obsolete("", true)]
		public event Action<IKBeforePhysicsV2> fullBodyBipedIKSegundoPasoUpdating;

		[Obsolete("", true)]
		public event Action<IKBeforePhysicsV2> fullBodyBipedIKSegundoPasoUpdated;

		public event Action<IKBeforePhysicsV2> updatingFBBIKAny;

		public event Action<IKBeforePhysicsV2> updatedFBBIKAny;

		public event Action<IKBeforePhysicsV2> updatingFBBIK1;

		public event Action<IKBeforePhysicsV2> updatedFBBIK1;

		public event Action<IKBeforePhysicsV2> updatingFBBIK2;

		public event Action<IKBeforePhysicsV2> updatedFBBIK2;

		public event Action<IKBeforePhysicsV2> updatingFBBIK3;

		public event Action<IKBeforePhysicsV2> updatedFBBIK3;

		public event Action<CustomUpdatedMonobehaviourBase> puppetUpdating;

		public event Action<CustomUpdatedMonobehaviourBase> puppetUpdated;

		protected sealed override void AwakeUnityEvent()
		{
			ICharacter componentInParent = GetComponentInParent<ICharacter>();
			if (componentInParent == null)
			{
				character = this;
			}
			else
			{
				character = (MonoBehaviour)componentInParent;
			}
			if (m_primario == null)
			{
				throw new ArgumentNullException("m_primario", "m_primario null reference.");
			}
			m_fullBodyBipedIKs.Add(m_primario);
			m_layerZero.Add(m_primario);
			base.AwakeUnityEvent();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		public override int IDDeIK(Component IK)
		{
			if (IK == m_primario)
			{
				return 0;
			}
			return -1;
		}

		public override int LayerDeIK(Component IK)
		{
			return IDDeIK(IK);
		}

		public override int IndexEnLayerDeIK(Component IK, out bool ultimoDeLayer)
		{
			ultimoDeLayer = true;
			if (IDDeIK(IK) >= 0)
			{
				return 0;
			}
			return -1;
		}

		public sealed override FullBodyBipedIK ObtenerFullBodyBipedIKDeID(int index)
		{
			if (index == 0)
			{
				return m_primario;
			}
			return null;
		}

		[Obsolete("", true)]
		public sealed override FullBodyBipedIK ObtenerFullBodyBipedIKLayer(int layer)
		{
			return m_fullBodyBipedIK;
		}

		public override IReadOnlyList<Component> SortedIKsDeLayer(int layer)
		{
			if (layer == 0)
			{
				return m_layerZero;
			}
			return null;
		}

		public override void SwitchLayerIks(int layer)
		{
		}

		protected override IReadOnlyList<FullBodyBipedIK> ObtenerAllFullBodyBipedIKSortedNonAlloc()
		{
			return m_fullBodyBipedIKs;
		}

		public override int CantidadDePasadasDeIK(int IKIndex)
		{
			if (IKIndex == 0)
			{
				return 1;
			}
			return -1;
		}
	}
}
