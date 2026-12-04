using System;
using System.Collections;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa
{
	public class CamillaGotosPositionsToClientBodyParts : CustomMonobehaviour
	{
		[Serializable]
		public class GOTOData
		{
			public Transform goTo;

			public Vector3 localPositionFromPosePivot;

			public float distanceToGroundPlane;

			public float distanceToSidePlane;

			public void Init(CamillaGotosPositionsToClientBodyParts owner, Transform GOTO)
			{
				if (GOTO == null)
				{
					throw new ArgumentNullException("GOTO", "GOTO null reference.");
				}
				goTo = GOTO;
				localPositionFromPosePivot = owner.posePivot.InverseTransformPoint(goTo.position);
				distanceToGroundPlane = Vector3.Distance(goTo.position, Math3d.ProjectPointOnPlane(owner.groundPlane.forward, owner.groundPlane.position, goTo.position));
				distanceToSidePlane = Vector3.Distance(goTo.position, Math3d.ProjectPointOnPlane(owner.sidePlane.forward, owner.sidePlane.position, goTo.position));
			}

			public void Update(CamillaGotosPositionsToClientBodyParts owner)
			{
				Vector3 point = owner.posePivot.TransformPoint(localPositionFromPosePivot);
				point = Math3d.ProjectPointOnPlane(owner.groundPlane.forward, owner.groundPlane.position, point) + owner.groundPlane.forward.SetMagnitud(distanceToGroundPlane);
				point = Math3d.ProjectPointOnPlane(owner.sidePlane.forward, owner.sidePlane.position, point) + owner.sidePlane.forward.SetMagnitud(distanceToSidePlane);
				goTo.position = point;
			}
		}

		public Transform groundPlane;

		public Transform sidePlane;

		public Transform posePivot;

		[Header("Gotos")]
		public Transform calfGOTO;

		public Transform legGOTO;

		public Transform groinGOTO;

		public Transform abdomenGOTO;

		public Transform chestGOTO;

		public Transform shulderGOTO;

		public Transform handJobGOTO;

		private CoroutineCapsule m_corutina;

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_calf = new GOTOData();

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_leg = new GOTOData();

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_groin = new GOTOData();

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_abdomen = new GOTOData();

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_chest = new GOTOData();

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_shoulder = new GOTOData();

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_handJob = new GOTOData();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_calf.Init(this, calfGOTO);
			m_leg.Init(this, legGOTO);
			m_groin.Init(this, groinGOTO);
			m_abdomen.Init(this, abdomenGOTO);
			m_chest.Init(this, chestGOTO);
			m_shoulder.Init(this, shulderGOTO);
			m_handJob.Init(this, handJobGOTO);
			m_corutina = new CoroutineCapsule(UpdateGOTOsRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		private IEnumerator UpdateGOTOsRutine()
		{
			WaitForSeconds w = new WaitForSeconds(0.666f.Random(0.2f));
			while (true)
			{
				yield return w;
				UpdateGOTOs();
			}
		}

		public void UpdateGOTOs()
		{
			m_calf.Update(this);
			m_leg.Update(this);
			m_groin.Update(this);
			m_abdomen.Update(this);
			m_chest.Update(this);
			m_shoulder.Update(this);
			m_handJob.Update(this);
		}
	}
}
