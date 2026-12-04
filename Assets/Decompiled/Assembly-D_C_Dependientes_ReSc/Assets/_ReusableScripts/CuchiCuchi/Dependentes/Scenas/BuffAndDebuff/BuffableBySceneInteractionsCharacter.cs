using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff
{
	public class BuffableBySceneInteractionsCharacter : CustomMonobehaviour, IBuffableBySceneInteractionsCharacter
	{
		[Serializable]
		public class AplicadorParaHoles : Aplicador
		{
			[SerializeField]
			[ReadOnlyUI]
			private BocaSexController m_boca;

			[SerializeField]
			[ReadOnlyUI]
			private VagController m_vag;

			[SerializeField]
			[ReadOnlyUI]
			private AnusController m_anus;

			public override bool isValid
			{
				get
				{
					if (m_boca != null && m_vag != null)
					{
						return m_anus != null;
					}
					return false;
				}
			}

			protected override IEnumerator OnInit()
			{
				m_boca = m_owner.m_character.GetComponentInChildren<BocaSexController>();
				m_vag = m_owner.m_character.GetComponentInChildren<VagController>();
				m_anus = m_owner.m_character.GetComponentInChildren<AnusController>();
				yield break;
			}

			public override void Apply(SceneCharacterFromToBuffAndDebuff buffAndDebuff)
			{
				GenericApply(buffAndDebuff.BuffOnHoleWearingMotion, "Tvalle.Buff.HoleWearingMotion");
				GenericApply(buffAndDebuff.BuffOnHoleWearingBottom, "Tvalle.Buff.HoleWearingBottom");
				GenericApply(buffAndDebuff.BuffOnHoleWearingWalls, "Tvalle.Buff.HoleWearingWalls");
			}
		}

		[Serializable]
		public class AplicadorParaFemaleAI : Aplicador
		{
			[SerializeField]
			[ReadOnlyUI]
			private Personalidad m_Per;

			[SerializeField]
			[ReadOnlyUI]
			private Deseos m_deseos;

			[SerializeField]
			[ReadOnlyUI]
			private ConsentNecesario m_ConsentNecesario;

			[SerializeField]
			[ReadOnlyUI]
			private EmocionesFemeninasBase m_EmocionesFemeninasBase;

			public override bool isValid
			{
				get
				{
					if (m_Per != null && m_deseos != null && m_ConsentNecesario != null)
					{
						return m_EmocionesFemeninasBase != null;
					}
					return false;
				}
			}

			protected override IEnumerator OnInit()
			{
				m_Per = m_owner.m_character.GetComponentInChildren<Personalidad>();
				m_deseos = m_owner.m_character.GetComponentInChildren<Deseos>();
				m_ConsentNecesario = m_owner.m_character.GetComponentInChildren<ConsentNecesario>();
				m_EmocionesFemeninasBase = m_owner.m_character.GetComponentInChildren<EmocionesFemeninasBase>();
				yield break;
			}

			public override void Apply(SceneCharacterFromToBuffAndDebuff buffAndDebuff)
			{
				GenericApply(buffAndDebuff.BuffOnPersonalityTrait, "Tvalle.Buff.PersonalityTrait");
				GenericApply(buffAndDebuff.BuffOnDesires, "Tvalle.Buff.Desires");
				GenericApply(buffAndDebuff.BuffOnFavorabilityReqOfInteraction, "Tvalle.Buff.FavorabilityReq");
				GenericApply(buffAndDebuff.BuffOnInteraction, "Tvalle.Buff.Interaction");
			}
		}

		[Serializable]
		public class AplicadorParaKarma : Aplicador
		{
			[ConstraintType(typeof(ICharacterKarma), true)]
			[SerializeField]
			private UnityEngine.Object m_karma;

			public override bool isValid => karma != null;

			private ICharacterKarma karma => m_karma as ICharacterKarma;

			protected override IEnumerator OnInit()
			{
				m_karma = m_owner.m_character.GetComponentInChildren<ICharacterKarma>() as UnityEngine.Object;
				yield break;
			}

			public override void Apply(SceneCharacterFromToBuffAndDebuff buffAndDebuff)
			{
				GenericApply(buffAndDebuff.BuffOnKarma, "Tvalle.Buff.Karma");
			}
		}

		[Serializable]
		public class AplicadorParaEmos : Aplicador
		{
			[SerializeField]
			[ReadOnlyUI]
			private EmocionesHumanasBase m_Emos;

			public override bool isValid => m_Emos != null;

			protected override IEnumerator OnInit()
			{
				m_Emos = m_owner.m_character.GetComponentInChildren<EmocionesHumanasBase>();
				yield break;
			}

			public override void Apply(SceneCharacterFromToBuffAndDebuff buffAndDebuff)
			{
				GenericApply(buffAndDebuff.BuffOnEmotion, "Tvalle.Buff.Emotion");
				GenericApply(buffAndDebuff.BuffOnEmotionTowardCharacter, "Tvalle.Buff.EmotionTowardCharacter");
				GenericApply(buffAndDebuff.BuffOnEmotionAura, "Tvalle.Buff.EmotionAura");
			}
		}

		[Serializable]
		public class AplicadorParaOxigeno : Aplicador
		{
			[ConstraintType(typeof(ICharacterRespirador), true)]
			[SerializeField]
			private UnityEngine.Object m_respirador;

			public override bool isValid => respirador != null;

			private ICharacterRespirador respirador => m_respirador as ICharacterRespirador;

			protected override IEnumerator OnInit()
			{
				m_respirador = m_owner.m_character.GetComponentInChildren<ICharacterRespirador>() as UnityEngine.Object;
				yield break;
			}

			public override void Apply(SceneCharacterFromToBuffAndDebuff buffAndDebuff)
			{
				GenericApply(buffAndDebuff.BuffOnOxygenDemand, "Tvalle.Buff.OxygenDemand");
			}
		}

		[Serializable]
		public class AplicadorParaEyaculaciones : Aplicador
		{
			[ReadOnlyUI]
			[SerializeField]
			private SemenParaPene m_semen;

			public override bool isValid => m_semen != null;

			protected override IEnumerator OnInit()
			{
				m_semen = m_owner.m_character.GetComponentInChildren<SemenParaPene>();
				yield break;
			}

			public override void Apply(SceneCharacterFromToBuffAndDebuff buffAndDebuff)
			{
				GenericApply(buffAndDebuff.BuffOnEyaculationTimes, "Tvalle.Buff.EyaculationTimes");
				GenericApply(buffAndDebuff.BuffOnEyaculationAmount, "Tvalle.Buff.EyaculationAmount");
			}
		}

		[Serializable]
		public abstract class Aplicador
		{
			protected BuffableBySceneInteractionsCharacter m_owner;

			public abstract bool isValid { get; }

			public IEnumerator Init(BuffableBySceneInteractionsCharacter owner)
			{
				m_owner = owner;
				yield return OnInit();
				m_owner.m_aplicadores.Add(this);
			}

			protected abstract IEnumerator OnInit();

			public abstract void Apply(SceneCharacterFromToBuffAndDebuff buffAndDebuff);

			protected void GenericApply<TKey, TBuff>(Dictionary<TKey, TBuff> dicc, string buffID) where TKey : struct, ITuple where TBuff : IIdentifiableBuff<TKey>, IValidableBuff, IEndableOnDateBuff, IContextValidableBuff
			{
				if (dicc == null)
				{
					return;
				}
				foreach (KeyValuePair<TKey, TBuff> item in dicc)
				{
					TBuff value = item.Value;
					string buffStringKey = item.Key.ToString();
					GenericApply(value, buffStringKey, buffID);
				}
				m_owner.m_BuffDeCharacter.eventos.Sort();
			}

			protected void GenericApply<TBuff>(Dictionary<ITuple, TBuff> dicc, string buffID) where TBuff : IIdentifiableBuff, IValidableBuff, IEndableOnDateBuff, IContextValidableBuff
			{
				if (dicc == null)
				{
					return;
				}
				foreach (KeyValuePair<ITuple, TBuff> item in dicc)
				{
					TBuff value = item.Value;
					string buffStringKey = item.Key.ToString();
					GenericApply(value, buffStringKey, buffID);
				}
				m_owner.m_BuffDeCharacter.eventos.Sort();
			}

			protected void GenericApply<TBuff>(TBuff buffValue, string buffStringKey, string buffID) where TBuff : IIdentifiableBuff, IValidableBuff, IEndableOnDateBuff, IContextValidableBuff
			{
				if (!buffValue.isValid || !buffValue.isContextValid)
				{
					Debug.LogError("buff value by interaction scene con id :" + buffStringKey + " no es valido");
					return;
				}
				BuffMap map = Singleton<BuffManager>.instance.GetMap(buffID);
				if (map == null)
				{
					throw new ArgumentNullException("map", "map null reference.");
				}
				Efecto efecto = Singleton<EfectosManager>.instance.GetEfecto(map.efectoId);
				if (!Singleton<ArgumentosDeEfectosManager>.instance.TryInstantiateArg<IByInteraccionEnScenaArg>(efecto.argumentoID, out var instance))
				{
					Debug.LogError("arg id :" + efecto.argumentoID + " no fue encontrado o es de tipo incorrecto");
					return;
				}
				if (!instance.TrySetyInteraccionEnScenaBuffValue(buffValue))
				{
					Debug.LogError("buff value by interaction scene con id :" + buffStringKey + " no se puedo ligar a argumento con id: " + efecto.argumentoID);
					return;
				}
				instance.flagUpdateNonLocalizedTextV2 = true;
				BuffMap.Duracion duracion;
				if (!buffValue.infinite)
				{
					DateTime now = Singleton<TiempoDeJuego>.instance.now;
					TimeSpan timeSpan = buffValue.endTime - now;
					duracion = new BuffMap.Duracion();
					duracion.days = timeSpan.Days;
					duracion.hours = timeSpan.Hours;
					duracion.minutes = timeSpan.Minutes;
					duracion.seconds = timeSpan.Seconds;
				}
				else
				{
					duracion = new BuffMap.Duracion();
					duracion.infinite = true;
				}
				BySceceInteractionsBuff eventoBuff = map.GetEventoBuff<BySceceInteractionsBuff>(Singleton<TiempoDeJuego>.instance.now, buffStringKey, (ArgumentoDeEfecto)instance, duracion);
				if (eventoBuff == null)
				{
					throw new ArgumentNullException("buff", "buff null reference.");
				}
				m_owner.m_BuffDeCharacter.eventos.AddOrStackUp(eventoBuff, sortAfter: false, UpdateStartTimeAndEndTime: false);
			}
		}

		[SerializeField]
		private AplicadorParaHoles m_AplicadorParaHoles;

		[SerializeField]
		private AplicadorParaEmos m_AplicadorParaEmos;

		[SerializeField]
		private AplicadorParaFemaleAI m_AplicadorParaFemaleAI;

		[SerializeField]
		private AplicadorParaKarma m_AplicadorParaKarma;

		[SerializeField]
		private AplicadorParaOxigeno m_AplicadorParaOxigeno;

		[SerializeField]
		private AplicadorParaEyaculaciones m_AplicadorParaEyaculaciones;

		private Character m_character;

		private BuffDeCharacter m_BuffDeCharacter;

		[SerializeReference]
		private List<Aplicador> m_aplicadores = new List<Aplicador>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_BuffDeCharacter = this.GetComponentEnRoot<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				throw new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_AplicadorParaHoles = new AplicadorParaHoles();
			m_AplicadorParaEmos = new AplicadorParaEmos();
			m_AplicadorParaFemaleAI = new AplicadorParaFemaleAI();
			m_AplicadorParaKarma = new AplicadorParaKarma();
			m_AplicadorParaOxigeno = new AplicadorParaOxigeno();
			m_AplicadorParaEyaculaciones = new AplicadorParaEyaculaciones();
			yield return m_AplicadorParaHoles.Init(this);
			yield return m_AplicadorParaEmos.Init(this);
			yield return m_AplicadorParaFemaleAI.Init(this);
			yield return m_AplicadorParaKarma.Init(this);
			yield return m_AplicadorParaOxigeno.Init(this);
			yield return m_AplicadorParaEyaculaciones.Init(this);
		}

		public void Apply(SceneCharacterFromToBuffAndDebuff buffAndDebuff)
		{
			if (!base.isStared)
			{
				throw new InvalidOperationException();
			}
			for (int i = 0; i < m_aplicadores.Count; i++)
			{
				Aplicador aplicador = m_aplicadores[i];
				if (aplicador.isValid)
				{
					aplicador.Apply(buffAndDebuff);
				}
			}
		}
	}
}
