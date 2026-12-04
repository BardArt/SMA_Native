using System;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen;
using Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Semen.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.BuffAndDebuff
{
	public sealed class CheckHolesForLubrication : AplicableBehaviour
	{
		private FemaleSkins m_FemaleSkins;

		private SemenParaAnus m_SemenParaAnus;

		private SemenParaVag m_SemenParaVag;

		private BuffDeCharacter m_BuffDeCharacter;

		private CoolDown m_updateCoolDown = new CoolDown();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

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
		}

		private void M_FemaleSkins_stared(object sender)
		{
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_SemenParaAnus = this.GetComponentEnRoot<SemenParaAnus>();
			m_SemenParaVag = this.GetComponentEnRoot<SemenParaVag>();
			if (m_SemenParaVag == null)
			{
				throw new ArgumentNullException("m_SemenParaVag", "m_SemenParaVag null reference.");
			}
			if (m_SemenParaAnus == null)
			{
				throw new ArgumentNullException("m_SemenParaAnus", "m_SemenParaAnus null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			if (!m_updateCoolDown.isOn)
			{
				m_updateCoolDown.ApplyNext(2f.Random(0.5f));
				UpdateLubricacion(m_SemenParaVag, m_BuffDeCharacter, SensitiveBodyPart.vag, this);
				UpdateLubricacion(m_SemenParaVag, m_BuffDeCharacter, SensitiveBodyPart.vagWalls, this);
				UpdateLubricacion(m_SemenParaVag, m_BuffDeCharacter, SensitiveBodyPart.vagBottom, this);
				UpdateLubricacion(m_SemenParaAnus, m_BuffDeCharacter, SensitiveBodyPart.anus, this);
				UpdateLubricacion(m_SemenParaAnus, m_BuffDeCharacter, SensitiveBodyPart.anusWalls, this);
				UpdateLubricacion(m_SemenParaAnus, m_BuffDeCharacter, SensitiveBodyPart.anusBottom, this);
			}
		}

		private static void UpdateLubricacion(SemenParaHole semenInHole, BuffDeCharacter m_BuffDeCharacter, SensitiveBodyPart hole, CheckHolesForLubrication context)
		{
			semenInHole.MililitrosAcumulados(TipoDeSemen.lubricante, out var _, out var weight);
			float lubeForPeasureReductionW = Mathf.Clamp01(weight);
			float lubricationW = Mathf.Clamp01(weight);
			bool forceShowMsg = false;
			if (lubricationW <= 0f)
			{
				BuffAndDebuffGeneratorHelper.RemoveBuffImmediately(m_BuffDeCharacter, "Tvalle.Buff.NoNaturalLubricationInPart", context, hole.ToString() + ".Hole");
			}
			else
			{
				BuffAndDebuffGeneratorHelper.AddOrUpdateBuff<DisplayableBuff, BuffOnPartePorLubricacionArg>(m_BuffDeCharacter, "Tvalle.Buff.NoNaturalLubricationInPart", context, UpdateArgumentDataHandler, UpdateBuffConfigHandler, hole.ToString() + ".Hole");
			}
			void UpdateArgumentDataHandler(BuffOnPartePorLubricacionArg argument, bool justInstantiated)
			{
				forceShowMsg = !justInstantiated && lubricationW > argument.weight && lubricationW >= 1f;
				forceShowMsg |= !justInstantiated && Mathf.Abs(lubricationW - argument.weight) > 0.01f;
				argument.parte = hole;
				argument.weight = lubricationW;
				argument.pleasureReductionWeight = lubeForPeasureReductionW;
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
				else if (justInstantiated && lubricationW >= 1f)
				{
					buff.showSmallMsgOnApplied = true;
					buff.msgDuration = 2f;
				}
			}
		}
	}
}
