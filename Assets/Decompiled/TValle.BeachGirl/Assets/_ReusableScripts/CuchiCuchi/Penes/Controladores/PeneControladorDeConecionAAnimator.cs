using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Penes.Controladores
{
	public class PeneControladorDeConecionAAnimator : CustomUpdatedMonobehaviourBase
	{
		public bool desconectarPhyscis = true;

		public bool desconectarSkinning = true;

		private Character m_char;

		private PenisLinearChain m_chain;

		private Penis m_Penis;

		private Transform m_bonesRoot;

		private Animator anim => m_char.bodyAnimator;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_char = GetComponentInParent<Character>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
			if (base.transform.IsChildOf(m_char.bodyAnimator.transform))
			{
				throw new InvalidOperationException();
			}
			m_bonesRoot = base.transform.CreateChild("PenisBonesRoot");
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Penis = m_char.GetComponentInChildren<Penis>();
			if (m_Penis == null)
			{
				throw new ArgumentNullException("m_Penis", "m_Penis null reference.");
			}
			m_chain = m_Penis.GetComponent<PenisLinearChain>();
			if (m_chain == null)
			{
				throw new ArgumentNullException("m_chain", "m_chain null reference.");
			}
			Subscribe();
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Subscribe();
			}
			if (m_Penis != null && m_Penis.isPenetrating)
			{
				DesconectarDeCharacter();
			}
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Unsubscribe();
			if (!quitting)
			{
				ConnectarACharacter();
			}
		}

		private void Subscribe()
		{
			m_Penis.entered += M_Penis_entered;
			m_Penis.stayed += M_Penis_stayed;
			m_Penis.exited += M_Penis_exited;
		}

		private void Unsubscribe()
		{
			m_Penis.entered -= M_Penis_entered;
			m_Penis.stayed -= M_Penis_stayed;
			m_Penis.exited -= M_Penis_exited;
		}

		private void M_Penis_exited(IPeneConPartes pene, BoneStretchedChain hole)
		{
			ConnectarACharacter();
		}

		private void M_Penis_stayed(IPeneConPartes pene, BoneStretchedChain hole)
		{
			m_bonesRoot.localScale = m_Penis.scalerTransform.lossyScale;
		}

		private void M_Penis_entered(IPeneConPartes pene, BoneStretchedChain hole)
		{
			DesconectarDeCharacter();
		}

		public void ConnectarACharacter()
		{
			if (m_chain == null)
			{
				return;
			}
			Transform puntoBaseTransform = m_chain.puntoBaseTransform;
			foreach (PenisPart item in m_Penis.enumerator)
			{
				item.charBone.parent = puntoBaseTransform;
				item.charBone.localScale = Vector3.one;
			}
			m_Penis.transform.parent = anim.transform;
		}

		public void DesconectarDeCharacter()
		{
			if (m_chain == null)
			{
				return;
			}
			m_bonesRoot.SetPositionAndRotation(m_Penis.scalerTransform.position, m_Penis.scalerTransform.rotation);
			m_bonesRoot.localScale = m_Penis.scalerTransform.lossyScale;
			if (desconectarSkinning)
			{
				foreach (PenisPart item in m_Penis.enumerator)
				{
					item.charBone.parent = m_bonesRoot;
				}
			}
			if (desconectarPhyscis)
			{
				m_Penis.transform.parent = base.transform;
			}
		}
	}
}
