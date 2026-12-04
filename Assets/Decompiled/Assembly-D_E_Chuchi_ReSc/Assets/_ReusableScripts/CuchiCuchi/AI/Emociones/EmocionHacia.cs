using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones
{
	[RequireComponent(typeof(Emocion))]
	public class EmocionHacia : CustomMonobehaviour
	{
		[Serializable]
		public class Hacia
		{
			public string haciaID;

			[SerializeField]
			private ModificableDeFloat m_sumadorDeValor = new ModificableDeFloat(0f);

			[SerializeField]
			private ModificableDeFloat m_multiplicadorDeValor = new ModificableDeFloat(1f);

			[SerializeField]
			private ModificableDeFloat m_minimoLimiteValor = new ModificableDeFloat(float.MinValue);

			[SerializeField]
			private ModificableDeFloat m_maximoLimiteValor = new ModificableDeFloat(float.MaxValue);

			[SerializeField]
			private ModificableDeFloat m_sumadorDeAumento = new ModificableDeFloat(0f);

			[SerializeField]
			private ModificableDeFloat m_multiplicadorDeAumento = new ModificableDeFloat(1f);

			public ModificableDeFloat sumadorDeValor => m_sumadorDeValor;

			public ModificableDeFloat multiplicadorDeValor => m_multiplicadorDeValor;

			public ModificableDeFloat minimoLimiteValor => m_minimoLimiteValor;

			public ModificableDeFloat maximoLimiteValor => m_maximoLimiteValor;

			public ModificableDeFloat sumadorDeAumento => m_sumadorDeAumento;

			public ModificableDeFloat multiplicadorDeAumento => m_multiplicadorDeAumento;
		}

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
		private ModificadorDeFloat m_minimoLimiteValorEmoMod;

		[SerializeField]
		private ModificadorDeFloat m_maximoLimiteValorEmoMod;

		[SerializeField]
		private ModificadorDeFloat m_sumadorDeAumentoEmoMod;

		[SerializeField]
		private ModificadorDeFloat m_multiplicadorDeAumentoEmoMod;

		private Emocion m_Emo;

		private Character m_Character;

		private Dictionary<string, Hacia> m_hacias = new Dictionary<string, Hacia>();

		[SerializeField]
		private List<Hacia> m_haciasDEBUG = new List<Hacia>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Emo = GetComponent<Emocion>();
			m_Character = this.GetComponentEnRoot<Character>();
			m_sumadorDeValorEmoMod = m_Emo.sumadorDeValor.ObtenerModificadorNotNull(this);
			m_multiplicadorDeValorEmoMod = m_Emo.multiplicadorDeValor.ObtenerModificadorNotNull(this);
			m_minimoLimiteValorEmoMod = m_Emo.minimoLimiteValorSumado.ObtenerModificadorNotNull(this);
			m_maximoLimiteValorEmoMod = m_Emo.maximoLimiteValor.ObtenerModificadorNotNull(this);
			m_sumadorDeAumentoEmoMod = m_Emo.sumadorDeAumento.ObtenerModificadorNotNull(this);
			m_multiplicadorDeAumentoEmoMod = m_Emo.multiplicadorDeAumento.ObtenerModificadorNotNull(this);
			m_CoroutineCapsule = new CoroutineCapsule(UpdateEmocionHaciaRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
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
			m_minimoLimiteValorEmoMod?.TryRemoverDeOwner();
			m_maximoLimiteValorEmoMod?.TryRemoverDeOwner();
			m_sumadorDeAumentoEmoMod?.TryRemoverDeOwner();
			m_multiplicadorDeAumentoEmoMod?.TryRemoverDeOwner();
		}

		private IEnumerator UpdateEmocionHaciaRutine()
		{
			WaitForSeconds w = new WaitForSeconds(2f.Random(0.2f));
			while (true)
			{
				yield return w;
				UpdateEmocionHaciaTipo();
				UpdateEmocionHaciaMods();
			}
		}

		public void UpdateEmocionHaciaTipo()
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

		public void UpdateEmocionHaciaMods()
		{
			switch (m_tipo)
			{
			case Tipo.None:
				ResetEmocionMods();
				break;
			case Tipo.ToMainChar:
			{
				Character character2 = ((!Singleton<CurrentMainChar>.IsInScene) ? null : Singleton<CurrentMainChar>.instance.main?.character);
				if (character2 == null || !m_hacias.TryGetValue(character2.ID_UnicoString, out var value2))
				{
					ResetEmocionMods();
				}
				else
				{
					SetMods(value2);
				}
				break;
			}
			case Tipo.ToMainTarget:
			{
				Character character = ((!Singleton<CurrentTargetChar>.IsInScene) ? null : Singleton<CurrentTargetChar>.instance.main?.character);
				if (character == null || !m_hacias.TryGetValue(character.ID_UnicoString, out var value))
				{
					ResetEmocionMods();
				}
				else
				{
					SetMods(value);
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(m_tipo.ToString());
			}
		}

		public Hacia GetHaciaNotNull(string haciaID)
		{
			if (!m_hacias.TryGetValue(haciaID, out var value))
			{
				value = new Hacia();
				value.haciaID = haciaID;
				m_hacias.Add(haciaID, value);
			}
			return value;
		}

		public void ResetEmocionMods()
		{
			m_sumadorDeValorEmoMod.valor.valor = 0f;
			m_multiplicadorDeValorEmoMod.valor.valor = 1f;
			m_minimoLimiteValorEmoMod.valor.valor = float.MinValue;
			m_maximoLimiteValorEmoMod.valor.valor = float.MaxValue;
			m_sumadorDeAumentoEmoMod.valor.valor = 0f;
			m_multiplicadorDeAumentoEmoMod.valor.valor = 1f;
		}

		private void SetMods(Hacia hacia)
		{
			m_sumadorDeValorEmoMod.valor.valor = hacia.sumadorDeValor.AdicinarValorIncluyendo(0f);
			m_multiplicadorDeValorEmoMod.valor.valor = hacia.multiplicadorDeValor.ModificarValor(1f);
			m_minimoLimiteValorEmoMod.valor.valor = hacia.minimoLimiteValor.MaximoValorIncluyendo(float.MinValue);
			m_maximoLimiteValorEmoMod.valor.valor = hacia.maximoLimiteValor.MinimoValorIncluyendo(float.MaxValue);
			m_sumadorDeAumentoEmoMod.valor.valor = hacia.sumadorDeAumento.AdicinarValorIncluyendo(0f);
			m_multiplicadorDeAumentoEmoMod.valor.valor = hacia.multiplicadorDeAumento.ModificarValor(1f);
		}

		public float EstimadoPara(string para)
		{
			float result = 0f;
			if (!m_hacias.TryGetValue(para, out var value))
			{
				return result;
			}
			result = value.sumadorDeValor.AdicinarValorIncluyendo(0f);
			result = value.multiplicadorDeValor.ModificarValor(result);
			return Mathf.Clamp(result, value.minimoLimiteValor.MaximoValorIncluyendo(float.MinValue), value.maximoLimiteValor.MinimoValorIncluyendo(float.MaxValue));
		}
	}
}
