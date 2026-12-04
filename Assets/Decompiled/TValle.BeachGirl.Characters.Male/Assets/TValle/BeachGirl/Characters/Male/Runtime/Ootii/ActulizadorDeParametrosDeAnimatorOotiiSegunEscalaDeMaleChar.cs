using System;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;
using com.ootii.Actors;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Ootii
{
	public class ActulizadorDeParametrosDeAnimatorOotiiSegunEscalaDeMaleChar : CustomMonobehaviour
	{
		[Serializable]
		public class Data
		{
			public float bodyCapsuleRadius;

			public float bodyCapsuleBottomOffset;

			public float footSphereRadius;

			public float footSphereBottomOffset;
		}

		private Character m_character;

		private MaleCharScaleChangedBroadCaster m_MaleCharScaleChangedBroadCaster;

		private ActorController m_ActorController;

		[ReadOnlyUI]
		[SerializeField]
		private Data m_defaultData = new Data();

		[ReadOnlyUI]
		[SerializeField]
		private Data m_currentData = new Data();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_MaleCharScaleChangedBroadCaster = this.GetComponentEnRoot<MaleCharScaleChangedBroadCaster>();
			if (m_MaleCharScaleChangedBroadCaster == null)
			{
				throw new ArgumentNullException("m_MaleCharScaleChangedBroadCaster", "m_MaleCharScaleChangedBroadCaster null reference.");
			}
			m_ActorController = this.GetComponentEnRoot<ActorController>();
			if (m_ActorController == null)
			{
				throw new ArgumentNullException("m_ActorController", "m_ActorController null reference.");
			}
			m_ActorController.stared += M_ActorController_stared;
		}

		private void M_ActorController_stared(ActorController obj)
		{
			GetShapes(out var body, out var foot);
			GetData(body, foot, m_defaultData);
			GetData(body, foot, m_currentData);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_MaleCharScaleChangedBroadCaster != null)
			{
				m_MaleCharScaleChangedBroadCaster.scaleChanged += M_MaleCharScaleChangedBroadCaster_scaleChanged;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_MaleCharScaleChangedBroadCaster != null)
			{
				m_MaleCharScaleChangedBroadCaster.scaleChanged -= M_MaleCharScaleChangedBroadCaster_scaleChanged;
			}
		}

		private void M_MaleCharScaleChangedBroadCaster_scaleChanged(Vector3 last, Vector3 current, MaleCharScaleChangedBroadCaster sender)
		{
			if (m_ActorController?.BodyShapes != null && m_ActorController.BodyShapes.Count != 0)
			{
				ModData(m_defaultData, m_currentData, m_character.escala);
				GetShapes(out var body, out var foot);
				SetData(body, foot, m_currentData);
			}
		}

		private void GetShapes(out BodyCapsule body, out BodySphere foot)
		{
			if (m_ActorController?.BodyShapes == null)
			{
				throw new ArgumentNullException("m_ActorController?.BodyShapes", "m_ActorController?.BodyShapes null reference.");
			}
			body = m_ActorController.BodyShapes[0] as BodyCapsule;
			if (body == null)
			{
				Debug.LogError("el primer body shape debe ser el de cuerpo q es capsula");
			}
			foot = m_ActorController.BodyShapes[1] as BodySphere;
			if (foot == null)
			{
				Debug.LogError("el segundo body shape debe ser el de pies q es esfera");
			}
		}

		private static void GetData(BodyCapsule body, BodySphere foot, Data data)
		{
			data.bodyCapsuleRadius = body.Radius;
			data.bodyCapsuleBottomOffset = body.Offset.y;
			data.footSphereRadius = foot.Radius;
			data.footSphereBottomOffset = foot.Offset.y;
		}

		private static void SetData(BodyCapsule body, BodySphere foot, Data data)
		{
			body.Radius = data.bodyCapsuleRadius;
			body.Offset = new Vector3(0f, data.bodyCapsuleBottomOffset, 0f);
			foot.Radius = data.footSphereRadius;
			foot.Offset = new Vector3(0f, data.footSphereBottomOffset, 0f);
		}

		private static void ModData(Data defaultData, Data data, float mod)
		{
			data.bodyCapsuleRadius = defaultData.bodyCapsuleRadius * mod;
			data.bodyCapsuleBottomOffset = defaultData.bodyCapsuleBottomOffset * mod;
			data.footSphereRadius = defaultData.footSphereRadius * mod;
			data.footSphereBottomOffset = defaultData.footSphereBottomOffset * mod;
		}
	}
}
