using System;
using System.Collections.Generic;
using Assets._ReusableScripts;
using RootMotion;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	public class FemaleFullBodyBipedIKs_Simple : AplicableBehaviour, IFemaleFullBodyBipedIKs
	{
		private IIKUpdater m_updater;

		[SerializeField]
		private FullBodyBipedIK m_primario;

		private List<FullBodyBipedIK> m_iks = new List<FullBodyBipedIK>();

		public int cantidadDeIKs => 1;

		public int cantidadDeLayers => 1;

		public FullBodyBipedIK user => m_primario;

		public List<FullBodyBipedIK> fullBodyBipedIKs
		{
			get
			{
				if (m_iks == null)
				{
					m_iks = new List<FullBodyBipedIK>();
				}
				if (m_iks.Count == 0)
				{
					if (m_primario == null)
					{
						throw new ArgumentNullException("m_primario", "m_primario null reference.");
					}
					m_iks.Add(m_primario);
				}
				return m_iks;
			}
		}

		public IReadOnlyList<FullBodyBipedIK> allFullBodyBipedIKs => fullBodyBipedIKs;

		public IReadOnlyList<FullBodyBipedIK> primarios => fullBodyBipedIKs;

		public IReadOnlyList<FullBodyBipedIK> segundarios => fullBodyBipedIKs;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ICharacter componentInParent = GetComponentInParent<ICharacter>();
			_ = fullBodyBipedIKs;
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			foreach (FullBodyBipedIK ik in m_iks)
			{
				ik.SetAnimator(componentInParent.bodyAnimator);
			}
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
		}

		[Obsolete("", true)]
		public FullBodyBipedIK ObtenerFullBodyBipedIKDePasada(int index)
		{
			try
			{
				return fullBodyBipedIKs[index];
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException("index " + index + ", no existe en iks de " + base.name, innerException);
			}
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Update IKs Referencias",
				playTimeVisible = false
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			UpdateIKsReferencias();
		}

		public void UpdateIKsReferencias()
		{
			if (Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			Animator componentEnRoot = this.GetComponentEnRoot<Animator>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			BipedReferences references = null;
			BipedReferences.AutoDetectReferences(ref references, componentEnRoot.transform, new BipedReferences.AutoDetectParams(legsParentInSpine: true, includeEyes: false));
			foreach (FullBodyBipedIK fullBodyBipedIK in fullBodyBipedIKs)
			{
				fullBodyBipedIK.solver.rootNode = IKSolverFullBodyBiped.DetectRootNodeBone(references);
				fullBodyBipedIK.SetReferences(references, fullBodyBipedIK.solver.rootNode);
			}
		}

		public void SwitchPrimarios()
		{
		}

		public void SwitchSegundarios()
		{
		}

		public FullBodyBipedIK ObtenerCurrentFullBodyBipedIKDeLayer(int layer)
		{
			return m_primario;
		}

		public FullBodyBipedIK ObtenerCurrentFullBodyBipedIKDeID(int id)
		{
			if (id == 0)
			{
				return m_primario;
			}
			return null;
		}

		public IReadOnlyList<FullBodyBipedIK> ObtenerFullBodyBipedIKsDeLayer(int layer)
		{
			if (layer == 0)
			{
				return fullBodyBipedIKs;
			}
			return null;
		}

		public int GetId(FullBodyBipedIK IK)
		{
			if (m_primario == IK)
			{
				return 0;
			}
			return -1;
		}

		public int GetLayerDeIK(FullBodyBipedIK IK)
		{
			if (m_primario == IK)
			{
				return 0;
			}
			return -1;
		}

		public int GetIndexInLayerDeIK(FullBodyBipedIK IK, out bool ultimoDeLayer)
		{
			ultimoDeLayer = true;
			if (m_primario == IK)
			{
				return 0;
			}
			return -1;
		}

		public int CantidadDePasadasDeIK(FullBodyBipedIK IK)
		{
			return 2;
		}
	}
}
