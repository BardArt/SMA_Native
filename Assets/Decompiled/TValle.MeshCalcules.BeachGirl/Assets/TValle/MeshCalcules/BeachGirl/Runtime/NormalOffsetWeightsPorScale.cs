using System;
using System.Collections;
using Assets.Scripts.MeshCalcules;
using Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime
{
	[RequireComponent(typeof(IVertexGroupNormalRecalculator))]
	public class NormalOffsetWeightsPorScale : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float scaleToMin;

			public float scaleToMax = 1f;

			public float minOffsetWeight;

			public float maxOffsetWeight = 1f;

			public float outPower = 1f;
		}

		public float weight = 1f;

		public string scalerBone;

		public Config config = new Config();

		private IVertexGroupNormalRecalculator m_rec;

		private IWorkingMesh m_mesh;

		[SerializeField]
		private Transform m_target;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshVertexGroupModsUpdate1;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.meshVertexGroupModsUpdate2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_rec = GetComponent<IVertexGroupNormalRecalculator>();
			m_mesh = GetComponentInParent<IWorkingMesh>();
			if (!m_mesh.isInitiated)
			{
				yield return null;
			}
			if (!m_rec.initiated)
			{
				yield return null;
			}
			int index = m_mesh.skeleton.IndexDeBoneEnSkeletonGeneral(scalerBone);
			m_target = m_mesh.skeleton.todosLosBones[index];
		}

		public override void OnUpdateEvent1()
		{
			if (m_target.hasChanged)
			{
				float value = m_target.localScale.Escala();
				float t = Mathf.InverseLerp(config.scaleToMin, config.scaleToMax, value).OutPow(config.outPower);
				t = Mathf.Lerp(config.minOffsetWeight, config.maxOffsetWeight, t);
				m_rec.offsetWeights = Mathf.Lerp(1f, t, weight);
			}
		}

		public override void OnUpdateEvent2()
		{
			m_target.hasChanged = false;
		}
	}
}
