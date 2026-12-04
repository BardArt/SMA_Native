using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Penes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Props
{
	public sealed class SpeculumsAction : GrabbableToyFireActionWithPoser
	{
		[Serializable]
		public class PointConfig
		{
			public float initialColliderAnchoMod = 1f;
		}

		[Serializable]
		public class PointData
		{
			public PenisPointCollider main;

			public PenisPointCollider complemento;

			public ModificadorDeFloat mainAnchoMod;

			public ModificadorDeFloat complementoAnchoMod;

			public void Init(PenisPart part, SpeculumsAction owner)
			{
				main = part.mainCollider;
				complemento = part.complementoCollider;
				mainAnchoMod = main.modificableDeAncho.ObtenerModificadorNotNull(owner);
				complementoAnchoMod = complemento.modificableDeAncho.ObtenerModificadorNotNull(owner);
			}

			public void Init(Penetrador penetrador, int index, SpeculumsAction owner)
			{
				Init(penetrador.partesEnOrden[index], owner);
			}

			public void Update(PointConfig config, float w, float power)
			{
				mainAnchoMod.valor.valor = (complementoAnchoMod.valor.valor = Mathf.Lerp(config.initialColliderAnchoMod, 1f, w.OutPow(power)));
			}
		}

		[Serializable]
		public class JawBoneFollowingData
		{
			public Transform jaw;

			public Transform self;

			public Transform peneBase;

			public Transform target;

			public void Init(Transform Self, Transform Jaw, Penetrador penetrador, int index)
			{
				Init(Self, Jaw, penetrador, penetrador.partesEnOrden[index]);
			}

			public void Init(Transform Self, Transform Jaw, Penetrador penetrador, PenisPart parte)
			{
				peneBase = penetrador.penisLinearChain.puntoBaseTransform;
				self = Self;
				jaw = Jaw;
				target = parte.charBone;
			}

			public void Follow()
			{
				Vector3 localPosition = peneBase.InverseTransformPoint(target.position);
				Quaternion localRotation = Quaternion.Inverse(peneBase.rotation) * target.rotation;
				self.SetLocalPositionAndRotation(localPosition, localRotation);
			}
		}

		[Header("Speculums General")]
		[SerializeField]
		private Transform m_supJaws;

		[SerializeField]
		private Transform m_infJaws;

		[SerializeField]
		private Vector3 m_jawAxis = Vector3.right;

		[SerializeField]
		private float m_maxAngle = 8.8f;

		[SerializeField]
		private PointConfig m_config000 = new PointConfig();

		[SerializeField]
		private PointConfig m_config001 = new PointConfig();

		[SerializeField]
		private PointConfig m_config002 = new PointConfig();

		[SerializeField]
		private PointConfig m_config003 = new PointConfig();

		[SerializeField]
		private PointConfig m_config004 = new PointConfig();

		[SerializeField]
		private PointConfig m_config005 = new PointConfig();

		[SerializeField]
		private PointData m_data000 = new PointData();

		[SerializeField]
		private PointData m_data001 = new PointData();

		[SerializeField]
		private PointData m_data002 = new PointData();

		[SerializeField]
		private PointData m_data003 = new PointData();

		[SerializeField]
		private PointData m_data004 = new PointData();

		[SerializeField]
		private PointData m_data005 = new PointData();

		private Quaternion m_supJawsInitialLocalRot;

		private Quaternion m_infJawsInitialLocalRot;

		private Quaternion m_supJawsEndLocalRot;

		private Quaternion m_infJawsEndLocalRot;

		[Header("Speculums Follow Logic")]
		[SerializeField]
		private bool doFollow = true;

		[SerializeField]
		private string m_boneName = "Bone";

		[SerializeField]
		private string m_upperNameChange = "Upper";

		[SerializeField]
		private string m_lowerNameChange = "Lower";

		[ReadOnlyUI]
		[SerializeField]
		private JawBoneFollowingData[] m_JawBoneFollowingData;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.afterPhyscisConstraints;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_supJaws == null)
			{
				throw new ArgumentNullException("m_supJaws", "m_supJaws null reference.");
			}
			if (m_infJaws == null)
			{
				throw new ArgumentNullException("m_infJaws", "m_infJaws null reference.");
			}
			m_supJawsInitialLocalRot = m_supJaws.localRotation;
			m_infJawsInitialLocalRot = m_infJaws.localRotation;
			m_supJawsEndLocalRot = m_supJawsInitialLocalRot * Quaternion.AngleAxis(m_maxAngle / -2f, m_jawAxis);
			m_infJawsEndLocalRot = m_infJawsInitialLocalRot * Quaternion.AngleAxis(m_maxAngle / 2f, m_jawAxis);
		}

		protected override void OnToyStared()
		{
			m_data000.Init(m_GrabbableToy.toy, 0, this);
			m_data001.Init(m_GrabbableToy.toy, 1, this);
			m_data002.Init(m_GrabbableToy.toy, 2, this);
			m_data003.Init(m_GrabbableToy.toy, 3, this);
			m_data004.Init(m_GrabbableToy.toy, 4, this);
			m_data005.Init(m_GrabbableToy.toy, 5, this);
			OnPenisStart_FollowLogic();
		}

		private void OnPenisStart_FollowLogic()
		{
			string newValue = m_boneName + m_upperNameChange;
			string newValue2 = m_boneName + m_lowerNameChange;
			List<JawBoneFollowingData> list = new List<JawBoneFollowingData>();
			for (int i = 0; i < m_GrabbableToy.toy.partesEnOrden.Count; i++)
			{
				Transform charBone = m_GrabbableToy.toy.partesEnOrden[i].charBone;
				string aName = charBone.name.Replace(m_boneName, newValue);
				string aName2 = charBone.name.Replace(m_boneName, newValue2);
				Transform transform = m_supJaws.FindDeepChild(aName);
				if (transform == null)
				{
					throw new ArgumentNullException("selfUpper", "selfUpper null reference.");
				}
				Transform transform2 = m_infJaws.FindDeepChild(aName2);
				if (transform2 == null)
				{
					throw new ArgumentNullException("selfLower", "selfLower null reference.");
				}
				JawBoneFollowingData jawBoneFollowingData = new JawBoneFollowingData();
				jawBoneFollowingData.Init(transform, m_supJaws, m_GrabbableToy.toy, i);
				list.Add(jawBoneFollowingData);
				JawBoneFollowingData jawBoneFollowingData2 = new JawBoneFollowingData();
				jawBoneFollowingData2.Init(transform2, m_infJaws, m_GrabbableToy.toy, i);
				list.Add(jawBoneFollowingData2);
			}
			m_JawBoneFollowingData = list.ToArray();
		}

		protected override void OnFireActionWeightUpdated(bool changed, bool increasing)
		{
			base.OnFireActionWeightUpdated(changed, increasing);
			m_supJaws.localRotation = Quaternion.Slerp(m_supJawsInitialLocalRot, m_supJawsEndLocalRot, m_currentFireActionValue);
			m_infJaws.localRotation = Quaternion.Slerp(m_infJawsInitialLocalRot, m_infJawsEndLocalRot, m_currentFireActionValue);
			m_data000.Update(m_config000, m_currentFireActionValue, 1f);
			m_data001.Update(m_config001, m_currentFireActionValue, 1f);
			m_data002.Update(m_config002, m_currentFireActionValue, 1f);
			m_data003.Update(m_config003, m_currentFireActionValue, 1f);
			m_data004.Update(m_config004, m_currentFireActionValue, 1f);
			m_data005.Update(m_config005, m_currentFireActionValue, 1f);
		}

		public override void OnUpdateEvent2()
		{
			if (doFollow && m_GrabbableToy.estado != GrabbablePropEstado.NotGrabbed)
			{
				for (int num = m_JawBoneFollowingData.Length - 1; num >= 0; num--)
				{
					m_JawBoneFollowingData[num].Follow();
				}
			}
		}
	}
}
