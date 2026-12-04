using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.GoTo.UI
{
	public abstract class OpcionesDeTHSDonaDeGoToDisponibles : GenericOpcionesDeTHSDonaDeKeys<string>
	{
		protected Character m_Character;

		private bool m_CurrentGoToIsTurnedAround;

		private GoToScenaManager.GoTo m_CurrentGoTo;

		private FemaleAnimController m_FemaleAnimController;

		public bool esTurnedAround;

		public bool esTurnAround;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_FemaleAnimController = this.GetComponentEnRoot<FemaleAnimController>();
			if (m_FemaleAnimController == null)
			{
				throw new ArgumentNullException("m_FemaleAnimController", "m_FemaleAnimController null reference.");
			}
		}

		protected override void LoadKeys(HashSetList<string> resultado)
		{
			if (!Singleton<GoToScenaManager>.IsInScene || !m_FemaleAnimController.PuedeEjecutarseGOTO())
			{
				return;
			}
			GoToScenaManager instance = Singleton<GoToScenaManager>.instance;
			m_CurrentGoTo = instance.CurrentGoTo(m_Character.animatorRootMotionTransform, out m_CurrentGoToIsTurnedAround);
			if (m_CurrentGoTo != null && m_FemaleAnimController.animatedPoseID == FemaleAnimatedPoseIDs.None && m_CurrentGoTo.canTurnAround)
			{
				resultado.Add(m_CurrentGoTo.Id);
			}
			for (int i = 0; i < instance.registrados.Count; i++)
			{
				GoToScenaManager.GoTo goTo = instance.registrados[i];
				if (goTo != m_CurrentGoTo && goTo.isValid && !goTo.hidden)
				{
					resultado.Add(goTo.Id);
				}
			}
		}

		protected sealed override string KeyDeItemKey(string key, int index)
		{
			return KeyDeIndex(index);
		}

		protected sealed override string KeyDeIndex(int index)
		{
			return m_dibujando[index];
		}

		protected override string TextDeKey(string key)
		{
			try
			{
				GoToScenaManager instance = Singleton<GoToScenaManager>.instance;
				GoToScenaManager.GoTo goTo = instance.Obtener(key);
				if (m_CurrentGoTo != null && goTo == m_CurrentGoTo)
				{
					return instance.turnAroundNombrable.nombre.GetLocalizedText().FirstLetterOrDefaultToUpperCaseOthersToLower();
				}
				return goTo.nombrable.nombre.GetLocalizedText().FirstLetterOrDefaultToUpperCaseOthersToLower();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return key;
			}
		}

		protected override void OnDonaShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			base.OnDonaShowed(currentUserData, sender);
			esTurnedAround = false;
			esTurnAround = false;
		}

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			bool isTurnedAround;
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.CurrentGoTo(m_Character.animatorRootMotionTransform, out isTurnedAround);
			if (goTo != null && goTo.Id == sender.key)
			{
				esTurnedAround = isTurnedAround;
				esTurnAround = goTo.canTurnAround;
			}
		}
	}
}
