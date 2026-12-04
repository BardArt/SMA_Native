using System;
using System.Collections.Generic;
using Assets.Base.Controllers.Runtime;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.GoTo.UI
{
	public abstract class OpcionesDeTHSDonaDeRecostarseDisponibles : GenericOpcionesDeTHSDonaDeKeys<int>
	{
		public enum Tipo
		{
			next,
			prev
		}

		protected Character m_Character;

		private FemaleAnimController m_controller;

		public bool isSelected;

		public FemaleAnimatedRecostarseIDs selectedAnimID;

		private static List<FemaleAnimatedRecostarseIDs> m_TEMP = new List<FemaleAnimatedRecostarseIDs>();

		protected abstract Tipo tipo { get; }

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_controller = this.GetComponentEnRoot<FemaleAnimController>();
			if (m_controller == null)
			{
				throw new ArgumentNullException("m_controller", "m_controller null reference.");
			}
		}

		protected override void LoadKeys(HashSetList<int> resultado)
		{
			List<FemaleAnimatedRecostarseIDs> next = m_TEMP;
			try
			{
				IRecostableConFemaleAnimPose recostableConFemaleAnimPose = m_controller.currentRecostableOnRange as IRecostableConFemaleAnimPose;
				switch (tipo)
				{
				case Tipo.next:
					if (recostableConFemaleAnimPose == null)
					{
						return;
					}
					recostableConFemaleAnimPose.GetNext(m_controller.animatedPoseID, ref next);
					break;
				case Tipo.prev:
					if (recostableConFemaleAnimPose == null)
					{
						if (m_controller.animatedPoseID.EsRecostadaAnim())
						{
							resultado.Add(0);
						}
						return;
					}
					recostableConFemaleAnimPose.GetPrevius(m_controller.animatedPoseID, ref next);
					break;
				default:
					throw new ArgumentOutOfRangeException(tipo.ToString());
				}
				for (int i = 0; i < next.Count; i++)
				{
					FemaleAnimatedRecostarseIDs item = next[i];
					resultado.Add((int)item);
				}
			}
			finally
			{
				m_TEMP.Clear();
			}
		}

		protected override int KeyDeItemKey(string key, int index)
		{
			return m_dibujando[index];
		}

		protected override string KeyDeIndex(int index)
		{
			return m_dibujando[index].ToString();
		}

		protected override string TextDeKey(int key)
		{
			try
			{
				return TextoLocalizadoAttribute.Localizado((FemaleAnimatedRecostarseIDs)key, "US").FirstLetterOrDefaultToUpperCaseOthersToLower();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return key.ToString();
			}
		}

		protected override void OnDonaShowed(THSDonaController.CurrentUserData currentUserData, THSDonaController sender)
		{
			base.OnDonaShowed(currentUserData, sender);
			isSelected = false;
			selectedAnimID = FemaleAnimatedRecostarseIDs.None;
		}

		protected override void OnItemClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender)
		{
			isSelected = true;
			selectedAnimID = (FemaleAnimatedRecostarseIDs)m_dibujando[sender.id];
		}
	}
}
