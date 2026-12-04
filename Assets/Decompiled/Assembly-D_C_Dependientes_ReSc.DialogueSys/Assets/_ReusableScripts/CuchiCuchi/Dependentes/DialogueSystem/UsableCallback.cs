using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class UsableCallback : CustomUpdatedMonobehaviourBase
	{
		private IUsadoListener m_listiner;

		[ReadOnlyUI]
		[SerializeField]
		private UnityEngine.Object m_listinerDebug;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(IUsadoListener listiner)
		{
			if (listiner == null)
			{
				throw new ArgumentNullException("listiner", "listiner null reference.");
			}
			m_listiner = listiner;
			m_listinerDebug = listiner as UnityEngine.Object;
			Initialize();
			ManualStart();
		}

		public void OnUse(Transform player)
		{
			if (m_listiner != null)
			{
				m_listiner.OnUsado(GetComponentInParent<IUsable>(), player);
			}
		}
	}
}
