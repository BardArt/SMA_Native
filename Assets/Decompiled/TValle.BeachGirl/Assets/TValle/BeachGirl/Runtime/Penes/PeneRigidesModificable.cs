using System.Collections;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Penes
{
	public class PeneRigidesModificable : CustomMonobehaviour
	{
		public float massMod = 1f;

		public PeneSizeModificable peneSizeModificable;

		[SerializeField]
		private ModificableDeFloat m_modificable = new ModificableDeFloat(1f);

		private CoroutineCapsule m_checker;

		private IPeneRigido m_IPene;

		public ModificableDeFloat modificable => m_modificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IPene = GetComponent<IPeneRigido>();
			m_checker = new CoroutineCapsule(CheckRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		private IEnumerator CheckRutine()
		{
			yield return new WaitForSeconds(Random.value);
			WaitForSeconds w = new WaitForSeconds(1f);
			while (true)
			{
				float num = Mathf.Lerp(peneSizeModificable.lastSize * 1.3333334f, 1f, 0.5f);
				m_IPene.rigidez = m_modificable.ModificarValor(massMod * num);
				yield return w;
			}
		}
	}
}
