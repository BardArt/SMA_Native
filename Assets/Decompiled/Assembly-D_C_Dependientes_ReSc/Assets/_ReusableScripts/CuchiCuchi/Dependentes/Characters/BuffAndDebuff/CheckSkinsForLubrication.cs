using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi.Particulas.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.BuffAndDebuff
{
	public class CheckSkinsForLubrication : AplicableBehaviour
	{
		private FemaleSkins m_FemaleSkins;

		private BuffDeCharacter m_BuffDeCharacter;

		private SkinSensibleASemen[] m_skins;

		private Dictionary<int, float> m_lubricationDePartesW = new Dictionary<int, float>();

		private CoroutineCapsule m_updateCoroutine;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_BuffDeCharacter = this.GetComponentEnRoot<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				Debug.LogException(new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference."), this);
			}
			m_FemaleSkins = this.GetComponentEnRoot<FemaleSkins>();
			if (m_FemaleSkins == null)
			{
				throw new ArgumentNullException("m_FemaleSkins", "m_FemaleSkins null reference.");
			}
			if (m_FemaleSkins.isStared)
			{
				throw new InvalidOperationException();
			}
			SetManualStart();
			m_FemaleSkins.stared += M_FemaleSkins_stared;
			m_updateCoroutine = new CoroutineCapsule(UpdateRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		private void M_FemaleSkins_stared(object sender)
		{
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_FemaleSkins.enableHitSkins)
			{
				m_skins = m_FemaleSkins.hitSkins.hitSkins.Select((HitSkinBasica x) => x.GetComponent<SkinSensibleASemen>()).Distinct().ToArray();
				for (int num = 0; num < m_skins.Length; num++)
				{
					m_skins[num].onContactoRegistrado += CheckSkinsForLubrication_onContactoRegistrado;
				}
			}
		}

		private void CheckSkinsForLubrication_onContactoRegistrado(SemenHit obj)
		{
			if (obj.tipo == TipoDeSemen.lubricante)
			{
				CheckGroup(ParteDelCuerpoHumanoHelper.partesDeTrozoDelanteroSet, ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero, obj.parteImpactada, m_lubricationDePartesW);
				CheckGroup(ParteDelCuerpoHumanoHelper.partesDeInteraccionSenosSet, ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos, obj.parteImpactada, m_lubricationDePartesW);
				CheckGroup(ParteDelCuerpoHumanoHelper.partesDeInteraccionAnalSet, ParteDelCuerpoHumanoHelper.partesDeInteraccionAnal, obj.parteImpactada, m_lubricationDePartesW);
				CheckGroup(ParteDelCuerpoHumanoHelper.partesDeInteraccionVaginalSet, ParteDelCuerpoHumanoHelper.partesDeInteraccionVaginal, obj.parteImpactada, m_lubricationDePartesW);
			}
			static void CheckGroup(IReadOnlyCollection<int> set, IReadOnlyList<ParteDelCuerpoHumano> list, ParteDelCuerpoHumano impactada, Dictionary<int, float> result)
			{
				if (set.Contains((int)impactada))
				{
					for (int i = 0; i < list.Count; i++)
					{
						ParteDelCuerpoHumano key = list[i];
						if (!result.TryGetValue((int)key, out var value))
						{
							value = 0f;
							result.Add((int)key, value);
						}
						value += 0.333f;
						value = (result[(int)key] = Mathf.Clamp01(value));
					}
				}
			}
		}

		private IEnumerator UpdateRutine()
		{
			if (!base.isStared)
			{
				yield return null;
			}
			WaitForSeconds w = new WaitForSeconds(2f.Random(0.1f));
			while (true)
			{
				yield return w;
				if (!m_FemaleSkins.enableHitSkins)
				{
					continue;
				}
				Dictionary<int, float> dictionary = new Dictionary<int, float>(m_lubricationDePartesW);
				foreach (KeyValuePair<int, float> item in dictionary)
				{
					SensitiveBodyPart part = ((ParteDelCuerpoHumano)item.Key).GetPart();
					UpdateLubricacion(item.Value, m_BuffDeCharacter, part, this);
					yield return null;
				}
			}
		}

		private static void UpdateLubricacion(float w, BuffDeCharacter m_BuffDeCharacter, SensitiveBodyPart parte, CheckSkinsForLubrication context)
		{
			bool disableMsg = !parte.CanBePenetrated();
			float lubricationW = Mathf.Clamp01(w);
			bool forceShowMsg = false;
			if (lubricationW <= 0f)
			{
				BuffAndDebuffGeneratorHelper.RemoveBuffImmediately(m_BuffDeCharacter, "Tvalle.Buff.NoNaturalLubricationInPart", context, parte.ToString());
			}
			else
			{
				BuffAndDebuffGeneratorHelper.AddOrUpdateBuff<DisplayableBuff, BuffOnPartePorLubricacionArg>(m_BuffDeCharacter, "Tvalle.Buff.NoNaturalLubricationInPart", context, UpdateArgumentDataHandler, UpdateBuffConfigHandler, parte.ToString());
			}
			void UpdateArgumentDataHandler(BuffOnPartePorLubricacionArg argument, bool justInstantiated)
			{
				forceShowMsg = !justInstantiated && lubricationW > argument.weight && lubricationW >= 1f;
				forceShowMsg |= !justInstantiated && Mathf.Abs(lubricationW - argument.weight) > 0.01f;
				if (disableMsg)
				{
					forceShowMsg = false;
				}
				argument.parte = parte;
				argument.weight = lubricationW;
				argument.pleasureReductionWeight = 0.9f;
			}
			void UpdateBuffConfigHandler(DisplayableBuff buff, bool justInstantiated)
			{
				if (forceShowMsg)
				{
					if (!justInstantiated)
					{
						buff.ShowBuffAppliedMsg();
					}
					buff.showSmallMsgOnApplied = false;
					buff.msgDuration = 2f;
				}
				else if (!disableMsg && justInstantiated && lubricationW >= 1f)
				{
					buff.showSmallMsgOnApplied = true;
					buff.msgDuration = 2f;
				}
			}
		}
	}
}
