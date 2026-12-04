using System.Collections;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient
{
	[RequireComponent(typeof(IGrabableProp))]
	public class HerramientasVuelveASuSlot : CustomMonobehaviour
	{
		private IGrabableProp m_prop;

		private Transform m_slot;

		private CoroutineCapsule m_checkEstado;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_checkEstado = new CoroutineCapsule(CheckEstadoRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			m_prop = GetComponent<IGrabableProp>();
		}

		public void SetSlot(Transform slot)
		{
			m_slot = slot;
		}

		private IEnumerator CheckEstadoRutine()
		{
			WaitForSeconds w = new WaitForSeconds(3f);
			while (true)
			{
				yield return w;
				if (m_prop.estado == GrabbablePropEstado.NotGrabbed)
				{
					yield return SendToSlotRutine();
				}
			}
		}

		private IEnumerator SendToSlotRutine()
		{
			Transform rootNotGrabed = m_prop.notGrabedPhysics.transform;
			if (!(Vector3.Distance(rootNotGrabed.position, m_slot.position) > 0.35f))
			{
				yield break;
			}
			Rigidbody rb = m_prop.notGrabedPhysics.GetComponent<Rigidbody>();
			while (!MathfExtension.AlmostEqual(rootNotGrabed.position, m_slot.position) || !MathfExtension.AlmostEqual(rootNotGrabed.rotation, m_slot.rotation))
			{
				rb.detectCollisions = false;
				rb.useGravity = false;
				if (m_prop.estado != GrabbablePropEstado.NotGrabbed)
				{
					if (!rb.detectCollisions)
					{
						rb.detectCollisions = true;
					}
					rb.useGravity = true;
					yield break;
				}
				rootNotGrabed.position = Vector3.Lerp(rootNotGrabed.position, m_slot.position, Time.deltaTime * 5f);
				rootNotGrabed.rotation = Quaternion.Slerp(rootNotGrabed.rotation, m_slot.rotation, Time.deltaTime * 5f);
				yield return null;
			}
			if (!rb.detectCollisions)
			{
				rb.detectCollisions = true;
			}
			rb.useGravity = true;
		}
	}
}
