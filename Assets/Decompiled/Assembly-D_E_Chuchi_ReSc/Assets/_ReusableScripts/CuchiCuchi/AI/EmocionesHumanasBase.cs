using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public abstract class EmocionesHumanasBase : AplicableBehaviour
	{
		[Serializable]
		public class Config
		{
			[Serializable]
			public class LimitesDeEmociones
			{
				public Limite placer = new Limite(100f);

				public Limite rage = new Limite(100f);

				public Limite dolor = new Limite(100f);

				public Limite concentToHero = new Limite(100f);

				public Limite miedo = new Limite(100f);

				public Limite aburrimiento = new Limite(100f);

				public Limite arousal = new Limite(100f);

				public Limite alivio = new Limite(100f);

				public Limite alegria = new Limite(100f);

				public Limite desHielo = new Limite(100f);

				public Limite decepcion = new Limite(100f);

				public Limite asco = new Limite(100f);

				public void SetLimiteMax(ReaccionHumana reacc, float limite)
				{
					switch (reacc)
					{
					case ReaccionHumana.concentToHero:
						concentToHero.max = limite;
						break;
					case ReaccionHumana.dolor:
						dolor.max = limite;
						break;
					case ReaccionHumana.rabia:
						rage.max = limite;
						break;
					case ReaccionHumana.placer:
						placer.max = limite;
						break;
					case ReaccionHumana.arousal:
						arousal.max = limite;
						break;
					case ReaccionHumana.miedo:
						miedo.max = limite;
						break;
					case ReaccionHumana.alegria:
						alegria.max = limite;
						break;
					case ReaccionHumana.alivio:
						alivio.max = limite;
						break;
					case ReaccionHumana.aburrimiento:
						aburrimiento.max = limite;
						break;
					case ReaccionHumana.desHielo:
						desHielo.max = limite;
						break;
					case ReaccionHumana.decepcion:
						decepcion.max = limite;
						break;
					case ReaccionHumana.asco:
						asco.max = limite;
						break;
					default:
						throw new ArgumentOutOfRangeException(reacc.ToString());
					case ReaccionHumana.None:
						break;
					}
				}

				public void SetLimiteMin(ReaccionHumana reacc, float limite)
				{
					switch (reacc)
					{
					case ReaccionHumana.concentToHero:
						concentToHero.min = limite;
						break;
					case ReaccionHumana.dolor:
						dolor.min = limite;
						break;
					case ReaccionHumana.rabia:
						rage.min = limite;
						break;
					case ReaccionHumana.placer:
						placer.min = limite;
						break;
					case ReaccionHumana.arousal:
						arousal.min = limite;
						break;
					case ReaccionHumana.miedo:
						miedo.min = limite;
						break;
					case ReaccionHumana.alegria:
						alegria.min = limite;
						break;
					case ReaccionHumana.alivio:
						alivio.min = limite;
						break;
					case ReaccionHumana.aburrimiento:
						aburrimiento.min = limite;
						break;
					case ReaccionHumana.desHielo:
						desHielo.min = limite;
						break;
					case ReaccionHumana.decepcion:
						decepcion.min = limite;
						break;
					case ReaccionHumana.asco:
						asco.min = limite;
						break;
					default:
						throw new ArgumentOutOfRangeException(reacc.ToString());
					case ReaccionHumana.None:
						break;
					}
				}
			}

			[Serializable]
			public struct Limite
			{
				[SerializeField]
				private float m_min;

				[SerializeField]
				private float m_max;

				public float min
				{
					get
					{
						return m_min;
					}
					set
					{
						m_min = Mathf.Clamp(value, 0f, 100f);
					}
				}

				public float max
				{
					get
					{
						return m_max;
					}
					set
					{
						m_max = Mathf.Clamp(value, 0f, 100f);
					}
				}

				public Limite(float max)
				{
					m_min = 0f;
					m_max = 100f;
					this.max = max;
					min = 0f;
				}

				public void Limitar(ref PorcentageModificable value)
				{
					if (m_min > m_max)
					{
						m_min = m_max;
					}
					float total = value.total;
					if (total > m_max)
					{
						value = default(PorcentageModificable);
						value.moded = m_max;
					}
					else if (total < m_min)
					{
						value = default(PorcentageModificable);
						value.moded = m_min;
					}
				}
			}

			public LimitesDeEmociones limitesDeEmociones = new LimitesDeEmociones();
		}

		[SerializeField]
		private bool profileDebug;

		[HideInInspector]
		[Obsolete("", true)]
		public float modificadorDeEmociones = 1f;

		private ICharacter m_ICharacter;

		public bool reportToProfiler
		{
			get
			{
				if (profileDebug)
				{
					if (!Application.isEditor)
					{
						return Debug.isDebugBuild;
					}
					return true;
				}
				return false;
			}
		}

		public ICharacter owner => m_ICharacter;

		public abstract Alegria alegria { get; }

		public abstract Fear fear { get; }

		public abstract PlacerBase placer { get; }

		public abstract Dolor dolor { get; }

		public abstract Decepcion decepcion { get; }

		public abstract Boredom boredom { get; }

		public abstract Rage rage { get; }

		public abstract Alivio alivio { get; }

		public event Action<EmocionesHumanasBase> updateEmociones2Base;

		protected void CalleEvent_UpdateEmociones2Base()
		{
			this.updateEmociones2Base?.Invoke(this);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ICharacter = this.GetComponentEnRoot<ICharacter>();
			if (m_ICharacter == null)
			{
				throw new ArgumentNullException("m_ICharacter", "m_ICharacter null reference.");
			}
		}

		public abstract Emocion ObtenerEmocion(ReaccionHumana reaccion);

		public EmocionesHumanasValues ObtenerModsHumanos()
		{
			return new EmocionesHumanasValues(this);
		}

		public EmocionesHumanasValuesOld ObtenerModsHumanosOld()
		{
			return new EmocionesHumanasValuesOld(this);
		}

		public EmocionesHumanasValues ObtenerModsHumanos(bool NoLimitado)
		{
			return new EmocionesHumanasValues(this, NoLimitado);
		}
	}
}
