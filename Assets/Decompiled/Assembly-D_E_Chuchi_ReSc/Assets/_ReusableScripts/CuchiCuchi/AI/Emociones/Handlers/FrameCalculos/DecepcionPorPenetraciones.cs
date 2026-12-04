using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public class DecepcionPorPenetraciones : CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoCoitalPenetracion<PlacerPorPenetraciones, CalculoDeEstimuloPorPenetracionHoleResultadoSimple, CalculoDeEstimuloPorPenetracionHoleResultado>, ICalculadorDeEstimuloCoital, ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable
	{
		public float maxGeneracionPorSegundo = 1.111f;

		public float generacionPorCantidadDeVecesEnOffset = 0.01f;

		public CalculoDeEstimuloPorPenetracionResultadoSimple resultado;

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor;

		[Obsolete("", true)]
		public override bool puedeSerUsadoPorAI => true;

		[Obsolete("", true)]
		ICalculoDeEstimuloCoitalHole ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>.calculoMasFuerte => base.calculoMasFuerte;

		[Obsolete("", true)]
		public override void GetCalculosDelMasFuerteAlMasDebil(IList<ICalculoDeEstimuloCoitalHole> resultado)
		{
			resultado.Add(base.calculoMasFuerte);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
		}

		protected override void Updating(float deltaTime)
		{
			base.Updating(deltaTime);
			resultado.Clear();
			resultado.Poblar(base.emo, this, TipoDeCalculoDeEstimulo.frame);
		}

		protected override PlacerPorPenetraciones LoadMaster()
		{
			return m_emocionesDeOwner.placer.GetComponentInChildren<PlacerPorPenetraciones>();
		}

		protected override bool CalculoEsValido(CalculoDeEstimuloPorPenetracionHoleResultado calculo, float generado)
		{
			if (generado > 0f)
			{
				return false;
			}
			return calculo.data.penetracion.rango == UmbralBasico.RangoEstado.porDebajo;
		}

		protected override void Convertir(CalculoDeEstimuloPorPenetracionHoleResultado entrante, CalculoDeEstimuloPorPenetracionHoleResultadoSimple resultado)
		{
			resultado.Clear();
			entrante.estimulo.CopiarA(resultado.estimulo, convinarPartesEstimuladas: false);
			if (entrante.estimulo.tieneCopiaInvertida && entrante.estimuloInvertido != null && resultado.estimuloInvertido != null)
			{
				entrante.estimuloInvertido.CopiarA(resultado.estimuloInvertido, convinarPartesEstimuladas: false);
			}
			resultado.data.tag = entrante.data.tag;
			resultado.data.emocion = entrante.data.emocion;
			resultado.data.tipo = entrante.data.tipo;
			resultado.data.estimulanteParte = entrante.data.estimulanteParte;
			resultado.data.estimulanteParteInvertido = entrante.data.estimulanteParteInvertido;
			resultado.data.estado = entrante.data.penetracion;
			resultado.data.calculador = entrante.data.calculador;
		}

		protected override CalculoDeEstimuloPorPenetracionHoleResultadoSimple Comparar(CalculoDeEstimuloPorPenetracionHoleResultadoSimple a, CalculoDeEstimuloPorPenetracionHoleResultadoSimple b)
		{
			UmbralBasico.Estado estado = a.data.estado;
			UmbralBasico.Estado estado2 = b.data.estado;
			if (estado.offsetMod <= estado2.offsetMod)
			{
				return a;
			}
			return b;
		}

		[Obsolete("siempre va a ser penetracon mas apto", true)]
		private UmbralBasico.Estado MasApto(CalculoDeEstimuloPorPenetracionHoleResultado calculo)
		{
			float offsetMod = calculo.data.penetracion.offsetMod;
			float offsetMod2 = calculo.data.anchura.offsetMod;
			float offsetMod3 = calculo.data.apertura.offsetMod;
			float offsetMod4 = calculo.data.movimiento.offsetMod;
			if (offsetMod <= offsetMod2 && offsetMod <= offsetMod3 && offsetMod <= offsetMod4)
			{
				return calculo.data.penetracion;
			}
			if (offsetMod2 <= offsetMod && offsetMod2 <= offsetMod3 && offsetMod2 <= offsetMod4)
			{
				return calculo.data.anchura;
			}
			if (offsetMod3 <= offsetMod && offsetMod3 <= offsetMod2 && offsetMod3 <= offsetMod4)
			{
				return calculo.data.apertura;
			}
			if (offsetMod4 <= offsetMod && offsetMod4 <= offsetMod2 && offsetMod4 <= offsetMod3)
			{
				return calculo.data.movimiento;
			}
			throw new ArgumentOutOfRangeException("???????");
		}

		protected override bool FrameEsValido(CalculoDeEstimuloPorPenetracionHoleResultadoSimple calculoElegidoOriginal, float generadoTotal)
		{
			return generadoTotal <= 0f;
		}

		protected override void CopiarCalculo(CalculoDeEstimuloPorPenetracionHoleResultadoSimple original, CalculoDeEstimuloPorPenetracionHoleResultadoSimple copiaResultado)
		{
			original.CopiarA(copiaResultado);
		}

		protected override void PoblarConData(CalculoDeEstimuloPorPenetracionHoleResultadoSimple calculoElegidoCopia, float deltaTime)
		{
			float num = Generada(calculoElegidoCopia);
			calculoElegidoCopia.data.calculador = this;
			calculoElegidoCopia.data.emocion = m_Emo;
			UmbralBasico.Estado estado = new UmbralBasico.Estado(ForcedUpdateId.current);
			estado.rango = UmbralBasico.RangoEstado.enRango;
			estado.SetEstimulacionGeneradaEnFrame(num);
			estado.SetEstimulacionGeneradaTotal(num);
			estado.offsetMod = 1f;
			estado.spotScore = SpotScore.enSpot;
			estado.spotRango = UmbralBasico.RangoEstado.sinEstimulo;
			calculoElegidoCopia.data.estado = estado;
			resultado.PoblarAdd(calculoElegidoCopia, contextoDePrioridadDeParteHumana);
		}

		protected override void ObtenerCambioGenerado(CalculoDeEstimuloPorPenetracionHoleResultadoSimple calculoElegidoCopia, out float generadoNoLimitado, out float generadoLimitado)
		{
			generadoNoLimitado = (generadoLimitado = calculoElegidoCopia.data.estado.estimulacionGeneradaEnFrame);
		}

		private float Generada(CalculoDeEstimuloPorPenetracionHoleResultadoSimple calculoElegidoCopia)
		{
			float num = 1f;
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(calculoElegidoCopia.estimulo, calculoElegidoCopia.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana), calculoElegidoCopia.data.estimulanteParte);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced advanced = modificador.advanced;
			if (advanced != null)
			{
				num = advanced.gainModificable.ModificarValor(1f);
			}
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional tradicional = modificador.tradicional;
			if (tradicional != null)
			{
				num = tradicional.gainModificable.ModificarValor(1f);
			}
			float num2 = maxGeneracionPorSegundo * Time.deltaTime * num;
			float offsetMod = calculoElegidoCopia.data.estado.offsetMod;
			if (offsetMod <= 0f)
			{
				return num2;
			}
			return Mathf.Clamp(1f / offsetMod * generacionPorCantidadDeVecesEnOffset * num, 0f, num2);
		}

		protected override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Decepcion;
		}

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		public bool TryInstantiateCalculo(out ICalculoDeEstimuloCoitalHoleSimple calculo)
		{
			CalculoDeEstimuloPorPenetracionHoleResultadoSimple calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
		}

		public override bool TryInstantiateCalculo(out ICalculoDeEstimuloCoitalHole calculo)
		{
			CalculoDeEstimuloPorPenetracionHoleResultadoSimple calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
		}

		[Obsolete("", true)]
		public override ICalculoDeEstimuloCoital GetCalculos()
		{
			throw new NotImplementedException();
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
