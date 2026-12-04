using System;
using System.Collections;
using Assets.Base.BeachGirl.Mapas.Runtime;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa.Glases
{
	public sealed class GlasesSkin : PiezaDeRopaBase
	{
		[Serializable]
		public class Bones
		{
			public Transform head;

			public Transform frente;

			public Transform ear_L;

			public Transform ear_R;

			public Transform temporal_L;

			public Transform temporal_R;

			public Transform nose_L;

			public Transform nose_R;

			public Transform back_def_L;

			public Transform back_def_R;

			public Transform temporal_def_L;

			public Transform temporal_def_R;

			public Transform front_def_Center;

			public Transform front_def_L;

			public Transform front_def_R;

			public Transform eye_def_L;

			public Transform eye_def_R;

			public Transform nose_def_L;

			public Transform nose_def_R;
		}

		public Bones bones = new Bones();

		private GuiasParaGlasesHelper m_helper;

		private Quaternion m_initialBackBoneLocalRotationL;

		private Quaternion m_initialBackBoneLocalRotationR;

		private Vector3 m_frenteDefaultLocalPositionDesdeHead;

		private Vector3 m_temportalDefaultLocalPositionDesdeFrenteL;

		private Vector3 m_temportalDefaultLocalPositionDesdeFrenteR;

		public float offsetLocalDeTemporal = 0.0012f;

		public float offsetLocalDeOrejas = 0.00025f;

		public float offsetLocalDeFrente = 0.00075f;

		public float offsetLocalDeNose = 0.00075f;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterAnimationConstraints;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.lateUpdateAfterCameraController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_helper = this.GetComponentEnRoot<GuiasParaGlasesHelper>();
			if (m_helper == null)
			{
				throw new ArgumentNullException("m_helper", "m_helper null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			MapaSingletonDeGlasesBones instance = MapaSingleton<MapaSingletonDeGlasesBones>.instance;
			bones.head = base.transform.FindDeepChild(instance.head);
			bones.frente = base.transform.FindDeepChild(instance.frente);
			bones.temporal_L = base.transform.FindDeepChild(instance.temporal_L);
			bones.temporal_R = base.transform.FindDeepChild(instance.temporal_R);
			bones.ear_L = base.transform.FindDeepChild(instance.ear_L);
			bones.ear_R = base.transform.FindDeepChild(instance.ear_R);
			bones.nose_L = base.transform.FindDeepChild(instance.nose_L);
			bones.nose_R = base.transform.FindDeepChild(instance.nose_R);
			bones.back_def_L = base.transform.FindDeepChild(instance.back_def_L);
			bones.back_def_R = base.transform.FindDeepChild(instance.back_def_R);
			bones.temporal_def_L = base.transform.FindDeepChild(instance.temporal_def_L);
			bones.temporal_def_R = base.transform.FindDeepChild(instance.temporal_def_R);
			bones.front_def_Center = base.transform.FindDeepChild(instance.front_def_Center);
			bones.front_def_L = base.transform.FindDeepChild(instance.front_def_L);
			bones.front_def_R = base.transform.FindDeepChild(instance.front_def_R);
			bones.eye_def_L = base.transform.FindDeepChild(instance.eye_def_L);
			bones.eye_def_R = base.transform.FindDeepChild(instance.eye_def_R);
			bones.nose_def_L = base.transform.FindDeepChild(instance.nose_def_L);
			bones.nose_def_R = base.transform.FindDeepChild(instance.nose_def_R);
			m_initialBackBoneLocalRotationL = bones.back_def_L.localRotation;
			m_initialBackBoneLocalRotationR = bones.back_def_R.localRotation;
			m_frenteDefaultLocalPositionDesdeHead = bones.head.InverseTransformPoint(bones.frente.position);
			m_temportalDefaultLocalPositionDesdeFrenteL = bones.frente.InverseTransformPoint(bones.temporal_L.position);
			m_temportalDefaultLocalPositionDesdeFrenteR = bones.frente.InverseTransformPoint(bones.temporal_R.position);
		}

		protected override Transform ObtenerBoneTargetParaSubSkin<T>(MapaDeRopa.RopaData.SkinCollider.TipoDeMontura tipoDeMontura, T subSkin)
		{
			if (tipoDeMontura == MapaDeRopa.RopaData.SkinCollider.TipoDeMontura.skinSkeleton)
			{
				return m_helper.head;
			}
			return base.owner.rootBone;
		}

		public override void OnUpdateEvent1()
		{
			bones.head.SetPositionAndRotation(m_helper.head.position, m_helper.head.rotation);
			bones.head.localScale = m_helper.head.lossyScale;
		}

		public override void OnUpdateEvent2()
		{
			bones.head.SetPositionAndRotation(m_helper.head.position, m_helper.head.rotation);
			bones.head.localScale = m_helper.head.lossyScale;
			bones.frente.position = bones.head.TransformPoint(m_frenteDefaultLocalPositionDesdeHead);
			bones.frente.localScale = Vector3.one;
			bones.temporal_L.rotation = m_helper.guias.temporalL.rotation;
			bones.temporal_R.rotation = m_helper.guias.temporalR.rotation;
			Vector3 position = Math3d.ProjectPointOnPlane(m_helper.guias.temporalL.forward, m_helper.guias.temporalL.position, bones.frente.TransformPoint(m_temportalDefaultLocalPositionDesdeFrenteL));
			bones.temporal_L.position = position;
			bones.temporal_L.position = bones.temporal_L.TransformPoint(new Vector3(0f, 0f, offsetLocalDeTemporal));
			Vector3 position2 = Math3d.ProjectPointOnPlane(m_helper.guias.temporalR.forward, m_helper.guias.temporalR.position, bones.frente.TransformPoint(m_temportalDefaultLocalPositionDesdeFrenteR));
			bones.temporal_R.position = position2;
			bones.temporal_R.position = bones.temporal_R.TransformPoint(new Vector3(0f, 0f, offsetLocalDeTemporal));
			bones.ear_L.SetPositionAndRotation(m_helper.guias.orejaL.TransformPoint(new Vector3(0f, 0f, offsetLocalDeOrejas)), m_helper.guias.orejaL.rotation);
			bones.ear_R.SetPositionAndRotation(m_helper.guias.orejaR.TransformPoint(new Vector3(0f, 0f, offsetLocalDeOrejas)), m_helper.guias.orejaR.rotation);
			Vector3 point = Math3d.ProjectPointOnPlane(m_helper.guias.front1.forward, m_helper.guias.front1.position, bones.frente.position);
			point = Math3d.ProjectPointOnPlane(m_helper.guias.front2.forward, m_helper.guias.front2.position, point);
			point = Math3d.ProjectPointOnPlane(m_helper.guias.front3.forward, m_helper.guias.front3.position, point);
			for (int i = 0; i < 4; i++)
			{
				if (Vector3.Dot((point - m_helper.guias.front1.position).normalized, m_helper.guias.front1.forward) <= 0f)
				{
					point = Math3d.ProjectPointOnPlane(m_helper.guias.front1.forward, m_helper.guias.front1.position, point);
				}
				if (Vector3.Dot((point - m_helper.guias.front2.position).normalized, m_helper.guias.front2.forward) <= 0f)
				{
					point = Math3d.ProjectPointOnPlane(m_helper.guias.front2.forward, m_helper.guias.front2.position, point);
				}
				if (Vector3.Dot((point - m_helper.guias.front3.position).normalized, m_helper.guias.front3.forward) <= 0f)
				{
					point = Math3d.ProjectPointOnPlane(m_helper.guias.front3.forward, m_helper.guias.front3.position, point);
				}
			}
			bones.frente.position = bones.frente.TransformPoint(bones.frente.InverseTransformPoint(point) + new Vector3(0f, 0f, offsetLocalDeFrente));
			bones.nose_L.SetPositionAndRotation(m_helper.guias.noseL.TransformPoint(new Vector3(0f, 0f, offsetLocalDeNose)), m_helper.guias.noseL.rotation);
			bones.nose_R.SetPositionAndRotation(m_helper.guias.noseR.TransformPoint(new Vector3(0f, 0f, offsetLocalDeNose)), m_helper.guias.noseR.rotation);
			Quaternion rotation = Math3d.DampedTrackRotation(bones.back_def_L, bones.temporal_def_L, m_initialBackBoneLocalRotationL, Vector3.forward, drawAxis: false);
			Quaternion rotation2 = Math3d.DampedTrackRotation(bones.back_def_R, bones.temporal_def_R, m_initialBackBoneLocalRotationR, Vector3.forward, drawAxis: false);
			bones.back_def_L.rotation = rotation;
			bones.back_def_R.rotation = rotation2;
		}

		protected override IEnumerator OnSkinCollidersLoaded()
		{
			yield return base.OnSkinCollidersLoaded();
			for (int i = 0; i < m_subSkins.Count; i++)
			{
				Skin skin = m_subSkins[i];
				if (skin is HitSkinBasica)
				{
					skin.GetComponentNotNull<VisualmenteTransparenteHitSkin>();
				}
			}
		}
	}
}
