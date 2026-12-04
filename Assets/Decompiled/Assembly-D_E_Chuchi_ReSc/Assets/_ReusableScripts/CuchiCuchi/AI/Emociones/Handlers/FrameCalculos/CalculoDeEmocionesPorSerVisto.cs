using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public abstract class CalculoDeEmocionesPorSerVisto : CalculoDeEstimuloPor<CalculoDeEstimuloVisualResultado, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual>, KeyValuePair<int, EstimuloVisual>, CalculoDeEmocionesPorSerVistoConfiguracion, VisionDesdeMainInFrame>, ICalculadorDeEstimuloVisual, ICalculadorDeEstimulo<ICalculoDeEstimuloVisual>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeEstimulo<CalculoDeEstimuloVisualResultado>, ICalculadorDeEstimuloIgnoradorEnPartesHumanas, ICalculadorSimulable, ICalculadorDeEstimuloClasificable
	{
		[SerializeField]
		private BufferedCoolDown m_BufferedCoolDown = new BufferedCoolDown();

		[SerializeField]
		private List<ParteDelCuerpoHumano> ignorarSiEstaSiendoVistoEn = new List<ParteDelCuerpoHumano>();

		private static Comparison<CalculoDeEstimuloVisualResultado> comparison;

		protected abstract float bufferParaGenerarEstimulo { get; }

		protected abstract PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana { get; }

		public sealed override DireccionDeEstimulo direccionDeEstimulo => DireccionDeEstimulo.recibida;

		public sealed override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.visual;

		protected abstract float maxEmocionValuePorGrupoMod { get; }

		protected abstract PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo { get; }

		protected abstract PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo { get; }

		protected abstract FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada { get; }

		protected abstract FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulante { get; }

		protected abstract DatosDeUmbral datosDeUmbral { get; }

		protected abstract FloatPorGrupoDicc maxEmocionValuePorGrupo { get; }

		[Obsolete("", true)]
		public ICalculoDeEstimuloVisual calculoMasFuerte => m_masFuerteGenerada;

		[Obsolete("", true)]
		CalculoDeEstimuloVisualResultado ICalculadorDeEstimulo<CalculoDeEstimuloVisualResultado>.calculoMasFuerte => m_masFuerteGenerada;

		public void IgnorarParteHumana(ParteDelCuerpoHumano parte, bool ignorar)
		{
			if (ignorar)
			{
				if (!ignorarSiEstaSiendoVistoEn.Contains(parte))
				{
					ignorarSiEstaSiendoVistoEn.Add(parte);
				}
			}
			else
			{
				while (ignorarSiEstaSiendoVistoEn.Contains(parte))
				{
					ignorarSiEstaSiendoVistoEn.Remove(parte);
				}
			}
		}

		protected sealed override bool ItemEsValido(KeyValuePair<int, EstimuloVisual> item, int index)
		{
			if (ignorarSiEstaSiendoVistoEn.Contains(item.Value.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana)))
			{
				return false;
			}
			return true;
		}

		ICalculoDeEstimuloVisual ICalculadorDeEstimulo<ICalculoDeEstimuloVisual>.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(index);
		}

		ICalculoDeEstimuloVisual ICalculadorDeEstimulo<ICalculoDeEstimuloVisual>.GetCalculoEnFrame(int index)
		{
			return GetCalculoEnFrame(index);
		}

		[Obsolete("", true)]
		public void GetCalculosDelMasFuerteAlMasDebil(IList<ICalculoDeEstimuloVisual> resultado)
		{
			for (int i = 0; i < m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Count; i++)
			{
				resultado.Add(m_dataGeneradaConEstimuloMasFuerteAlMasDebil[i]);
			}
		}

		protected sealed override void SortMasFuerteAlMasDebil(List<CalculoDeEstimuloVisualResultado> calculos)
		{
			if (comparison == null)
			{
				comparison = (CalculoDeEstimuloVisualResultado a, CalculoDeEstimuloVisualResultado b) => -1 * a.data.estado.estimulacionGeneradaEnFrame.CompareTo(b.data.estado.estimulacionGeneradaEnFrame);
			}
			calculos.Sort(comparison);
		}

		protected sealed override DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> GetEstimulosEnFrame(VisionDesdeMainInFrame collecor)
		{
			return m_EstimuloByMainInFrame.frameVistas;
		}

		protected sealed override void OnOldDataCleared()
		{
		}

		public void SimularGlobal(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, EmocionesFemeninasValues? emocionesValoresMods)
		{
			SimularGlobal(estimulante, estimulada, deltaTime, out intervalo, out minGenerado, out maxGenerado, emocionesValoresMods, out var _);
		}

		public void SimularGlobal(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, EmocionesFemeninasValues? emocionesValoresMods, out ICalculoDeEstimuloCompleto faseTres)
		{
			CalculoDeEstimuloVisualResultado calculoDeEstimuloVisualResultado = new CalculoDeEstimuloVisualResultado();
			calculoDeEstimuloVisualResultado.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			EstimuloVisual estimuloVisual = new EstimuloVisual();
			estimuloVisual.tipoDeEstimulo = TipoDeEstimulo.visual;
			estimuloVisual.EstimuloSoloUsaPrioridadesFixed();
			estimuloVisual.AddParteEstimulada(estimulada);
			KeyValuePair<int, EstimuloVisual> item = new KeyValuePair<int, EstimuloVisual>((int)estimulante, estimuloVisual);
			PoblarConData(calculoDeEstimuloVisualResultado, item, datosDeUmbral, deltaTime, out intervalo, emocionesValoresMods, 1f, 1f, reusarEstimuloInstance: true);
			CalculoDeEstimuloVisualResultado calculoDeEstimuloVisualResultado2 = new CalculoDeEstimuloVisualResultado();
			calculoDeEstimuloVisualResultado2.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			EstimuloVisual estimuloVisual2 = new EstimuloVisual();
			estimuloVisual2.tipoDeEstimulo = TipoDeEstimulo.visual;
			estimuloVisual2.EstimuloSoloUsaPrioridadesFixed();
			estimuloVisual2.AddParteEstimulada(estimulada);
			KeyValuePair<int, EstimuloVisual> item2 = new KeyValuePair<int, EstimuloVisual>((int)estimulante, estimuloVisual2);
			PoblarConData(calculoDeEstimuloVisualResultado2, item2, datosDeUmbral, deltaTime, out var _, emocionesValoresMods, 0f, 0f, reusarEstimuloInstance: true);
			PostCalculoDeEstimulo(calculoDeEstimuloVisualResultado2);
			minGenerado = calculoDeEstimuloVisualResultado2.data.estado;
			CalculoDeEstimuloVisualResultado calculoDeEstimuloVisualResultado3 = (CalculoDeEstimuloVisualResultado)(faseTres = new CalculoDeEstimuloVisualResultado());
			calculoDeEstimuloVisualResultado3.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			EstimuloVisual estimuloVisual3 = new EstimuloVisual();
			estimuloVisual3.tipoDeEstimulo = TipoDeEstimulo.visual;
			estimuloVisual3.EstimuloSoloUsaPrioridadesFixed();
			estimuloVisual3.AddParteEstimulada(estimulada);
			KeyValuePair<int, EstimuloVisual> item3 = new KeyValuePair<int, EstimuloVisual>((int)estimulante, estimuloVisual3);
			PoblarConData(calculoDeEstimuloVisualResultado3, item3, datosDeUmbral, deltaTime, out var _, emocionesValoresMods, 1f, 1f, reusarEstimuloInstance: true);
			PostCalculoDeEstimulo(calculoDeEstimuloVisualResultado3);
			maxGenerado = calculoDeEstimuloVisualResultado3.data.estado;
		}

		private void PoblarConData(CalculoDeEstimuloVisualResultado data, KeyValuePair<int, EstimuloVisual> item, DatosDeUmbral datos, float deltaTime, out RangeValueV2 intervalo, EmocionesFemeninasValues? emocionesValoresMods, float? angleMod = null, float? distanceMod = null, bool reusarEstimuloInstance = false)
		{
			ParteQuePuedeEstimular key = (ParteQuePuedeEstimular)item.Key;
			EstimuloVisual value = item.Value;
			ParteDelCuerpoHumano parteEstimulada = value.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			if (value == null)
			{
				throw new ArgumentNullException("estimulo", "estimulo null reference.");
			}
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			float num = angleMod ?? Mathf.InverseLerp(90f, 20f, value.angleDesdePuntoVisual).OutPow(3f);
			float num2 = distanceMod ?? Mathf.InverseLerp(4f, 0.1f, value.distancia).OutPow(3f);
			float cambio = num * num2 * (value.outOfRange ? 0f : 1f);
			intervalo = datos.intervaloDeGeneracion;
			ValorModificable estimulacionGenerada = datos.estimulacionQueGenera;
			OnPreUmbralCalculo(key, parteEstimulada, value, ref cambio, ref intervalo, ref estimulacionGenerada, ref emocionesValoresMods);
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			try
			{
				UmbralBasico.TipoDeCambio tipoDeCambio = TipoDeCambioParaCalculo(data, key, parteEstimulada);
				estado = UmbralBasico.Calcular(cambio, deltaTime, tipoDeCambio, intervalo, estimulacionGenerada.total, datos.spotBonuses, datos.promedioMod, datos.modPorEncima, datos.modPorDebajo);
				float estimulacionGenerada2 = estado.estimulacionGeneradaEnFrame;
				OnPostUmbralCalculo(key, value, ref estimulacionGenerada2);
				estado.SetEstimulacionGeneradaEnFrame(estimulacionGenerada2);
				estado.SetEstimulacionGeneradaTotal(estimulacionGenerada2);
			}
			catch (Exception)
			{
				Debug.LogWarning("Error calculando UmbralBasico de caricias de emocion " + m_Emo.GetType().Name);
				throw;
			}
			if (!reusarEstimuloInstance)
			{
				value.CopiarA(data.estimulo, convinarPartesEstimuladas: false);
			}
			else
			{
				data.SetEstimuloInstance(value, null);
			}
			data.data.estimulanteParte = key;
			data.data.estado = estado;
			if (config.debugPrint)
			{
				MonoBehaviour.print(" su:" + cambio.ToString("0.0000") + " min:" + intervalo.min.ToString("0.0000") + " max:" + intervalo.max.ToString("0.0000") + " lada: " + parteEstimulada.ToString() + " " + estado.PrintStr());
			}
		}

		protected virtual UmbralBasico.TipoDeCambio TipoDeCambioParaCalculo(CalculoDeEstimuloVisualResultado data, ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada)
		{
			data.estimulo.SetTipoDeEstimuloVisual(parteEstimulante.ObtenerTipoDeEstimuloVisual());
			return data.estimulo.tipoDeEstimuloVisual switch
			{
				TipoDeEstimuloVisual.normal => UmbralBasico.TipoDeCambio.porSegundo, 
				TipoDeEstimuloVisual.fotografiada => UmbralBasico.TipoDeCambio.unico, 
				_ => throw new ArgumentOutOfRangeException(data.estimulo.tipoDeEstimuloVisual.ToString()), 
			};
		}

		protected sealed override void PoblarDataConItem(CalculoDeEstimuloVisualResultado data, KeyValuePair<int, EstimuloVisual> item, int index, float deltaTime, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> alldata)
		{
			data.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			PoblarConData(data, item, datosDeUmbral, deltaTime, out var _, null);
			bool haySignal = data.data.estado.estimulacionGeneradaEnFrame > 0f;
			float num = ((data.estimulanteParte != ParteQuePuedeEstimular.propSexToy) ? (bufferParaGenerarEstimulo * 2f) : 0f);
			if (num > 0f)
			{
				CalculoDeEstimuloEnFrame.ApplyBufferToEstimulado(ref haySignal, num, m_BufferedCoolDown, ref data.data.estado);
			}
		}

		protected override void OnDataGenerada(CalculoDeEstimuloVisualResultado data)
		{
		}

		protected sealed override void PostPoblarDataConItem(CalculoDeEstimuloVisualResultado data, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> allData)
		{
			TipoDeEstimuloVisual tipoDeEstimuloVisual = data.estimulanteParte.ObtenerTipoDeEstimuloVisual();
			data.estimulo.SetTipoDeEstimuloVisual(tipoDeEstimuloVisual);
			AlterarDataGenerada(data);
		}

		protected virtual void AlterarDataGenerada(CalculoDeEstimuloVisualResultado data)
		{
		}

		protected sealed override bool DataGeneradaEsValida(CalculoDeEstimuloVisualResultado data, int index)
		{
			return true;
		}

		protected sealed override float PreCalculoDeEstimulo(CalculoDeEstimuloVisualResultado data)
		{
			return data.data.estado.estimulacionGeneradaEnFrame;
		}

		protected override bool MaximoAlcanzado(CalculoDeEstimuloVisualResultado data, float valorDeEmovionActual, out float maxEmoValueDeGrupo)
		{
			ParteDelCuerpoHumano parte = data.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			ParteQuePuedeEstimular estimulanteParte = data.data.estimulanteParte;
			GrupoQueCompartenValores grupoQueCompartenValores = GrupoQueCompartenValores.f;
			GrupoQueCompartenValores estimulante = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				grupoQueCompartenValores = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			if ((bool)mapaDeParteEstimulanteGrupo)
			{
				estimulante = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(estimulanteParte);
			}
			maxEmoValueDeGrupo = 120f;
			if ((bool)maxEmocionValuePorGrupo)
			{
				maxEmoValueDeGrupo = maxEmocionValuePorGrupo[grupoQueCompartenValores].valor;
			}
			maxEmoValueDeGrupo *= maxEmocionValuePorGrupoMod;
			OnPreLimitarMaxEmocionValue(grupoQueCompartenValores, estimulante, estimulanteParte, data.estimulo, ref maxEmoValueDeGrupo);
			maxEmoValueDeGrupo = Mathf.Clamp(maxEmoValueDeGrupo, 0f, 120f);
			return valorDeEmovionActual > maxEmoValueDeGrupo;
		}

		protected sealed override float PostCalculoDeEstimulo(CalculoDeEstimuloVisualResultado data)
		{
			ParteDelCuerpoHumano parte = data.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			ParteQuePuedeEstimular estimulanteParte = data.data.estimulanteParte;
			GrupoQueCompartenValores parteEstimulada = GrupoQueCompartenValores.f;
			GrupoQueCompartenValores parteEstimulante = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				parteEstimulada = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			if ((bool)mapaDeParteEstimulanteGrupo)
			{
				parteEstimulante = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(estimulanteParte);
			}
			AplicarModificadoresDeGeneracion(data, parteEstimulada, parteEstimulante);
			return data.data.estado.estimulacionGeneradaEnFrame;
		}

		private void AplicarModificadoresDeGeneracion(CalculoDeEstimuloVisualResultado data, GrupoQueCompartenValores parteEstimulada, GrupoQueCompartenValores parteEstimulante)
		{
			if ((bool)modEstimuloGeneradoPorGrupoDeParteEstimulante)
			{
				float valor = modEstimuloGeneradoPorGrupoDeParteEstimulante[parteEstimulante].valor;
				data.data.estado.ModificarGenerado(valor);
			}
			if ((bool)modEstimuloGeneradoPorGrupoDeParteEstimulada)
			{
				float valor2 = modEstimuloGeneradoPorGrupoDeParteEstimulada[parteEstimulada].valor;
				data.data.estado.ModificarGenerado(valor2);
			}
		}

		protected sealed override float ModParaCambiarValorDeEmocionDespuesDeTiempo(CalculoDeEstimuloVisualResultado data)
		{
			switch (data.estimulanteParte)
			{
			case ParteQuePuedeEstimular.None:
			case ParteQuePuedeEstimular.noEspecificada:
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.manos:
			case ParteQuePuedeEstimular.pene:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.boca:
			case ParteQuePuedeEstimular.ojos:
			case ParteQuePuedeEstimular.semen:
			case ParteQuePuedeEstimular.dedo:
				return 1f;
			case ParteQuePuedeEstimular.propSexToy:
				return 0f;
			default:
				throw new ArgumentOutOfRangeException(data.estimulanteParte.ToString());
			}
		}

		protected override void AplicarMaxValueEmoMods(CalculoDeEstimuloVisualResultado data, bool maximoAlcanzado, float currentEmoValue, float maxEmoValueDeGrupo, out float modificadorDEmocionChange)
		{
			if (maximoAlcanzado)
			{
				modificadorDEmocionChange = 0f;
			}
			else
			{
				modificadorDEmocionChange = Mathf.InverseLerp(maxEmoValueDeGrupo, maxEmoValueDeGrupo * 0.9f, currentEmoValue).OutPow(3f);
			}
			data.data.estado.SetPostModificador(modificadorDEmocionChange);
		}

		protected abstract void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloVisual estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues? emocionesValoresMods);

		protected abstract void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloVisual estimulo, ref float estimulacionGenerada);

		protected abstract void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, ParteQuePuedeEstimular parteEstimulante, EstimuloVisual estimulo, ref float maxEmotionValue);

		public bool TryInstantiateCalculo(out ICalculoDeEstimuloVisual calculo)
		{
			CalculoDeEstimuloVisualResultado calculo2;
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
