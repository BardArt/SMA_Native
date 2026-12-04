using System.Collections;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class TemperaturaCorporal : CustomMonobehaviour
	{
		public const float min = 36.5f;

		public const float max = 37.5f;

		public const float maxTemp = 39.45f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentTemp;

		[SerializeField]
		[ReadOnlyUI]
		private float m_defaultTemp;

		[SerializeField]
		private float m_fiebreW;

		[SerializeField]
		private ModificableDeFloat m_fiebreWeightModificable = new ModificableDeFloat(0f);

		private CoroutineCapsule m_coroutineUpdate;

		public float currentTemp => m_currentTemp;

		public ModificableDeFloat fiebreWeightModificable => m_fiebreWeightModificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Generate();
			m_defaultTemp = m_currentTemp;
			m_coroutineUpdate = new CoroutineCapsule(UpdateRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		private void Generate()
		{
			m_currentTemp = Random.Range(36.5f, 37.5f);
		}

		private IEnumerator UpdateRutine()
		{
			new WaitForSeconds(1f.Random(0.1f));
			while (true)
			{
				yield return null;
				float t = m_fiebreWeightModificable.AdicinarValorIncluyendo(m_fiebreW);
				m_currentTemp = Mathf.Lerp(m_defaultTemp, 39.45f, t);
			}
		}
	}
}
