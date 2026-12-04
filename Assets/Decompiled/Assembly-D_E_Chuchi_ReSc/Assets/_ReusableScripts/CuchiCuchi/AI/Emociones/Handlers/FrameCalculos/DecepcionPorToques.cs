using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos.Modificadores;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public class DecepcionPorToques : CalculoDeEstimuloEnFrameSlaveSegunValorGenerado<PlacerPorToques, CalculoDeEstimuloPorCariciasResultado>, ICalculadorDeEstimuloTactil, ICalculadorDeEstimulo<ICalculoDeEstimuloTactil>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorArregladorDeInstanciasDeEstimulos<ICalculoDeEstimuloTactil>
	{
		public float maxGeneracionPorSegundo = 1.111f;

		public float generacionPorCantidadDeVecesEnOffset = 0.01f;

		private IBocaHole bocaHole;

		private IVagHole vagHole;

		private IAnusHole anusHole;

		private ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion m_modificablesDeInteraccio;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.tactil;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor;

		[Obsolete("", true)]
		public override bool puedeSerUsadoPorAI => true;

		[Obsolete("", true)]
		public new bool estimuloExisteEnFrame
		{
			get
			{
				if (base.estimuloExisteEnFrame)
				{
					return base.master.emo.valueChangedAmount <= 0f;
				}
				return false;
			}
		}

		[Obsolete("", true)]
		ICalculoDeEstimuloTactil ICalculadorDeEstimulo<ICalculoDeEstimuloTactil>.calculoMasFuerte => base.calculoMasFuerte;

		ICalculoDeEstimuloTactil ICalculadorDeEstimulo<ICalculoDeEstimuloTactil>.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(index);
		}

		ICalculoDeEstimuloTactil ICalculadorDeEstimulo<ICalculoDeEstimuloTactil>.GetCalculoEnFrame(int index)
		{
			return GetCalculoEnFrame(index);
		}

		[Obsolete("", true)]
		public void GetCalculosDelMasFuerteAlMasDebil(IList<ICalculoDeEstimuloTactil> resultado)
		{
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			bocaHole = this.GetComponentEnRoot<IBocaHole>();
			vagHole = this.GetComponentEnRoot<IVagHole>();
			anusHole = this.GetComponentEnRoot<IAnusHole>();
			if (bocaHole == null)
			{
				throw new ArgumentNullException("bocaHole", "bocaHole null reference.");
			}
			if (vagHole == null)
			{
				throw new ArgumentNullException("vagHole", "vagHole null reference.");
			}
			if (anusHole == null)
			{
				throw new ArgumentNullException("anusHole", "anusHole null reference.");
			}
			m_modificablesDeInteraccio = base.emo.GetComponentNotNull<ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion>();
		}

		protected override PlacerPorToques LoadMaster()
		{
			return m_emocionesDeOwner.placer.GetComponentInChildren<PlacerPorToques>();
		}

		protected override bool CalculoEsValido(CalculoDeEstimuloPorCariciasResultado calculo, float generado)
		{
			bool flag = generado <= 0f && calculo.data.estado.rango == UmbralBasico.RangoEstado.porDebajo;
			if (!flag)
			{
				return false;
			}
			ParteDelCuerpoHumano parte = calculo.PartePrincipalEstimulada(usarInvertido: false);
			bool flag2 = parte.EsCoitoOral();
			bool flag3 = parte.EsCoitoVaginal();
			bool flag4 = parte.EsCoitoAnal();
			if (flag2 || flag3 || flag4)
			{
				if (flag2 && bocaHole.isPenetrated)
				{
					return false;
				}
				if (flag3 && vagHole.isPenetrated)
				{
					return false;
				}
				if (flag4 && anusHole.isPenetrated)
				{
					return false;
				}
			}
			return flag;
		}

		protected override void Convertir(CalculoDeEstimuloPorCariciasResultado entrante, CalculoDeEstimuloPorCariciasResultado resultado)
		{
			entrante.CopiarA(resultado);
		}

		protected override CalculoDeEstimuloPorCariciasResultado Comparar(CalculoDeEstimuloPorCariciasResultado a, CalculoDeEstimuloPorCariciasResultado b)
		{
			UmbralBasico.Estado estado = a.data.estado;
			UmbralBasico.Estado estado2 = b.data.estado;
			if (estado.offsetMod <= estado2.offsetMod)
			{
				return a;
			}
			return b;
		}

		protected override bool FrameEsValido(CalculoDeEstimuloPorCariciasResultado calculoElegidoOriginal, float generadoTotal)
		{
			return generadoTotal <= 0f;
		}

		protected override void CopiarCalculo(CalculoDeEstimuloPorCariciasResultado original, CalculoDeEstimuloPorCariciasResultado copiaResultado)
		{
			original.CopiarA(copiaResultado);
		}

		protected override void PoblarConData(CalculoDeEstimuloPorCariciasResultado calculoElegidoCopia, float deltaTime)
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
		}

		protected override void ObtenerCambioGenerado(CalculoDeEstimuloPorCariciasResultado calculoElegidoCopia, out float generadoNoLimitado, out float generadoLimitado)
		{
			generadoNoLimitado = (generadoLimitado = calculoElegidoCopia.data.estado.estimulacionGeneradaEnFrame);
		}

		private float Generada(CalculoDeEstimuloPorCariciasResultado calculoElegidoCopia)
		{
			float num = 1f;
			ModifiicablesDeDamageAndIntervalsEnEmocionDeInteraccion.ModificablesMix modificador = m_modificablesDeInteraccio.GetModificador(calculoElegidoCopia.estimulo, calculoElegidoCopia.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana), calculoElegidoCopia.data.estimulanteParte);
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

		public bool TryInstantiateCalculo(out ICalculoDeEstimuloTactil calculo)
		{
			CalculoDeEstimuloPorCariciasResultado calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
		}

		public void FixEstimulosInstancesTypes(ICalculoDeEstimuloTactil original, ICalculoDeEstimuloTactil instanciado)
		{
			base.master.FixEstimulosInstancesTypes(original, instanciado);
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
