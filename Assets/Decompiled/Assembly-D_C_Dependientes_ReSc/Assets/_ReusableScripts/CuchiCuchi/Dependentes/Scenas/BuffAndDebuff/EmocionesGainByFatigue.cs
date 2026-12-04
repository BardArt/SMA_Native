using System;
using System.Collections;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff
{
	public class EmocionesGainByFatigue : CustomMonobehaviour
	{
		private const string buffName = "Tvalle.Buff.EmotionGainModByFatigue";

		private Character m_self;

		private BuffDeCharacter m_BuffDeCharacter;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_self = this.GetComponentEnRoot<Character>();
			if (m_self == null)
			{
				throw new ArgumentNullException("m_self", "m_self null reference.");
			}
			m_BuffDeCharacter = m_self.GetComponentEnRoot<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_self.isMemoryLoaded)
			{
				yield return null;
			}
			while (!m_BuffDeCharacter.isStared)
			{
				yield return null;
			}
			float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, m_self.ID_UnicoString, 2f);
			Emotion[] femaleEmotions = EmotionExt.femaleEmotions;
			for (int i = 0; i < femaleEmotions.Length; i++)
			{
				Emotion emo = femaleEmotions[i];
				bool num = emo.IsGood();
				BuffAndDebuffGeneratorHelper.GenerarBuffMap<BuffOnEmocionGainArg>("Tvalle.Buff.EmotionGainModByFatigue", out var map, out var painArgument);
				painArgument.emo = emo;
				painArgument.gainMod = Mathf.Lerp(1f, 3f, applyableFatigueMod);
				if (num)
				{
					painArgument.gainMod = 1f / painArgument.gainMod;
				}
				BuffAndDebuffGeneratorHelper.AddNoStackBuff(m_BuffDeCharacter, map, emo.ToString() + "GainByFatigue", painArgument, new BuffMap.Duracion
				{
					hours = 3
				});
			}
		}

		public void ReApply()
		{
			if (!base.isStared)
			{
				return;
			}
			MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, m_self.ID_UnicoString, 2f);
			Emotion[] femaleEmotions = EmotionExt.femaleEmotions;
			for (int i = 0; i < femaleEmotions.Length; i++)
			{
				Emotion emotion = femaleEmotions[i];
				string eventoID = BuffMap.GenerateIdSegundaria("Tvalle.Buff.EmotionGainModByFatigue", emotion.ToString() + "GainByFatigue");
				if (!m_BuffDeCharacter.eventos.Contains(eventoID))
				{
					break;
				}
				BuffEvento buffEvento = m_BuffDeCharacter.eventos.Get(eventoID);
				buffEvento.ForceRemoverEfecto();
				buffEvento.ForceApplyEfecto();
			}
		}
	}
}
