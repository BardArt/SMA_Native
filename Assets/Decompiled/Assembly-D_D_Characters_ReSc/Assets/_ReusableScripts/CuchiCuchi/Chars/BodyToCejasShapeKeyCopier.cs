using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars
{
	[Obsolete("usar skinconfig")]
	public class BodyToCejasShapeKeyCopier : BlendShapeCopier
	{
		protected ArmatureSkinsClasificada skins;

		private SkinnedMeshRenderer m_body;

		private List<SkinnedMeshRenderer> m_cejas;

		public sealed override int updateEvent1Index => 53;

		protected sealed override SkinnedMeshRenderer skinnedMeshRendererSource => m_body;

		protected sealed override List<SkinnedMeshRenderer> skinnedMeshRendererSourceTargets => m_cejas;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Character componentInParent = GetComponentInParent<Character>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("charr", "charr null reference.");
			}
			skins = componentInParent.GetComponentInChildren<ArmatureSkinsClasificada>();
			if (skins == null)
			{
				throw new ArgumentNullException("skins", "skins null reference.");
			}
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (skins.isStared)
			{
				Skins_stared(skins);
			}
			else
			{
				skins.stared += Skins_stared;
			}
		}

		private void Skins_stared(object obj)
		{
			m_body = skins.skinPartes.body.skinnedMeshRenderer;
			m_cejas = new List<SkinnedMeshRenderer>
			{
				skins.skinPartes.cejaL.skinnedMeshRenderer,
				skins.skinPartes.cejaR.skinnedMeshRenderer
			};
			UpdateData();
		}

		public sealed override void OnUpdateEvent1()
		{
			base.OnUpdateEvent1();
			CopyShapes();
			throw new InvalidOperationException();
		}
	}
}
