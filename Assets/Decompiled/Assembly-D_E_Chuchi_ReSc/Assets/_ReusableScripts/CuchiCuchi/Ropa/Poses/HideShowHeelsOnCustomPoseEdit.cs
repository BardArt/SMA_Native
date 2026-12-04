using System;
using System.Collections.Generic;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa.Poses
{
	public class HideShowHeelsOnCustomPoseEdit : CustomMonobehaviour
	{
		[ReadOnlyUI]
		[SerializeField]
		private bool m_waitingDesactivation;

		private GizmosDeSkeleton m_GizmosDeSkeleton;

		private ConjuntoDeRopaLoader m_ConjuntoDeRopaLoader;

		private static List<string> m_TEMP = new List<string>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GizmosDeSkeleton = GetComponentInChildren<GizmosDeSkeleton>();
			if (m_GizmosDeSkeleton == null)
			{
				throw new ArgumentNullException("m_GizmosDeSkeleton", "m_GizmosDeSkeleton null reference.");
			}
			m_ConjuntoDeRopaLoader = this.GetComponentEnRoot<ConjuntoDeRopaLoader>();
			if (m_ConjuntoDeRopaLoader == null)
			{
				throw new ArgumentNullException("m_ConjuntoDeRopaLoader", "m_ConjuntoDeRopaLoader null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (Singleton<SkeletonEditorMode>.IsInScene)
			{
				Singleton<SkeletonEditorMode>.instance.activandoSkeletonAsync += Instance_activandoSkeletonAsync;
				Singleton<SkeletonEditorMode>.instance.desactivandoSkeleton += Instance_desactivandoSkeleton;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (Singleton<SkeletonEditorMode>.IsInScene)
			{
				Singleton<SkeletonEditorMode>.instance.activandoSkeletonAsync -= Instance_activandoSkeletonAsync;
				Singleton<SkeletonEditorMode>.instance.desactivandoSkeleton -= Instance_desactivandoSkeleton;
			}
		}

		private void Instance_activandoSkeletonAsync(GizmosDeSkeleton target, bool firstCall, float startTime, ref bool keepWaiting, SkeletonEditorMode sender)
		{
			if (m_GizmosDeSkeleton != target)
			{
				return;
			}
			if (firstCall)
			{
				keepWaiting |= true;
				m_waitingDesactivation = true;
				IReadOnlyList<string> heelsRopa = GetHeelsRopa();
				for (int i = 0; i < heelsRopa.Count; i++)
				{
					m_ConjuntoDeRopaLoader.OcultarPieza(heelsRopa[i], ocultar: true, null);
				}
				TemporalInfoDialog temporalInfoDialog = Singleton<ModalWindow>.instance.MostrarTemporalInfoDialog();
				temporalInfoDialog.duration = 0.5f;
				temporalInfoDialog.info.text = "Deactivating High Heels...";
			}
			else
			{
				keepWaiting |= Time.time - startTime < 0.5f;
			}
		}

		private void Instance_desactivandoSkeleton(GizmosDeSkeleton arg1, SkeletonEditorMode arg2)
		{
			if (!m_waitingDesactivation)
			{
				return;
			}
			m_waitingDesactivation = false;
			if (m_GizmosDeSkeleton == arg1)
			{
				IReadOnlyList<string> heelsRopa = GetHeelsRopa();
				for (int i = 0; i < heelsRopa.Count; i++)
				{
					m_ConjuntoDeRopaLoader.OcultarPieza(heelsRopa[i], ocultar: false, null);
				}
			}
		}

		private IReadOnlyList<string> GetHeelsRopa()
		{
			m_TEMP.Clear();
			for (int i = 0; i < m_ConjuntoDeRopaLoader.piezasPuestas.Count; i++)
			{
				MapaDeRopa.RopaData dataDeRopa = m_ConjuntoDeRopaLoader.piezasPuestas[i].dataDeRopa;
				MapaDeRopa.RopaData.ShoesConfig shoesConfig = dataDeRopa.shoesConfig;
				if (shoesConfig.toeHeigth != 0f || shoesConfig.heelHeigth != 0f)
				{
					m_TEMP.Add(dataDeRopa.stringId);
				}
			}
			return m_TEMP;
		}
	}
}
