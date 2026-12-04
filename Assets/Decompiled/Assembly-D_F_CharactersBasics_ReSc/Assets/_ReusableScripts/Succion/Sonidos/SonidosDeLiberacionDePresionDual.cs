using System;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.Succion.Sonidos
{
	public abstract class SonidosDeLiberacionDePresionDual<TSuccionEngine, THole> : CustomMonobehaviour where TSuccionEngine : SuccionEngine where THole : IHole
	{
		public enum Tipo
		{
			None,
			explosiva,
			succionante
		}

		public ReproductorDeSonidosDeLiberacionDePresion suaves;

		public ReproductorDeSonidosDeLiberacionDePresion fuertes;

		public bool debugLog;

		public Tipo para;

		public bool requirePiston = true;

		public bool requireSelloDePresion = true;

		public float powerToOutsideUsingBoth = 2f;

		protected TSuccionEngine m_SuccionEngine;

		protected THole m_Hole;

		private SonidoProductor m_productor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (fuertes == null)
			{
				throw new ArgumentNullException("fuertes", "fuertes null reference.");
			}
			if (suaves == null)
			{
				throw new ArgumentNullException("suaves", "suaves null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_SuccionEngine = this.GetComponentEnRoot<TSuccionEngine>();
			if (m_SuccionEngine == null)
			{
				throw new ArgumentNullException("m_SuccionEngine", "m_SuccionEngine null reference.");
			}
			m_Hole = this.GetComponentEnRoot<THole>();
			if (m_Hole == null)
			{
				throw new ArgumentNullException("m_Hole", "m_Hole null reference.");
			}
			m_productor = m_Hole.entrada.GetComponentNotNull<SonidoProductor>();
			m_productor.textura = TexturaDeObjetoSonoro.skin;
			m_productor.forma = FormaDeObjetoSonoro.concava;
			m_SuccionEngine.presionLiberada += M_SuccionEngine_presionLiberada;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_SuccionEngine)
			{
				m_SuccionEngine.presionLiberada -= M_SuccionEngine_presionLiberada;
			}
		}

		protected abstract void OnPresionLiberada(ref float presionLiberada);

		private void M_SuccionEngine_presionLiberada(float presionLiberada, bool haySello, bool hayPiston, SuccionEngine sender)
		{
			if (!base.enabled || para == Tipo.None)
			{
				return;
			}
			OnPresionLiberada(ref presionLiberada);
			switch (para)
			{
			case Tipo.succionante:
				if (presionLiberada >= 0f)
				{
					return;
				}
				break;
			case Tipo.explosiva:
				if (presionLiberada <= 0f)
				{
					return;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(para.ToString());
			}
			if (requirePiston == hayPiston && requireSelloDePresion == haySello)
			{
				float num = Mathf.Abs(presionLiberada);
				ReproductorDeSonidosDeLiberacionDePresion reproductorDeSonidosDeLiberacionDePresion;
				if (num > fuertes.config.medInput)
				{
					reproductorDeSonidosDeLiberacionDePresion = fuertes;
				}
				else if (num < suaves.config.medInput)
				{
					reproductorDeSonidosDeLiberacionDePresion = suaves;
				}
				else
				{
					float middle = (suaves.config.medInput + fuertes.config.medInput) / 2f;
					float num2 = MathfExtension.InverseLerpConMedio(suaves.config.medInput, middle, fuertes.config.medInput, num).OutInPowInverted(powerToOutsideUsingBoth, 0.5f);
					reproductorDeSonidosDeLiberacionDePresion = ((!(UnityEngine.Random.value < num2)) ? suaves : fuertes);
				}
				reproductorDeSonidosDeLiberacionDePresion.RegistrarPedido(m_productor, m_productor.transform.position, num);
				if (debugLog)
				{
					Debug.Log("Se uso reproducotor: " + reproductorDeSonidosDeLiberacionDePresion.name + " para input: " + num, reproductorDeSonidosDeLiberacionDePresion);
				}
			}
		}
	}
}
