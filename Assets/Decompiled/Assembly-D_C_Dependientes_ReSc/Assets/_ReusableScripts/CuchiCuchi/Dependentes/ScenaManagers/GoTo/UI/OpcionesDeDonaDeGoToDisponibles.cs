using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using Assets._ReusableScripts.UI.Interacciones.Donas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers.GoTo.UI
{
	public class OpcionesDeDonaDeGoToDisponibles : GenericOpcionesDeDonaDeKeys<string, OpcionesDeDonaDeGoToDisponibles.CurrentClicked>
	{
		[Serializable]
		public class CurrentClicked : OpcionesDeDonaCurrentClickedKey<string>
		{
			public bool esTurnAround;

			public bool esTurnedAround;

			public bool puedeAplicarsee = true;
		}

		private Character m_Character;

		private bool m_CurrentGoToIsTurnedAround;

		private GoToScenaManager.GoTo m_CurrentGoTo;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
		}

		protected override void LoadKeys(HashSetList<string> resultado)
		{
			if (!Singleton<GoToScenaManager>.IsInScene)
			{
				return;
			}
			GoToScenaManager instance = Singleton<GoToScenaManager>.instance;
			m_CurrentGoTo = instance.CurrentGoTo(m_Character.animatorRootMotionTransform, out m_CurrentGoToIsTurnedAround);
			if (m_CurrentGoTo != null)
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

		protected override void LoadedItems(LoaderOpcionesDeDonaBase caller)
		{
			base.LoadedItems(caller);
			m_CurrentGoTo = null;
			m_CurrentGoToIsTurnedAround = false;
		}

		public override string TextDeKey(string key)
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

		protected override void OnOpccionCliked(int index, string Key, IUIElementoConValor button, DonaDeInteraccionBase dona)
		{
			base.OnOpccionCliked(index, Key, button, dona);
			bool isTurnedAround;
			GoToScenaManager.GoTo goTo = Singleton<GoToScenaManager>.instance.CurrentGoTo(m_Character.animatorRootMotionTransform, out isTurnedAround);
			if (goTo != null && goTo.Id == Key)
			{
				base.lastClicked.esTurnedAround = isTurnedAround;
				base.lastClicked.esTurnAround = goTo.canTurnAround;
			}
		}
	}
}
