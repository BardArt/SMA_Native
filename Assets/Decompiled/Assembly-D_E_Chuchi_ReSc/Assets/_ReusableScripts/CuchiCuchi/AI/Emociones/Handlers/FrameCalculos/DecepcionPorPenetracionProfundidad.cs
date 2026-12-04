using System;
using System.Collections.Generic;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public class DecepcionPorPenetracionProfundidad : CalculoDeEstimuloEnFrameSlaveSegunValorGeneradoCoitalProfunda<PlacerPorPenetraciones, CalculoDeEstimuloPorPenetracionHoleResultadoProfunda, CalculoDeEstimuloPorPenetracionHoleResultado>, ICalculadorDeEstimuloCoital, ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable
	{
		public float maxGeneracionPorSegundo = 0.55555f;

		public float generacionPorCantidadDeVecesEnOffset = 0.01f;

		public CalculoDeEstimuloPorPenetracionResultadoProfunda resultado;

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

		[Obsolete("", true)]
		public override ICalculoDeEstimuloCoital GetCalculos()
		{
			return resultado;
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
			if (calculo.data.profundidad.rango == UmbralBasico.RangoEstado.porDebajo)
			{
				return true;
			}
			return false;
		}

		protected override void Convertir(CalculoDeEstimuloPorPenetracionHoleResultado entrante, CalculoDeEstimuloPorPenetracionHoleResultadoProfunda resultado)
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
			resultado.data.estado = entrante.data.profundidad;
			resultado.data.calculador = entrante.data.calculador;
		}

		protected override CalculoDeEstimuloPorPenetracionHoleResultadoProfunda Comparar(CalculoDeEstimuloPorPenetracionHoleResultadoProfunda a, CalculoDeEstimuloPorPenetracionHoleResultadoProfunda b)
		{
			UmbralBasico.Estado estado = a.data.estado;
			UmbralBasico.Estado estado2 = b.data.estado;
			if (estado.offsetMod <= estado2.offsetMod)
			{
				return a;
			}
			return b;
		}

		protected override bool FrameEsValido(CalculoDeEstimuloPorPenetracionHoleResultadoProfunda calculoElegidoOriginal, float generadoTotal)
		{
			return generadoTotal <= 0f;
		}

		protected override void CopiarCalculo(CalculoDeEstimuloPorPenetracionHoleResultadoProfunda original, CalculoDeEstimuloPorPenetracionHoleResultadoProfunda copiaResultado)
		{
			original.CopiarA(copiaResultado);
		}

		protected override void PoblarConData(CalculoDeEstimuloPorPenetracionHoleResultadoProfunda calculoElegidoCopia, float deltaTime)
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

		protected override void ObtenerCambioGenerado(CalculoDeEstimuloPorPenetracionHoleResultadoProfunda calculoElegidoCopia, out float generadoNoLimitado, out float generadoLimitado)
		{
			generadoNoLimitado = (generadoLimitado = calculoElegidoCopia.data.estado.estimulacionGeneradaEnFrame);
		}

		private float Generada(CalculoDeEstimuloPorPenetracionHoleResultadoProfunda calculoElegidoCopia)
		{
			float num = 1f;
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(calculoElegidoCopia.estimulo, calculoElegidoCopia.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana), calculoElegidoCopia.data.estimulanteParte, esGolpe: false, SensitiveFemaleHoleType.bottom);
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesTradicional tradicional = modificador.tradicional;
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesAdvanced advanced = modificador.advanced;
			if (advanced != null)
			{
				num = advanced.gainModificable.ModificarValor(1f);
			}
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

		public override bool TryInstantiateCalculo(out ICalculoDeEstimuloCoitalHole calculo)
		{
			CalculoDeEstimuloPorPenetracionHoleResultadoProfunda calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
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
