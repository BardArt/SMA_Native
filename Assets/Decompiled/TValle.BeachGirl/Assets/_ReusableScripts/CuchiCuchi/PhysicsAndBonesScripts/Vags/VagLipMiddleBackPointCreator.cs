using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags
{
	public class VagLipMiddleBackPointCreator : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Configuracion
		{
			public Vector3 localDirectionToCreate = new Vector3(0f, 1f, -0.666f);

			public float distance = 0.0125f;

			public Vector3 localDirectionToBeUp = Vector3.forward;

			public float densityMod = 2f;

			public float driversMod = 2f;

			public float radiusModInitialMod = 0.333f;

			public float radiusModPenMod = 0.333f;

			public float initiaOffsetMod = 1f;

			public float penOffsetMod = 2f;

			public Configuracion()
			{
			}

			public Configuracion(float densityMod, float driversMod)
			{
				this.densityMod = densityMod;
				this.driversMod = driversMod;
			}
		}

		public VagLabia vagLabia;

		public Configuracion configuracion = new Configuracion();

		public VagLabiaPointColliders.Configuracion colliderConfig = new VagLabiaPointColliders.Configuracion();

		public VagLabiaPoint.VagLabiaPointConfiguracion vagLabiaPointConfiguracion = new VagLabiaPoint.VagLabiaPointConfiguracion();

		private VagLabiaPoint m_VagLabiaPoint;

		public VagLabiaPoint vagLabiaPoint => m_VagLabiaPoint;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Transform outLabia = CrearTransParaPoint();
			vagLabiaPointConfiguracion = vagLabiaPointConfiguracion.Clone();
			vagLabiaPointConfiguracion.useMinDistance = false;
			VagLabiaSide.LoadPoint(ref m_VagLabiaPoint, vagLabia, vagLabiaPointConfiguracion, base.transform, outLabia, Side.B, ChainPointStretcherJoint.ConfigTipo.vagLipsBack, colliderConfig, startPoint: false);
			m_VagLabiaPoint.gameObject.layer = base.gameObject.layer;
			m_VagLabiaPoint.densityMod = configuracion.densityMod;
			m_VagLabiaPoint.driversMod = configuracion.driversMod;
			m_VagLabiaPoint.ManualStart();
		}

		private Transform CrearTransParaPoint()
		{
			Vector3 vector = base.transform.TransformDirection(configuracion.localDirectionToCreate.normalized);
			Vector3 position = base.transform.position + vector * configuracion.distance;
			Transform obj = new GameObject(base.name + "_Point").transform;
			obj.parent = base.transform.parent;
			obj.position = position;
			obj.rotation = base.transform.rotation;
			return obj;
		}
	}
}
