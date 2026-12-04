using System.Collections;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class CamaraAtable : CustomMonobehaviour, IPertenecibleDeCharacter
	{
		[ReadOnlyUI]
		[SerializeField]
		private Character m_owner;

		[SerializeField]
		private Rigidbody m_collisionDetection;

		private float m_defScale;

		private CoroutineCapsule m_checker;

		public ICharacter inmediateOwner => m_owner;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_checker = new CoroutineCapsule(CheckRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_defScale = m_collisionDetection?.transform.localScale.Escala() ?? 1f;
		}

		public Camera GetCamara()
		{
			return GetComponentInChildren<Camera>();
		}

		public void OnAtada(Character character)
		{
			if (!base.isStared)
			{
				ManualStart();
			}
			if (character == null)
			{
				OnDesatada();
				return;
			}
			m_owner = character;
			UpdateColisionDetectionScale();
		}

		public void OnDesatada()
		{
			if (!base.isStared)
			{
				ManualStart();
			}
			m_owner = null;
			UpdateColisionDetectionScale();
		}

		private IEnumerator CheckRutine()
		{
			WaitForSeconds w = new WaitForSeconds(2f.Random(0.2f));
			yield return w;
			while (!base.isStared)
			{
				yield return w;
			}
			while (true)
			{
				UpdateColisionDetectionScale();
				yield return w;
			}
		}

		private void UpdateColisionDetectionScale()
		{
			if (m_collisionDetection != null)
			{
				if (m_owner != null)
				{
					m_collisionDetection.transform.localScale = Vector3.Lerp(Vector3.one * m_defScale, Vector3.one * m_defScale * m_owner.escala, 0.75f);
				}
				else
				{
					m_collisionDetection.transform.localScale = Vector3.one * m_defScale;
				}
			}
		}
	}
}
