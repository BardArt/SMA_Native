using System;
using Assets.Base.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.Base.BeachGirl.Controladores.Shapes.Runtime
{
	public abstract class ControlladorDeShapeDeBody : ControllerGenericoDeShapesKey
	{
		private SkinnedMeshRenderer m_bodyRenderer;

		protected override void AwakeUnityEvent()
		{
			ICharacter componentEnRoot = this.GetComponentEnRoot<ICharacter>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_bodyRenderer = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerRenderer(componentEnRoot.bodyAnimator, MapaSingleton<MapaSingletonDeMainSkins>.instance.body) as SkinnedMeshRenderer;
			if (m_bodyRenderer == null)
			{
				throw new ArgumentNullException("m_bodyRenderer", "m_bodyRenderer null reference.");
			}
			base.AwakeUnityEvent();
		}

		protected override SkinnedMeshRenderer GetRenderer()
		{
			return m_bodyRenderer;
		}
	}
}
