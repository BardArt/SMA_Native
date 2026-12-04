using System;
using System.Collections;
using System.Linq;
using Assets.MeshCalcules.ImplementacionLayer.LocalSkining_NormalRecalcules;
using Assets.Scripts.MeshCalcules;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.LocalSkining;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.RecalculeNormals;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.RecalculeNormals;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.MeshCalcules
{
	public sealed class NormalRecalculateModeChanger : CustomUpdatedMonobehaviourBase
	{
		public enum Mode
		{
			None,
			vertexGroupsInverseSkinningCPU,
			fullMeshBakingSendToGPU
		}

		private IWorkingMesh m_IWorkingMesh;

		private GameObject[] m_vertexGroupCalculators;

		private GameObject m_fullMeshRecalculator;

		public Mode mode = Mode.vertexGroupsInverseSkinningCPU;

		[ReadOnlyUI]
		[SerializeField]
		private Mode m_currentMode;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdateAfterCameraController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IWorkingMesh = GetComponent<IWorkingMesh>();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_IWorkingMesh.isInitiated)
			{
				yield return null;
			}
			VertexGroupSkinner[] vgs = GetComponentsInChildren<VertexGroupSkinner>();
			VertexGroupNormalRecalculator[] vgr = GetComponentsInChildren<VertexGroupNormalRecalculator>();
			VertexGroupNormalChanger[] vgnc = GetComponentsInChildren<VertexGroupNormalChanger>();
			MeshNormalRecalculatorHybrid fullMeshRecalculator = GetComponentInChildren<MeshNormalRecalculatorHybrid>();
			foreach (VertexGroupSkinner vg in vgs)
			{
				if (vg.enabled)
				{
					while (!vg.initiated)
					{
						yield return null;
					}
				}
			}
			foreach (VertexGroupNormalRecalculator vg2 in vgr)
			{
				if (vg2.enabled)
				{
					while (!vg2.initiated)
					{
						yield return null;
					}
				}
			}
			foreach (VertexGroupNormalChanger vg3 in vgnc)
			{
				if (vg3.enabled)
				{
					while (!vg3.initiated)
					{
						yield return null;
					}
				}
			}
			while (!fullMeshRecalculator.isStared)
			{
				yield return null;
			}
			yield return null;
			m_vertexGroupCalculators = vgs.Select((VertexGroupSkinner vertexGroupSkinner) => vertexGroupSkinner.gameObject).Distinct().ToArray();
			m_fullMeshRecalculator = fullMeshRecalculator.gameObject;
		}

		public override void OnUpdateEvent1()
		{
			mode = ((!Singleton<ConfiguracionGeneralDeGraficos>.instance.current.fullBodyNormalRecalculation) ? Mode.vertexGroupsInverseSkinningCPU : Mode.fullMeshBakingSendToGPU);
			if (mode == m_currentMode)
			{
				return;
			}
			switch (mode)
			{
			case Mode.None:
				m_fullMeshRecalculator.SetActive(value: false);
				m_vertexGroupCalculators.ForEach(delegate(GameObject vg)
				{
					vg.SetActive(value: false);
				});
				break;
			case Mode.vertexGroupsInverseSkinningCPU:
				m_fullMeshRecalculator.SetActive(value: false);
				m_vertexGroupCalculators.ForEach(delegate(GameObject vg)
				{
					vg.SetActive(value: true);
				});
				break;
			case Mode.fullMeshBakingSendToGPU:
				m_vertexGroupCalculators.ForEach(delegate(GameObject vg)
				{
					vg.SetActive(value: false);
				});
				m_fullMeshRecalculator.SetActive(value: true);
				break;
			default:
				throw new ArgumentOutOfRangeException(mode.ToString());
			}
			m_currentMode = mode;
			m_IWorkingMesh.workingMesh.SetNormals(m_IWorkingMesh.normalesOriginales.Reinterpret<Vector3>().ToArray());
		}
	}
}
