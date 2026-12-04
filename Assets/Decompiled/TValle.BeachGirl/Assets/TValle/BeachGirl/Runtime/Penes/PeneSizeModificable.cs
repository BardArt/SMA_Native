using System.Collections;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Penes
{
	[RequireComponent(typeof(IPeneCresiente))]
	public class PeneSizeModificable : CustomMonobehaviour
	{
		public float size = 1f;

		public float anchoMod = 1f;

		[SerializeField]
		private ModificableDeFloat m_sizeModificable = new ModificableDeFloat(1f);

		[SerializeField]
		private ModificableDeFloat m_anchoModModificable = new ModificableDeFloat(1f);

		private CoroutineCapsule m_checker;

		private IPeneCresiente m_IPene;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastSize = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_lastAncho = 1f;

		public ModificableDeFloat sizeModificable => m_sizeModificable;

		public ModificableDeFloat anchoModModificable => m_anchoModModificable;

		public float lastSize => m_lastSize;

		public float lastAncho => m_lastSize;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IPene = GetComponent<IPeneCresiente>();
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
				m_lastSize = m_sizeModificable.ModificarValor(size);
				m_lastAncho = m_lastSize * m_anchoModModificable.ModificarValor(anchoMod);
				m_IPene.largo = m_lastSize;
				m_IPene.ancho = m_lastAncho;
				yield return w;
			}
		}
	}
}
