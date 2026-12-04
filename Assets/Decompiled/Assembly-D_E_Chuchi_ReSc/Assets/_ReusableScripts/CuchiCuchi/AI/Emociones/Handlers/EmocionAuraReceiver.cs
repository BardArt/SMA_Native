using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	[RequireComponent(typeof(Emocion))]
	public class EmocionAuraReceiver : CustomMonobehaviour
	{
		public enum Tipo
		{
			None,
			ToMainChar,
			ToMainTarget
		}

		[SerializeField]
		private Tipo m_tipo;

		private CoroutineCapsule m_CoroutineCapsule;

		[SerializeField]
		private ModificadorDeFloat m_sumadorDeValorEmoMod;

		[SerializeField]
		private ModificadorDeFloat m_multiplicadorDeValorEmoMod;

		[SerializeField]
		private ModificadorDeFloat m_sumadorDeAumentoEmoMod;

		[SerializeField]
		private ModificadorDeFloat m_multiplicadorDeAumentoEmoMod;

		private Emocion m_Emo;

		private Character m_Character;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Emo = GetComponent<Emocion>();
			m_Character = this.GetComponentEnRoot<Character>();
			m_sumadorDeValorEmoMod = m_Emo.sumadorDeValor.ObtenerModificadorNotNull(this);
			m_multiplicadorDeValorEmoMod = m_Emo.multiplicadorDeValor.ObtenerModificadorNotNull(this);
			m_sumadorDeAumentoEmoMod = m_Emo.sumadorDeAumento.ObtenerModificadorNotNull(this);
			m_multiplicadorDeAumentoEmoMod = m_Emo.multiplicadorDeAumento.ObtenerModificadorNotNull(this);
			m_CoroutineCapsule = new CoroutineCapsule(UpdateEmocionHaciaRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			Singleton<CurrentMainChar>.instance.changed += CurrentMainCharChanged;
			Singleton<CurrentTargetChar>.instance.changed += CurrentTargetCharChanged;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			ResetEmocionMods();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_sumadorDeValorEmoMod?.TryRemoverDeOwner();
			m_multiplicadorDeValorEmoMod?.TryRemoverDeOwner();
			m_sumadorDeAumentoEmoMod?.TryRemoverDeOwner();
			m_multiplicadorDeAumentoEmoMod?.TryRemoverDeOwner();
		}

		private void CurrentMainCharChanged(MainChar nuevo, MainChar viejo, CurrentMainChar sender)
		{
			UpdateAuraReceiver();
		}

		private void CurrentTargetCharChanged(TargetChar nuevo, TargetChar viejo, CurrentTargetChar sender)
		{
			UpdateAuraReceiver();
		}

		private IEnumerator UpdateEmocionHaciaRutine()
		{
			yield return new WaitForSeconds(5f.Random(0.2f));
			UpdateAuraReceiver();
			WaitForSeconds w2 = new WaitForSeconds(60f.Random(0.2f));
			while (true)
			{
				yield return w2;
				UpdateAuraReceiver();
			}
		}

		public void UpdateAuraReceiver()
		{
			UpdateEmocionAuraFromTipo();
			UpdateEmocionAuraMods();
		}

		public void UpdateEmocionAuraFromTipo()
		{
			if (((!Singleton<CurrentMainChar>.IsInScene) ? null : Singleton<CurrentMainChar>.instance.main?.character) != m_Character)
			{
				m_tipo = Tipo.ToMainChar;
			}
			else
			{
				m_tipo = Tipo.ToMainTarget;
			}
		}

		public void UpdateEmocionAuraMods()
		{
			switch (m_tipo)
			{
			case Tipo.None:
				ResetEmocionMods();
				break;
			case Tipo.ToMainChar:
			{
				EmocionAuraProducer.Aura aura2 = ((((!Singleton<CurrentMainChar>.IsInScene) ? null : Singleton<CurrentMainChar>.instance.main?.character)?.GetComponentEnRoot<EmocionesHumanasBase>())?.GetComponentNotNull<EmocionAuraProducer>())?.GetAura(m_Emo.reaccion);
				if (aura2 == null)
				{
					ResetEmocionMods();
				}
				else
				{
					SetMods(aura2);
				}
				break;
			}
			case Tipo.ToMainTarget:
			{
				EmocionAuraProducer.Aura aura = ((((!Singleton<CurrentTargetChar>.IsInScene) ? null : Singleton<CurrentTargetChar>.instance.main?.character)?.GetComponentEnRoot<EmocionesHumanasBase>())?.GetComponentNotNull<EmocionAuraProducer>())?.GetAura(m_Emo.reaccion);
				if (aura == null)
				{
					ResetEmocionMods();
				}
				else
				{
					SetMods(aura);
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(m_tipo.ToString());
			}
		}

		private void SetMods(EmocionAuraProducer.Aura aura)
		{
			m_sumadorDeValorEmoMod.valor.valor = aura.sumadorDeValor.AdicinarValorIncluyendo(0f);
			m_multiplicadorDeValorEmoMod.valor.valor = aura.multiplicadorDeValor.ModificarValor(1f);
			m_sumadorDeAumentoEmoMod.valor.valor = aura.sumadorDeAumento.AdicinarValorIncluyendo(0f);
			m_multiplicadorDeAumentoEmoMod.valor.valor = aura.multiplicadorDeAumento.ModificarValor(1f);
		}

		public void ResetEmocionMods()
		{
			m_sumadorDeValorEmoMod.valor.valor = 0f;
			m_multiplicadorDeValorEmoMod.valor.valor = 1f;
			m_sumadorDeAumentoEmoMod.valor.valor = 0f;
			m_multiplicadorDeAumentoEmoMod.valor.valor = 1f;
		}
	}
}
