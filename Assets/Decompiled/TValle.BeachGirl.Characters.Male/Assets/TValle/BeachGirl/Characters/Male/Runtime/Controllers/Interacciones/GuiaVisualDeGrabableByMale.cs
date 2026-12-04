using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands.GrabingScripts;
using Assets._ReusableScripts.CuchiCuchi.Interactables;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers.Interacciones
{
	public sealed class GuiaVisualDeGrabableByMale : GuiaVisualInteractable
	{
		[ConstraintType(typeof(IGrabPose), true)]
		[SerializeField]
		private UnityEngine.Object m_grabPose;

		[ReadOnlyUI]
		[SerializeField]
		private HandMaleGrabPenisHandler m_handler;

		protected override float recorridoWeigthToInteract => 0.95f;

		protected override float agarradoWeigthToInteract => 0.35f;

		protected override bool agarrarObjetoPhysicoToInteract => true;

		public override bool interactable
		{
			get
			{
				if (grabPose != null)
				{
					return !grabPose.isGrabing;
				}
				return false;
			}
		}

		public IGrabPose grabPose
		{
			get
			{
				return m_grabPose as IGrabPose;
			}
			private set
			{
				m_grabPose = value as UnityEngine.Object;
			}
		}

		protected override bool interactuarDespuesDeSoltar => false;

		public void Init(IGrabPose pose, HandMaleGrabPenisHandler handler, Renderer guiaVisualPrefab, Config Config, ModificadorDeBool drawGuiaVisualOnTop, params Transform[] ExtraPuntos)
		{
			if (pose == null)
			{
				throw new ArgumentNullException("pose", "pose null reference.");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler", "handler null reference.");
			}
			grabPose = pose;
			m_handler = handler;
			Init(guiaVisualPrefab, Config, drawGuiaVisualOnTop, -Vector3.forward * Config.guiaRadius * 0.5f, ExtraPuntos);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		public override void UpdateInteraction()
		{
		}

		protected override void ClearAgarrando()
		{
			base.ClearAgarrando();
			m_handler.Stop();
		}

		protected override IEnumerator EfectuarInteraccion(AgarranteObjeto agarrante)
		{
			ClearAgarrando();
			m_handler.Grab(grabPose);
			yield break;
		}
	}
}
