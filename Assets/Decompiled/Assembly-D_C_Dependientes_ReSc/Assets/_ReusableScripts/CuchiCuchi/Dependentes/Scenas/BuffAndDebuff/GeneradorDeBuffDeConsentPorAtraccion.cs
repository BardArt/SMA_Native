using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Auras;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff
{
	[RequireComponent(typeof(ConcentToHeroMinimoDeFemale))]
	public class GeneradorDeBuffDeConsentPorAtraccion : CustomMonobehaviour
	{
		private Character m_self;

		private ConcentToHeroMinimoDeFemale m_ConcentToHeroMinimoDeFemale;

		private BuffDeCharacter m_BuffDeCharacter;

		[SerializeReference]
		private DisplayableBuff m_buff;

		[NonSerialized]
		private string m_buffName = "Tvalle.Buff.FavorabilityByAttraction";

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ConcentToHeroMinimoDeFemale = GetComponent<ConcentToHeroMinimoDeFemale>();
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
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_ConcentToHeroMinimoDeFemale.updated += M_ConcentToHeroMinimoDeFemale_updated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_ConcentToHeroMinimoDeFemale.updated -= M_ConcentToHeroMinimoDeFemale_updated;
		}

		private void M_ConcentToHeroMinimoDeFemale_updated()
		{
			if (!m_BuffDeCharacter.isStared || m_ConcentToHeroMinimoDeFemale?.targetCharacter == null)
			{
				return;
			}
			string eventoID = BuffMap.GenerateBuffID(m_buffName, m_ConcentToHeroMinimoDeFemale.targetCharacter.ID_UnicoString);
			if (m_buff == null || !m_BuffDeCharacter.eventos.Contains(eventoID))
			{
				if (m_BuffDeCharacter.eventos.Contains(eventoID))
				{
					m_BuffDeCharacter.eventos.Remove(eventoID);
				}
				m_buff = GenerarBuffDeConsent();
				m_BuffDeCharacter.eventos.AddOrStackUp(m_buff, sortAfter: false, UpdateStartTimeAndEndTime: false);
			}
			if (UpdateArgumento(m_buff.efectoArgumento as BuffOnFavorabilityTowardCharacterValueArg))
			{
				if (m_buff.isRunning)
				{
					m_buff.ForceRemoverEfecto();
				}
				m_buff.ForceApplyEfecto();
			}
		}

		private bool UpdateArgumento(BuffOnFavorabilityTowardCharacterValueArg arg)
		{
			if (arg.add != m_ConcentToHeroMinimoDeFemale.gusto || arg.towardID != m_ConcentToHeroMinimoDeFemale.targetCharacter.ID_UnicoString)
			{
				arg.add = m_ConcentToHeroMinimoDeFemale.gusto;
				arg.towardID = m_ConcentToHeroMinimoDeFemale.targetCharacter.ID_UnicoString;
				return true;
			}
			return false;
		}

		private DisplayableBuff GenerarBuffDeConsent()
		{
			BuffMap map = Singleton<BuffManager>.instance.GetMap(m_buffName);
			if (map == null)
			{
				Debug.LogException(new ArgumentNullException("map", "map null reference."));
			}
			Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
			if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnFavorabilityTowardCharacterValueArg>(efecto.argumentoID, out var instance))
			{
				Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
			}
			UpdateArgumento(instance);
			DisplayableBuff eventoBuff = map.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, m_ConcentToHeroMinimoDeFemale.targetCharacter.ID_UnicoString, instance);
			if (eventoBuff == null)
			{
				Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
			}
			eventoBuff.showSmallMsgOnApplied = true;
			eventoBuff.showSmallMsgOnEnd = false;
			eventoBuff.showSmallMsgOnStart = false;
			return eventoBuff;
		}
	}
}
