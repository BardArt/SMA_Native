using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores
{
	public sealed class ConsentPorInteraciones : CalculoDeEstimuloEnFrame, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable
	{
		[SerializeField]
		[ReadOnlyUI]
		private bool m_alMaximo;

		[SerializeField]
		private BufferDeMaxValue m_BufferDeMaxValue = new BufferDeMaxValue();

		[SerializeField]
		private ModificadorDeFloat m_consentPorSessiones;

		private Personalidad m_Personalidad;

		private ConsentToHero m_ConsentToHero;

		private Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado> m_resultadosSegunCalculadores = new Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado>();

		[SerializeReference]
		private List<ICalculoDeInteracionEstimulanteConEstado> m_calculosEnFrameMasFuerteADebil = new List<ICalculoDeInteracionEstimulanteConEstado>();

		private List<(ICalculoDeInteracionEstimulanteConEstado, float)> m_pedidos = new List<(ICalculoDeInteracionEstimulanteConEstado, float)>();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onAI4;

		public bool alMaximo => m_alMaximo;

		public BufferDeMaxValue maxValueBuffer => m_BufferDeMaxValue;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.None;

		[Obsolete("", true)]
		public override bool puedeSerUsadoPorAI
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		[Obsolete("", true)]
		public bool estimuloExisteEnFrame
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		[Obsolete("", true)]
		public ICalculoDeEstimulo calculoMasFuerteBase
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil => m_calculosEnFrameMasFuerteADebil.Count;

		public int cantidadDeCalculosEnFrame => m_calculosEnFrameMasFuerteADebil.Count;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ConsentToHero = this.GetComponentEnRoot<ConsentToHero>();
			if (m_ConsentToHero == null)
			{
				throw new ArgumentNullException("m_ConsentToHero", "m_ConsentToHero null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_consentPorSessiones = m_ConsentToHero.sumadorDeValor.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_consentPorSessiones?.TryRemoverDeOwner();
			m_consentPorSessiones = null;
		}

		public void Cambiar(float valor, ICalculoDeEstimuloCompleto calculoEntrante)
		{
			MapaDePersonalidad personalidad = m_Personalidad.currentPersonalidad.personalidad;
			if (personalidad == null)
			{
				return;
			}
			float max = personalidad.CurrentMaxConsentPorInteraciones();
			m_consentPorSessiones.valor.valor += m_ConsentToHero.SimularAumento(valor);
			m_consentPorSessiones.valor.valor = Mathf.Clamp(m_consentPorSessiones.valor.valor, 0f, max);
			if (valor > 0f && calculoEntrante != null && TryGetCalculoResultSegunCalculador(m_resultadosSegunCalculadores, calculoEntrante, out var resultado))
			{
				(calculoEntrante as ICopiableA).CopiarA(resultado);
				for (int i = 0; i < calculoEntrante.cantidadDeEstados; i++)
				{
					calculoEntrante.GetEstadoCopia(i, out var estado);
					estado.SobreEscribirEstimulacionGeneradaEnFrame(valor, valor, 1f);
					resultado.SobreEscribirEstado(i, ref estado);
				}
				resultado.emocion = m_ConsentToHero;
				resultado.producidoPor = this;
				m_pedidos.Add((resultado, valor));
			}
		}

		public override void OnUpdateEvent1()
		{
			MapaDePersonalidad personalidad = m_Personalidad.currentPersonalidad.personalidad;
			if (personalidad != null)
			{
				float num = personalidad.CurrentMaxConsentPorInteraciones();
				if (!m_alMaximo)
				{
					m_consentPorSessiones.valor.valor = Mathf.Clamp(m_consentPorSessiones.valor.valor, 0f, num);
					if (m_consentPorSessiones.valor.valor == num)
					{
						m_alMaximo = true;
						m_BufferDeMaxValue.OnMaxValue();
					}
				}
				else
				{
					m_consentPorSessiones.valor.valor = num;
				}
			}
			m_BufferDeMaxValue.DoUpdate();
		}

		private static bool TryGetCalculoResultSegunCalculador(Dictionary<ICalculadorDeEstimulo, ICalculoDeInteracionEstimulanteConEstado> m_resultadosSegunCalculadores, ICalculoDeEstimulo calculoEntrante, out ICalculoDeInteracionEstimulanteConEstado resultado)
		{
			ICalculadorDeEstimuloConCalculos calculadorDeEstimuloConCalculos = (calculoEntrante.producidoPorSegundario as ICalculadorDeEstimuloConCalculos) ?? (calculoEntrante.producidoPor as ICalculadorDeEstimuloConCalculos);
			resultado = null;
			if (calculadorDeEstimuloConCalculos == null)
			{
				return false;
			}
			if (!m_resultadosSegunCalculadores.TryGetValue(calculadorDeEstimuloConCalculos, out resultado) && calculadorDeEstimuloConCalculos.TryInstantiateCalculoBase(out var calculo) && calculo is ICopiableA && calculo is ICalculoDeInteracionEstimulanteConEstado && calculo is IClearable)
			{
				resultado = (ICalculoDeInteracionEstimulanteConEstado)calculo;
				m_resultadosSegunCalculadores.Add(calculadorDeEstimuloConCalculos, resultado);
				((IClearable)resultado).Clear();
			}
			return resultado != null;
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is ConsentToHero;
		}

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected override void Updating(float deltaTime)
		{
		}

		protected override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			for (int i = 0; i < m_calculosEnFrameMasFuerteADebil.Count; i++)
			{
				(m_calculosEnFrameMasFuerteADebil[i] as IClearable)?.Clear();
			}
			m_calculosEnFrameMasFuerteADebil.Clear();
			for (int j = 0; j < m_pedidos.Count; j++)
			{
				(ICalculoDeInteracionEstimulanteConEstado, float) tuple = m_pedidos[j];
				m_calculosEnFrameMasFuerteADebil.Add(tuple.Item1);
			}
			m_pedidos.Clear();
		}

		public ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index)
		{
			return m_calculosEnFrameMasFuerteADebil[index];
		}

		public ICalculoDeEstimulo GetCalculoEnFrameBase(int index)
		{
			return m_calculosEnFrameMasFuerteADebil[index];
		}

		public bool TryInstantiateCalculoBase(out ICalculoDeEstimulo calculo)
		{
			calculo = null;
			return false;
		}

		bool ICalculadorDeEstimulo.isActiveAndEnabled => base.isActiveAndEnabled;

		bool ICalculadorDeEstimulo.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		string ICalculadorDeEstimulo.name => base.name;

		bool IComponentAwakeable.isAwaken => base.isAwaken;

		void IComponentAwakeable.ManualAwake()
		{
			ManualAwake();
		}
	}
}
