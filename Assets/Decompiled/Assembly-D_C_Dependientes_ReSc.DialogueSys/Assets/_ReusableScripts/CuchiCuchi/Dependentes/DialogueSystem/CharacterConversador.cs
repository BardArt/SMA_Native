using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class CharacterConversador : CustomMonobehaviour, ICharacterConversador
	{
		private Character m_own;

		private List<ICharacterPuedeConversar> m_CharacterPuedeConversarDelegados = new List<ICharacterPuedeConversar>();

		public bool estaConversando
		{
			get
			{
				DialogueSystemCharacterIDVariables instance = Singleton<DialogueSystemCharacterIDVariables>.instance;
				if (!instance.enConversacion)
				{
					return false;
				}
				if (!(instance.actor == m_own))
				{
					return instance.conversant == m_own;
				}
				return true;
			}
		}

		public bool puedeConversar
		{
			get
			{
				if (!estaConversando)
				{
					return puedeConversarSegunDelegados;
				}
				return false;
			}
		}

		public bool puedeConversarSegunDelegados
		{
			get
			{
				for (int i = 0; i < m_CharacterPuedeConversarDelegados.Count; i++)
				{
					if (!m_CharacterPuedeConversarDelegados[i].puedeConversar)
					{
						return false;
					}
				}
				return true;
			}
		}

		public IReadOnlyList<ICharacterPuedeConversar> puedeConversarDelegados => m_CharacterPuedeConversarDelegados;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_own = this.GetComponentEnRoot<Character>();
			UpdateDelegados();
		}

		public void UpdateDelegados()
		{
			this.GetRoot().GetComponentsInChildren(m_CharacterPuedeConversarDelegados);
		}

		private void DropSkeleton(Character a, ICharacterUnico b)
		{
			Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<IPuppetManipulator>(a.ID_Unico, includeInactive: false)?.Drop();
			Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<IPuppetManipulator>(b.ID_Unico, includeInactive: false)?.Drop();
		}

		public bool TryConversarCon(string title, ICharacterUnico conversant)
		{
			if (string.IsNullOrWhiteSpace(title))
			{
				return false;
			}
			if (DialogueManager.IsConversationActive)
			{
				return false;
			}
			if (!puedeConversar)
			{
				return false;
			}
			if (conversant == m_own)
			{
				Debug.LogError("Character: " + m_own.nombreCompleto + " esta intentando conversar consigo mismo", this);
			}
			DropSkeleton(m_own, conversant);
			Singleton<DialogueSystemCharacterIDVariables>.instance.ForceToSetActorsVariables(m_own, conversant);
			DialogueManager.Instance.StartConversation(title, m_own.bodyAnimator.transform, conversant.bodyAnimator.transform);
			return true;
		}

		public bool TrySerConversarzado(string title, ICharacterUnico actor)
		{
			if (string.IsNullOrWhiteSpace(title))
			{
				return false;
			}
			if (DialogueManager.IsConversationActive)
			{
				return false;
			}
			if (!puedeConversar)
			{
				return false;
			}
			if (actor == m_own)
			{
				Debug.LogError("Character: " + m_own.nombreCompleto + " esta intentando conversar consigo mismo", this);
			}
			if (actor?.bodyAnimator?.transform == null)
			{
				return false;
			}
			if (m_own?.bodyAnimator?.transform == null)
			{
				return false;
			}
			DropSkeleton(m_own, actor);
			Singleton<DialogueSystemCharacterIDVariables>.instance.ForceToSetActorsVariables(actor, m_own);
			DialogueManager.Instance.StartConversation(title, actor.bodyAnimator.transform, m_own.bodyAnimator.transform);
			return true;
		}
	}
}
