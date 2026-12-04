using System;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Colliders
{
	public sealed class LenguaColliders : CustomUpdatedMonobehaviourBase
	{
		private GuiasParaTongueHelper m_GuiasParaTongueHelper;

		private BoxCollider m_baseCollider;

		private BoxCollider m_middleCollider;

		private BoxCollider m_tipCollider;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforeDynamicColliders;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init()
		{
			m_GuiasParaTongueHelper = this.GetComponentEnRoot<GuiasParaTongueHelper>();
			if (m_GuiasParaTongueHelper == null)
			{
				throw new ArgumentNullException("m_GuiasParaTongueHelper", "m_GuiasParaTongueHelper null reference.");
			}
			m_baseCollider = base.transform.CreateChild("LenguaColliderBase").gameObject.AddComponent<BoxCollider>();
			m_middleCollider = base.transform.CreateChild("LenguaColliderMedio").gameObject.AddComponent<BoxCollider>();
			m_tipCollider = base.transform.CreateChild("LenguaColliderPunta").gameObject.AddComponent<BoxCollider>();
			Initialize();
			ManualStart();
			UpdateColliders();
		}

		public override void OnUpdateEvent1()
		{
			UpdateColliders();
		}

		public void UpdateColliders()
		{
			Transform obj = m_baseCollider.transform;
			Transform transform = m_middleCollider.transform;
			Transform transform2 = m_tipCollider.transform;
			Vector3 position = m_GuiasParaTongueHelper.guias.l002.position;
			Vector3 position2 = m_GuiasParaTongueHelper.guias.r002.position;
			Vector3 position3 = m_GuiasParaTongueHelper.guias.l001.position;
			Vector3 position4 = m_GuiasParaTongueHelper.guias.r001.position;
			Vector3 position5 = m_GuiasParaTongueHelper.guias.l.position;
			Vector3 position6 = m_GuiasParaTongueHelper.guias.r.position;
			Vector3 position7 = m_GuiasParaTongueHelper.guias.middle.position;
			Vector3 position8 = m_GuiasParaTongueHelper.guias.middle001.position;
			Vector3 position9 = m_GuiasParaTongueHelper.guias.middle002.position;
			Vector3 vector = (position + position2) / 2f;
			Vector3 vector2 = position9 - vector;
			Vector3 normalized = vector2.normalized;
			float magnitude = vector2.magnitude;
			Vector3 vector3 = position2 - vector;
			Vector3 normalized2 = vector3.normalized;
			float magnitude2 = vector3.magnitude;
			transform2.position = vector;
			transform2.rotation = Quaternion.LookRotation(normalized, Vector3.Cross(normalized, normalized2));
			m_tipCollider.size = new Vector3(magnitude2 * 2f, magnitude * 2f, magnitude * 2f) * 0.75f;
			Vector3 vector4 = (position3 + position4) / 2f;
			Vector3 vector5 = position8 - vector4;
			Vector3 normalized3 = vector5.normalized;
			float magnitude3 = vector5.magnitude;
			float magnitude4 = (position4 - vector4).magnitude;
			transform.position = vector4;
			transform.rotation = Quaternion.LookRotation(vector - vector4, normalized3);
			m_middleCollider.size = new Vector3(magnitude4 * 2f, magnitude3 * 2f, (vector - vector4).magnitude * 2f) * 0.75f;
			Vector3 vector6 = (position5 + position6) / 2f;
			Vector3 vector7 = position7 - vector6;
			Vector3 normalized4 = vector7.normalized;
			float magnitude5 = vector7.magnitude;
			float magnitude6 = (position6 - vector6).magnitude;
			obj.position = vector6;
			obj.rotation = Quaternion.LookRotation(vector4 - vector6, normalized4);
			m_baseCollider.size = new Vector3(magnitude6 * 2f, magnitude5 * 2f, (vector4 - vector6).magnitude * 2f) * 0.75f;
		}
	}
}
