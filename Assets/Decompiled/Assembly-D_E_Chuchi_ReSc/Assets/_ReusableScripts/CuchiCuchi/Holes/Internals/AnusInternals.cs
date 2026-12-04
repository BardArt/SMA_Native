using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.Constraints.Anus;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Unity.Mathematics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals
{
	public class AnusInternals : HoleInternal, IAnusInternals, IHoleInternals
	{
		[Serializable]
		public class DesgasteConfig
		{
			public float power = 1f;

			public float maxScaleMod = 6f;

			public float minScaleMod = 4f;
		}

		[Header("Anus")]
		[SerializeField]
		private AnusHoleInnerConstraintsAdder m_AnusHoleInnerConstraintsAdder;

		public ConfigLateral configLateral = new ConfigLateral();

		[Header("Puntos Elasticos")]
		[SerializeField]
		private Seccion m_anus = new Seccion();

		[SerializeField]
		private Seccion m_rectus = new Seccion();

		[SerializeField]
		private Seccion m_intestines = new Seccion();

		[Header("Puntos")]
		[SerializeField]
		private Seccion m_intestinesTip = new Seccion();

		[SerializeField]
		private Seccion m_overIntestines = new Seccion();

		[SerializeField]
		private Transform m_anusStartBone;

		[SerializeField]
		private Transform m_IntestinalTipRoot;

		[SerializeField]
		private Transform m_IntestinalTip;

		[Header("Anus Configs")]
		public float tipPositionByPenetrationOutPower = 1f;

		public ConfigScale configScaleForAnus000 = new ConfigScale();

		public ConfigScale configScaleForAnus001 = new ConfigScale();

		public ConfigScale configScaleForAnus002 = new ConfigScale();

		public ConfigScale configScaleForAnus003 = new ConfigScale();

		public ConfigScale configScaleForRectus000 = new ConfigScale();

		public ConfigScale configScaleForRectus001 = new ConfigScale();

		public ConfigScale configScaleForRectus002 = new ConfigScale();

		public ConfigScale configScaleForRectus003 = new ConfigScale();

		public ConfigScale configScaleForRectus = new ConfigScale();

		public ConfigScale configScaleForIntestinal = new ConfigScale();

		private IAnusDesgastable m_desgastable;

		[Header("Desgaste")]
		public DesgasteConfig desgasteConfig = new DesgasteConfig();

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentDesgaste;

		[Header("Hole Mount")]
		[SerializeField]
		private Transform m_holeRoot;

		private void AwakeDesgaste()
		{
			m_desgastable = this.GetComponentEnRoot<IAnusDesgastable>();
		}

		private void UpdateDesgaste()
		{
			m_currentDesgaste = m_desgastable.anchura.current;
		}

		private float2 GetCanalDefaultScale(float defaultScaleX, float defaultScaleY, int index, int cantidad)
		{
			float t = Mathf.InverseLerp(cantidad, 1f, index + 1).OutPow(desgasteConfig.power);
			float num = Mathf.Lerp(desgasteConfig.minScaleMod, desgasteConfig.maxScaleMod, t);
			float x = Mathf.Lerp(defaultScaleX, defaultScaleX * num, m_currentDesgaste);
			float y = Mathf.Lerp(defaultScaleY, defaultScaleY * num, m_currentDesgaste);
			return new float2(x, y);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_AnusHoleInnerConstraintsAdder == null)
			{
				throw new ArgumentNullException("m_AnusHoleInnerConstraintsAdder", "m_AnusHoleInnerConstraintsAdder null reference.");
			}
			if (m_anusStartBone == null)
			{
				throw new ArgumentNullException("m_anusStartBone", "m_anusStartBone null reference.");
			}
			if (m_IntestinalTipRoot == null)
			{
				throw new ArgumentNullException("m_IntestinalTipRoot", "m_IntestinalTipRoot null reference.");
			}
			if (m_IntestinalTip == null)
			{
				throw new ArgumentNullException("m_IntestinalTip", "m_IntestinalTip null reference.");
			}
			AwakeDesgaste();
		}

		protected override void Starting()
		{
		}

		private void MountHole()
		{
			ArmatureSkins componentEnRoot = m_hole.owner.GetComponentEnRoot<ArmatureSkins>();
			HashSet<Transform> holeBonesSet = new HashSet<Transform>(m_holeRoot.GetComponentsInChildren<Transform>());
			Skin.CambiarBonesReferences(componentEnRoot, m_SkinnedMeshRenderer, (Transform t) => holeBonesSet.Contains(t));
		}

		protected override void Started()
		{
			MountHole();
		}

		protected override void FixRotations()
		{
			base.FixRotations();
			ResetScales();
			UpdateIntestinalTip();
		}

		private void UpdateIntestinalTip()
		{
			m_AllPuntosDicc[m_IntestinalTip].ForzeUpdatePositionByPenetrationTip(m_hole);
		}

		private void ResetScales()
		{
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Anus_000, 2f, GetCanalDefaultScale(configScaleForAnus000.defaultScaleX, configScaleForAnus000.defaultScaleY, 0, 4));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Anus_001, 2f, GetCanalDefaultScale(configScaleForAnus001.defaultScaleX, configScaleForAnus001.defaultScaleY, 1, 4));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Anus_002, 2f, GetCanalDefaultScale(configScaleForAnus002.defaultScaleX, configScaleForAnus002.defaultScaleY, 2, 4));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Anus_003, 2f, GetCanalDefaultScale(configScaleForAnus003.defaultScaleX, configScaleForAnus003.defaultScaleY, 3, 4));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Rectus_000, 2f, new float2(configScaleForRectus000.defaultScaleX, configScaleForRectus000.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Rectus_001, 2f, new float2(configScaleForRectus001.defaultScaleX, configScaleForRectus001.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Rectus_002, 2f, new float2(configScaleForRectus002.defaultScaleX, configScaleForRectus002.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Rectus_003, 2f, new float2(configScaleForRectus003.defaultScaleX, configScaleForRectus003.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Rectus_004, 2f, new float2(configScaleForRectus.defaultScaleX, configScaleForRectus.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Rectus_005, 2f, new float2(configScaleForRectus.defaultScaleX, configScaleForRectus.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Rectus_006, 2f, new float2(configScaleForRectus.defaultScaleX, configScaleForRectus.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Rectus_007, 2f, new float2(configScaleForRectus.defaultScaleX, configScaleForRectus.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Intestinal_000, 2f, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Intestinal_001, 2f, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Intestinal_002, 2f, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Intestinal_003, 2f, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
			HoleInternal.ResetScaleToStretchTo(m_AnusHoleInnerConstraintsAdder.m_Intestinal_004, 2f, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
		}

		protected override void AfterElasticLoops()
		{
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Anus_000, configScaleForAnus000, GetCanalDefaultScale(configScaleForAnus000.defaultScaleX, configScaleForAnus000.defaultScaleY, 0, 4));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Anus_001, configScaleForAnus001, GetCanalDefaultScale(configScaleForAnus001.defaultScaleX, configScaleForAnus001.defaultScaleY, 1, 4));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Anus_002, configScaleForAnus002, GetCanalDefaultScale(configScaleForAnus002.defaultScaleX, configScaleForAnus002.defaultScaleY, 2, 4));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Anus_003, configScaleForAnus003, GetCanalDefaultScale(configScaleForAnus003.defaultScaleX, configScaleForAnus003.defaultScaleY, 3, 4));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Rectus_000, configScaleForRectus000, new float2(configScaleForRectus000.defaultScaleX, configScaleForRectus000.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Rectus_001, configScaleForRectus001, new float2(configScaleForRectus001.defaultScaleX, configScaleForRectus001.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Rectus_002, configScaleForRectus002, new float2(configScaleForRectus002.defaultScaleX, configScaleForRectus002.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Rectus_003, configScaleForRectus003, new float2(configScaleForRectus003.defaultScaleX, configScaleForRectus003.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Rectus_004, configScaleForRectus, new float2(configScaleForRectus.defaultScaleX, configScaleForRectus.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Rectus_005, configScaleForRectus, new float2(configScaleForRectus.defaultScaleX, configScaleForRectus.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Rectus_006, configScaleForRectus, new float2(configScaleForRectus.defaultScaleX, configScaleForRectus.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Rectus_007, configScaleForRectus, new float2(configScaleForRectus.defaultScaleX, configScaleForRectus.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Intestinal_000, configScaleForIntestinal, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Intestinal_001, configScaleForIntestinal, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Intestinal_002, configScaleForIntestinal, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Intestinal_003, configScaleForIntestinal, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
			HoleInternal.SetScaleToStretchTo(this, m_AnusHoleInnerConstraintsAdder.m_Intestinal_004, configScaleForIntestinal, new float2(configScaleForIntestinal.defaultScaleX, configScaleForIntestinal.defaultScaleY));
			UpdateDesgaste();
		}

		protected override bool MaxAngleLateral1PointsOfRanges(out Vector3 worldStartPoint, out Vector3 worldEndPoint, out Vector3 worldNormal, out Vector3 worldConePoint, out float coneAngle, out float worldConeMaxRadius)
		{
			worldStartPoint = m_hole.entrada.position;
			worldEndPoint = m_hole.fondoPhysics.position;
			worldNormal = -m_hole.worldOutHoleDirection;
			worldConePoint = worldStartPoint + worldNormal * configLateral.point1Retroceso * m_hole.owner.escala;
			coneAngle = configLateral.maxAngle1;
			worldConeMaxRadius = Vector3.Distance(worldConePoint, worldEndPoint) * Mathf.Tan(coneAngle * (MathF.PI / 180f));
			worldStartPoint += worldNormal * m_hole.owner.escala * 0.001f;
			return true;
		}

		protected override void MaxAngleLateralLastPointsOfRanges(out Vector3 worldStartPoint, out Vector3 worldEndPoint, out Vector3 worldNormal, out Vector3 worldConePoint, out float coneAngle, out float worldConeMaxRadius)
		{
			MaxAngleLateral1PointsOfRanges(out worldStartPoint, out worldEndPoint, out worldNormal, out worldConePoint, out coneAngle, out worldConeMaxRadius);
		}

		protected override void ProduceElasticPoints(List<ElasticInternalPoint> puntos)
		{
			HoleInternal.ProduceSetionElasticPoints(puntos, null, m_anus, m_rectus, canChangePositionToProyectedPenisPosition: true);
			HoleInternal.ProduceSetionElasticPoints(puntos, m_anus, m_rectus, m_intestines, canChangePositionToProyectedPenisPosition: true);
			HoleInternal.ProduceSetionElasticPoints(puntos, m_rectus, m_intestines, null, canChangePositionToProyectedPenisPosition: true);
			puntos.First().previus = m_anusStartBone;
			HoleInternal.ProduceSetionElasticPoints(puntos, null, m_overIntestines, null, canChangePositionToProyectedPenisPosition: false);
		}

		protected override void ProducePoints(List<InternalPoint> puntos)
		{
			HoleInternal.ProduceSetionPoints(puntos, m_intestinesTip);
		}
	}
}
