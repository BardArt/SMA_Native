using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Abstracts
{
	public abstract class CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoBase<TMaster, T_ICalculoDeEstimuloResultado, T_ICalculoDeEstimuloEntrante> : CalculoDeEstimuloEnFrame, ICalculadorDeEstimulo<T_ICalculoDeEstimuloResultado>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TMaster : ICalculadorDeEstimulo where T_ICalculoDeEstimuloResultado : class, IClearable, ICalculoDeEstimulo, new() where T_ICalculoDeEstimuloEntrante : ICalculoDeEstimulo
	{
		[SerializeField]
		[ReadOnlyUI]
		private TMaster m_masterCalculador;

		[SerializeField]
		[ReadOnlyUI]
		private T_ICalculoDeEstimuloResultado m_elegidoCopiaPropia = new T_ICalculoDeEstimuloResultado();

		[SerializeField]
		[ReadOnlyUI]
		private bool m_estimuloExisteEnFrame;

		[NonSerialized]
		private bool m_existenEstimulosMaestros;

		[NonSerialized]
		private T_ICalculoDeEstimuloResultado m_elegido;

		private T_ICalculoDeEstimuloResultado m_convertidoTemp = new T_ICalculoDeEstimuloResultado();

		protected abstract PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana { get; }

		[Obsolete("", true)]
		public T_ICalculoDeEstimuloResultado calculoMasFuerte => m_elegidoCopiaPropia;

		public TMaster master => m_masterCalculador;

		public int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil
		{
			get
			{
				if (!m_estimuloExisteEnFrame)
				{
					return 0;
				}
				return 1;
			}
		}

		public int cantidadDeCalculosEnFrame => cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil;

		[Obsolete("", true)]
		public bool estimuloExisteEnFrame => m_estimuloExisteEnFrame;

		[Obsolete("", true)]
		public ICalculoDeEstimulo calculoMasFuerteBase => m_elegidoCopiaPropia;

		public T_ICalculoDeEstimuloResultado GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			if (!m_estimuloExisteEnFrame)
			{
				return null;
			}
			if (index == 0)
			{
				return m_elegidoCopiaPropia;
			}
			return null;
		}

		public T_ICalculoDeEstimuloResultado GetCalculoEnFrame(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(index);
		}

		public bool TryInstantiateCalculo(out T_ICalculoDeEstimuloResultado calculo)
		{
			calculo = new T_ICalculoDeEstimuloResultado();
			return true;
		}

		public bool TryInstantiateCalculoBase(out ICalculoDeEstimulo calculo)
		{
			T_ICalculoDeEstimuloResultado calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
		}

		[Obsolete("", true)]
		public void GetCalculosDelMasFuerteAlMasDebil(IList<T_ICalculoDeEstimuloResultado> resultado)
		{
			resultado.Add(m_elegidoCopiaPropia);
		}

		public ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index)
		{
			if (!m_estimuloExisteEnFrame)
			{
				return null;
			}
			if (index == 0)
			{
				return m_elegidoCopiaPropia;
			}
			return null;
		}

		public ICalculoDeEstimulo GetCalculoEnFrameBase(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(index);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_masterCalculador = LoadMaster();
			if (m_masterCalculador == null)
			{
				throw new ArgumentNullException("m_masterCalculador", "m_masterCalculador null reference.");
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			ClearOldData();
		}

		protected abstract TMaster LoadMaster();

		protected abstract bool CalculoEsValido(T_ICalculoDeEstimuloEntrante calculo, float generado);

		protected abstract void Convertir(T_ICalculoDeEstimuloEntrante entrante, T_ICalculoDeEstimuloResultado resultado);

		protected abstract T_ICalculoDeEstimuloResultado Comparar(T_ICalculoDeEstimuloResultado a, T_ICalculoDeEstimuloResultado b);

		protected abstract void CopiarCalculo(T_ICalculoDeEstimuloResultado original, T_ICalculoDeEstimuloResultado copiaResultado);

		protected abstract bool FrameEsValido(T_ICalculoDeEstimuloResultado calculoElegidoOriginal, float generadoTotal);

		protected abstract void PoblarConData(T_ICalculoDeEstimuloResultado calculoElegidoCopia, float deltaTime);

		protected abstract void ObtenerCambioGenerado(T_ICalculoDeEstimuloResultado calculoElegidoCopia, out float generadoNoLimitado, out float generadoLimitado);

		protected void Comparar(T_ICalculoDeEstimuloEntrante calculo, float generado)
		{
			if (base.isActiveAndEnabled && calculo != null && CalculoEsValido(calculo, generado))
			{
				Convertir(calculo, m_convertidoTemp);
				if (m_elegido == null)
				{
					m_elegido = m_convertidoTemp;
				}
				else
				{
					m_elegido = Comparar(m_elegido, m_convertidoTemp);
				}
			}
		}

		protected void Verificar(float generado)
		{
			if (base.isActiveAndEnabled && m_elegido != null && FrameEsValido(m_elegido, generado))
			{
				CopiarCalculo(m_elegido, m_elegidoCopiaPropia);
				m_elegido = null;
				m_existenEstimulosMaestros = true;
				m_convertidoTemp.Clear();
			}
		}

		protected override void Updating(float deltaTime)
		{
			if (!m_existenEstimulosMaestros)
			{
				ClearOldData();
			}
		}

		protected sealed override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			try
			{
				m_estimuloExisteEnFrame = m_existenEstimulosMaestros;
				if (m_estimuloExisteEnFrame)
				{
					PoblarConData(m_elegidoCopiaPropia, deltaTime);
					ObtenerCambioGenerado(m_elegidoCopiaPropia, out generadoNoLimitado, out generadoLimitado);
				}
			}
			finally
			{
				m_elegido = null;
				m_existenEstimulosMaestros = false;
			}
		}

		protected void ClearOldData()
		{
			m_convertidoTemp.Clear();
			m_elegidoCopiaPropia.Clear();
			m_existenEstimulosMaestros = false;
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
