using System;
using System.Collections;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa
{
	public class CamillaBigGotosPositionsToClientBody : CustomMonobehaviour
	{
		[Serializable]
		public class GOTOData
		{
			public CamillaBigGotosPositionsToClientBody owner;

			public Transform goTo;

			public Vector3 localPositionFromClosedLegsInterPivot;

			public Vector3 localPositionFromOpenedLegsInterPivot;

			public void Init(CamillaBigGotosPositionsToClientBody Owner, Transform GOTO)
			{
				if (GOTO == null)
				{
					throw new ArgumentNullException("GOTO", "GOTO null reference.");
				}
				owner = Owner;
				goTo = GOTO;
				localPositionFromClosedLegsInterPivot = Owner.closedLegsInter.interactionRootBone.InverseTransformPoint(goTo.position);
				localPositionFromOpenedLegsInterPivot = Owner.openLegsInter.interactionRootBone.InverseTransformPoint(goTo.position);
			}

			public void Update()
			{
				if (owner.closedLegsInter.ejecutandose)
				{
					Vector3 vector = owner.closedLegsInter.interactionRootBone.TransformPoint(localPositionFromClosedLegsInterPivot);
					Math3d.ProjectPointOnPlane(owner.plane.forward, owner.plane.position, vector);
					goTo.position = vector;
				}
				if (owner.openLegsInter.ejecutandose)
				{
					Vector3 vector2 = owner.openLegsInter.interactionRootBone.TransformPoint(localPositionFromOpenedLegsInterPivot);
					Math3d.ProjectPointOnPlane(owner.plane.forward, owner.plane.position, vector2);
					goTo.position = vector2;
				}
			}
		}

		public Transform plane;

		public InteraccionMalePrimariaBase closedLegsInter;

		public InteraccionMalePrimariaBase openLegsInter;

		[Header("Gotos")]
		public Transform onTopGOTO;

		public Transform onTopInvGOTO;

		public Transform onTopOralGOTO;

		private CoroutineCapsule m_corutina;

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_onTop = new GOTOData();

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_onTopInv = new GOTOData();

		[SerializeField]
		[ReadOnlyUI]
		private GOTOData m_onTopOral = new GOTOData();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_onTop.Init(this, onTopGOTO);
			m_onTopInv.Init(this, onTopInvGOTO);
			m_onTopOral.Init(this, onTopOralGOTO);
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
			m_onTop.Update();
			m_onTopInv.Update();
			m_onTopOral.Update();
		}
	}
}
