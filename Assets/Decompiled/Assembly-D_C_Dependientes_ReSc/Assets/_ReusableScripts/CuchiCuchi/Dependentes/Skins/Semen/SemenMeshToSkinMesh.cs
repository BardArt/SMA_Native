using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.Triangles.SkinningShaping;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins.Semen
{
	[RequireComponent(typeof(SemenPuntoCollisionContraSkin))]
	public class SemenMeshToSkinMesh : CustomMonobehaviour
	{
		private SemenPuntoCollisionContraSkin m_SemenPuntoCollisionContraSkin;

		public SemenPuntoCollisionContraSkin semenPuntoCollisionContraSkin => m_SemenPuntoCollisionContraSkin;

		public SkinAndShapeTransformToTriangleSurfaceUser triangleAttachmentUser => m_SemenPuntoCollisionContraSkin.triangleAttachmentUser;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SemenPuntoCollisionContraSkin = GetComponent<SemenPuntoCollisionContraSkin>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_SemenPuntoCollisionContraSkin.onAttached += M_SemenPuntoCollisionContraSkin_onAttached;
			m_SemenPuntoCollisionContraSkin.onNextAttached += M_SemenPuntoCollisionContraSkin_onNextAttached;
			m_SemenPuntoCollisionContraSkin.onNextBrokenAfterAttached += M_SemenPuntoCollisionContraSkin_onNextBrokenAfterAttached;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			UnSub();
		}

		private void UnSub()
		{
			if (m_SemenPuntoCollisionContraSkin != null)
			{
				m_SemenPuntoCollisionContraSkin.onAttached -= M_SemenPuntoCollisionContraSkin_onAttached;
				m_SemenPuntoCollisionContraSkin.onNextAttached -= M_SemenPuntoCollisionContraSkin_onNextAttached;
				m_SemenPuntoCollisionContraSkin.onNextBrokenAfterAttached -= M_SemenPuntoCollisionContraSkin_onNextBrokenAfterAttached;
			}
		}

		private void M_SemenPuntoCollisionContraSkin_onAttached(SemenPuntoCollisionContraSkin obj)
		{
			if (obj.IsNextNullOrAttachedToSameSkin())
			{
				AddToController(tryIncludeNext: true);
			}
		}

		private void M_SemenPuntoCollisionContraSkin_onNextAttached(SemenPuntoCollisionContraSkin obj)
		{
			if (obj.isAttachedToSkin && obj.IsNextNullOrAttachedToSameSkin())
			{
				AddToController(tryIncludeNext: true);
			}
		}

		private void M_SemenPuntoCollisionContraSkin_onNextBrokenAfterAttached(SemenPuntoCollisionContraSkin obj)
		{
			if (obj.isAttachedToSkin)
			{
				AddToController(tryIncludeNext: false);
			}
		}

		public void OnConvertedToSkin()
		{
		}

		public bool CanBeDestroyedWhenConvertedToSkin()
		{
			if (m_SemenPuntoCollisionContraSkin.semenPunto.previus != null && m_SemenPuntoCollisionContraSkin.semenPunto.previus.GetComponent<SemenPuntoCollisionContraSkin>().attachedTo != m_SemenPuntoCollisionContraSkin.attachedTo)
			{
				return false;
			}
			return true;
		}

		private void AddToController(bool tryIncludeNext)
		{
			SemenSkinController componentNotNull = m_SemenPuntoCollisionContraSkin.attachedTo.GetComponentNotNull<SemenSkinController>();
			if (tryIncludeNext && m_SemenPuntoCollisionContraSkin.semenPunto.next != null)
			{
				componentNotNull.Add(this, m_SemenPuntoCollisionContraSkin.semenPunto.next.GetComponent<SemenMeshToSkinMesh>());
			}
			else
			{
				componentNotNull.Add(this, null);
			}
			UnSub();
		}
	}
}
