using System;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.CustomPoses
{
	public class BlockearActualizacionDeCalculoDeEstimuloEnEditarPose : CustomMonobehaviour, CalculoDeEstimuloEnFrame.IPuedeActualizarse
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_blockeando;

		private Character m_character;

		public bool blockeando => m_blockeando;

		bool CalculoDeEstimuloEnFrame.IPuedeActualizarse.puedeActualizarse
		{
			get
			{
				m_blockeando = Singleton<SkeletonEditorMode>.instance.activado;
				return !m_blockeando;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}
	}
}
