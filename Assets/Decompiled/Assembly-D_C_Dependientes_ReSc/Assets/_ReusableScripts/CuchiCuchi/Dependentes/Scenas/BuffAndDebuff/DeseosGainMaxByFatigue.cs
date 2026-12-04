using System;
using System.Collections;
using System.Linq;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff
{
	public class DeseosGainMaxByFatigue : CustomMonobehaviour
	{
		private const string buffName = "Tvalle.Buff.DesiresGainMaxModByFatigue";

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
			float applyableFatigueMod = MemoriaDeNpc.GetApplyableFatigueMod(GlobalSingletonV2<MemoriaJson>.instance, m_self.ID_UnicoString, 1f);
			foreach (Desires item in typeof(Desires).GetEnumValoresLimpiosObject().Cast<Desires>())
			{
				BuffAndDebuffGeneratorHelper.GenerarBuffMap<BuffOnDeseoGainAndMaxValueArg>("Tvalle.Buff.DesiresGainMaxModByFatigue", out var map, out var painArgument);
				painArgument.des = item;
				painArgument.mod = Mathf.Lerp(1f, 0.2f, applyableFatigueMod);
				BuffAndDebuffGeneratorHelper.AddNoStackBuff(m_BuffDeCharacter, map, item.ToString() + "GainMaxByFatigue", painArgument, new BuffMap.Duracion
				{
					hours = 3
				});
			}
		}
	}
}
