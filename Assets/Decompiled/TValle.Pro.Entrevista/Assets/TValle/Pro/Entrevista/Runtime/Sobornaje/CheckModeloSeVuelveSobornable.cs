using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Sobornaje
{
	[Obsolete("el jugador ahora intenta pagarle a la modelo, pero es solo una artima;a para ver si se deja comprar", true)]
	public class CheckModeloSeVuelveSobornable : CustomMonobehaviour
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversation;

		private Character m_modelo;

		private CoroutineCapsule m_Coroutine;

		private Personalidad m_Personalidad;

		private Deseos m_Deseos;

		private MemoriaDeCharacterGeneralPermanente m_memPermanente;

		private MemoriaDeCharacterGeneralTemporal m_memTemp;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_minDeseo = 0.2f;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_maxDeseo = 1f;

		[SerializeField]
		private bool m_forzar;

		protected override void AwakeUnityEvent()
		{
			m_forzar = false;
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_modelo = this.GetComponentEnRoot<Character>();
			if (m_modelo == null)
			{
				throw new ArgumentNullException("m_modelo", "m_modelo null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_Deseos = this.GetComponentEnRoot<Deseos>();
			if (m_Deseos == null)
			{
				throw new ArgumentNullException("m_Deseos", "m_Deseos null reference.");
			}
			m_memPermanente = this.GetComponentEnRoot<MemoriaDeCharacterGeneralPermanente>();
			if (m_memPermanente == null)
			{
				throw new ArgumentNullException("m_memPermanente", "m_memPermanente null reference.");
			}
			m_memTemp = this.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
			if (m_memTemp == null)
			{
				throw new ArgumentNullException("m_memTemp", "m_memTemp null reference.");
			}
			while (!m_modelo.loaded)
			{
				yield return null;
			}
		}

		private IEnumerator CheckSobornableRutine()
		{
			yield return null;
		}
	}
}
