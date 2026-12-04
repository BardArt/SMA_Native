using System;
using Battlehub.RTHandles;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.Runtime.Inputs
{
	[DefaultExecutionOrder(-60)]
	public class RuntimeSelectionInputTValle : RuntimeSelectionInputBase
	{
		[Obsolete("", true)]
		[HideInInspector]
		public KeyCode SelectAllKey = KeyCode.A;

		protected virtual bool MultiselectAction()
		{
			return false;
		}

		protected virtual bool SelectAllAction()
		{
			return false;
		}

		protected override void LateUpdate()
		{
			base.LateUpdate();
			if (SelectAllAction())
			{
				SelectAll();
			}
		}

		protected override void OnSelectGO()
		{
			m_component.SelectGO(MultiselectAction(), allowUnselect: true);
		}
	}
}
