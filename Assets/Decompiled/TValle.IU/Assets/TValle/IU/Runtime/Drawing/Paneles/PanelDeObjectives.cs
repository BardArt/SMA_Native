using System;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class PanelDeObjectives : PanelBaseSingleModel<GamePlayObjectivesModel>
	{
		public event Action<PanelDeObjectives> onBiding;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void OnBinding()
		{
			base.OnBinding();
			this.onBiding?.Invoke(this);
		}
	}
}
