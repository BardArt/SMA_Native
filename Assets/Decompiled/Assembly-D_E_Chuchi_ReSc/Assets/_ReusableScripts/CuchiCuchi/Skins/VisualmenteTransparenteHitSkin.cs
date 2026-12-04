using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	[RequireComponent(typeof(HitSkinBasica))]
	public class VisualmenteTransparenteHitSkin : CustomMonobehaviour, ITransparentPhyscisObject
	{
		private HitSkinBasica m_HitSkinBasica;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HitSkinBasica = GetComponent<HitSkinBasica>();
		}
	}
}
