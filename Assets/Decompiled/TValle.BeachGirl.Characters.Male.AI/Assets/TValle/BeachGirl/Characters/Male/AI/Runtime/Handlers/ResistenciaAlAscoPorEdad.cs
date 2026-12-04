using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Characters;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Handlers
{
	public class ResistenciaAlAscoPorEdad : CustomMonobehaviour
	{
		private IMaleCharAtributos m_IMaleCharAtributos;

		private CoroutineCapsule m_UpdateAscoResistenciaBuffCoroutine;

		private BuffDeCharacter m_BuffDeCharacter;

		[SerializeReference]
		private DisplayableBuff m_buff;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IMaleCharAtributos = this.GetComponentEnRoot<IMaleCharAtributos>();
			if (m_IMaleCharAtributos == null)
			{
				throw new ArgumentNullException("m_IMaleCharAtributos", "m_IMaleCharAtributos null reference.");
			}
			m_UpdateAscoResistenciaBuffCoroutine = new CoroutineCapsule(UpdateAscoResistenciaBuffRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
			m_BuffDeCharacter = this.GetComponentEnRoot<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				throw new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference.");
			}
		}

		private IEnumerator UpdateAscoResistenciaBuffRutine()
		{
			while (!m_BuffDeCharacter.isStared)
			{
				yield return null;
			}
			WaitForSeconds w = new WaitForSeconds(15f.Random(0.2f));
			while (true)
			{
				yield return w;
				float t = Mathf.Clamp01((100f - m_IMaleCharAtributos.old) / 100f);
				m_buff = AddOrUpdateEvento(Mathf.Lerp(1f, 0.333f, t));
			}
		}

		private DisplayableBuff AddOrUpdateEvento(float gainMod)
		{
			m_BuffDeCharacter.eventos.Remove("Tvalle.Buff.EmotionGainMod");
			BuffMap map = Singleton<BuffManager>.instance.GetMap("Tvalle.Buff.EmotionGainMod");
			if (map == null)
			{
				Debug.LogException(new ArgumentNullException("map", "map null reference."));
			}
			string eventoID = BuffMap.GenerateBuffID(map, "DisgustGainByAge");
			if (!m_BuffDeCharacter.eventos.Contains(eventoID))
			{
				Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
				if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<BuffOnEmocionGainArg>(efecto.argumentoID, out var instance))
				{
					Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
				}
				instance.emo = Emotion.disgust;
				instance.gainMod = gainMod;
				DisplayableBuff eventoBuff = map.GetEventoBuff<DisplayableBuff>(Singleton<TiempoDeJuego>.instance.now, string.Empty, instance, new BuffMap.Duracion
				{
					infinite = true
				});
				if (eventoBuff == null)
				{
					Debug.LogException(new ArgumentNullException("buff", "buff null reference."), this);
				}
				m_BuffDeCharacter.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
				return eventoBuff;
			}
			DisplayableBuff obj = m_BuffDeCharacter.eventos.Get(eventoID) as DisplayableBuff;
			BuffOnEmocionGainArg buffOnEmocionGainArg = (BuffOnEmocionGainArg)obj.efectoArgumento;
			obj.ForceRemoverEfecto();
			buffOnEmocionGainArg.emo = Emotion.disgust;
			buffOnEmocionGainArg.gainMod = gainMod;
			obj.ForceApplyEfecto();
			return obj;
		}
	}
}
