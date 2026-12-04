using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public sealed class IKBeforePhysicsV2 : IKBeforePhysicsBase, IIKUpdater
	{
		private MonoBehaviour character;

		[Obsolete("ahora hay dos", true)]
		private FullBodyBipedIK m_fullBodyBipedIK;

		[SerializeField]
		private FullBodyBipedIK m_primario;

		[SerializeField]
		private FullBodyBipedIK m_pelvis;

		[SerializeField]
		private FullBodyBipedIK m_segundario;

		private List<FullBodyBipedIK> m_layerZero = new List<FullBodyBipedIK>();

		private List<FullBodyBipedIK> m_layerPelvis = new List<FullBodyBipedIK>();

		private List<FullBodyBipedIK> m_layerTwo = new List<FullBodyBipedIK>();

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

		public sealed override FullBodyBipedIK userFullBodyBipedIK => m_pelvis;

		public override int cantidadDeIKs => 3;

		public override int cantidadDeLayers => 3;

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
			if (m_segundario == null)
			{
				throw new ArgumentNullException("m_segundario", "m_segundario null reference.");
			}
			if (m_pelvis == null)
			{
				throw new ArgumentNullException("m_pelvis", "m_pelvis null reference.");
			}
			m_fullBodyBipedIKs.Add(m_primario);
			if (m_pelvis != null)
			{
				m_fullBodyBipedIKs.Add(m_pelvis);
			}
			if (m_segundario != null)
			{
				m_fullBodyBipedIKs.Add(m_segundario);
			}
			m_layerZero.Add(m_primario);
			if (m_pelvis != null)
			{
				m_layerPelvis.Add(m_pelvis);
			}
			if (m_segundario != null)
			{
				m_layerTwo.Add(m_segundario);
			}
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
			if (IK == m_pelvis)
			{
				return 1;
			}
			if (IK == m_segundario)
			{
				return 2;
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
			return index switch
			{
				0 => m_primario, 
				1 => m_pelvis, 
				2 => m_segundario, 
				_ => null, 
			};
		}

		[Obsolete("", true)]
		public sealed override FullBodyBipedIK ObtenerFullBodyBipedIKLayer(int layer)
		{
			return m_fullBodyBipedIK;
		}

		public override IReadOnlyList<Component> SortedIKsDeLayer(int layer)
		{
			return layer switch
			{
				0 => m_layerZero, 
				1 => m_layerPelvis, 
				2 => m_layerTwo, 
				_ => null, 
			};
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
			return IKIndex switch
			{
				0 => 1, 
				1 => 2, 
				2 => 2, 
				_ => -1, 
			};
		}
	}
}
