using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos
{
	public abstract class CalculoDeEstimuloPorVerPartesMasculinas<TData> : CalculoDeEstimuloPor<TData, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual>, KeyValuePair<int, EstimuloVisual>, CalculoPorVerPartesMasculinasConfiguracion, VisionHaciaMainInFrame>, ICalculadorDeEstimuloVisual, ICalculadorDeEstimulo<ICalculoDeEstimuloVisual>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeEstimuloIgnoradorEnPartesHumanas, ICalculadorSimulable, ICalculadorDeEstimuloClasificable where TData : CalculoDeEstimuloVisualResultado, IClearable, new()
	{
		[SerializeField]
		private List<ParteDelCuerpoHumano> ignorarSiEstaViendo = new List<ParteDelCuerpoHumano>();

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastMaxEmocionValue;

		private static Comparison<TData> comparison;

		protected abstract PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana { get; }

		public sealed override DireccionDeEstimulo direccionDeEstimulo => DireccionDeEstimulo.dada;

		public sealed override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.visual;

		protected abstract float maxEmocionValuePorGrupoMod { get; }

		protected abstract PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo { get; }

		protected abstract FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada { get; }

		protected abstract DatosDeUmbral datosDeUmbral { get; }

		protected abstract FloatPorGrupoDicc maxEmocionValuePorGrupo { get; }

		[Obsolete("", true)]
		public ICalculoDeEstimuloVisual calculoMasFuerte => m_masFuerteGenerada;

		ICalculoDeEstimuloVisual ICalculadorDeEstimulo<ICalculoDeEstimuloVisual>.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(index);
		}

		ICalculoDeEstimuloVisual ICalculadorDeEstimulo<ICalculoDeEstimuloVisual>.GetCalculoEnFrame(int index)
		{
			return GetCalculoEnFrame(index);
		}

		public void IgnorarParteHumana(ParteDelCuerpoHumano parte, bool ignorar)
		{
			if (ignorar)
			{
				if (!ignorarSiEstaViendo.Contains(parte))
				{
					ignorarSiEstaViendo.Add(parte);
				}
			}
			else
			{
				while (ignorarSiEstaViendo.Contains(parte))
				{
					ignorarSiEstaViendo.Remove(parte);
				}
			}
		}

		protected sealed override bool ItemEsValido(KeyValuePair<int, EstimuloVisual> item, int index)
		{
			EstimuloVisual value = item.Value;
			if (ignorarSiEstaViendo.Contains(value.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana)))
			{
				return false;
			}
			return true;
		}

		[Obsolete("", true)]
		public void GetCalculosDelMasFuerteAlMasDebil(IList<ICalculoDeEstimuloVisual> resultado)
		{
			for (int i = 0; i < m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Count; i++)
			{
				resultado.Add(m_dataGeneradaConEstimuloMasFuerteAlMasDebil[i]);
			}
		}

		protected sealed override void SortMasFuerteAlMasDebil(List<TData> calculos)
		{
			if (comparison == null)
			{
				comparison = (TData a, TData b) => -1 * a.data.estado.estimulacionGeneradaEnFrame.CompareTo(b.data.estado.estimulacionGeneradaEnFrame);
			}
			calculos.Sort(comparison);
		}

		protected sealed override DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> GetEstimulosEnFrame(VisionHaciaMainInFrame collecor)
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
			TData val = new TData();
			val.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			EstimuloVisual estimuloVisual = new EstimuloVisual();
			estimuloVisual.tipoDeEstimulo = TipoDeEstimulo.visual;
			estimuloVisual.tipo = DireccionDeEstimulo.dada;
			estimuloVisual.EstimuloSoloUsaPrioridadesFixed();
			estimuloVisual.AddParteEstimulada(estimulada);
			KeyValuePair<int, EstimuloVisual> item = new KeyValuePair<int, EstimuloVisual>((int)estimulante, estimuloVisual);
			PoblarConData(val, item, datosDeUmbral, deltaTime, out intervalo, emocionesValoresMods, 1f, 1f, reusarEstimuloInstance: true);
			TData val2 = new TData();
			val2.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			EstimuloVisual estimuloVisual2 = new EstimuloVisual();
			estimuloVisual2.tipoDeEstimulo = TipoDeEstimulo.visual;
			estimuloVisual2.tipo = DireccionDeEstimulo.dada;
			estimuloVisual2.EstimuloSoloUsaPrioridadesFixed();
			estimuloVisual2.AddParteEstimulada(estimulada);
			KeyValuePair<int, EstimuloVisual> item2 = new KeyValuePair<int, EstimuloVisual>((int)estimulante, estimuloVisual2);
			PoblarConData(val2, item2, datosDeUmbral, deltaTime, out var _, emocionesValoresMods, 0f, 0f, reusarEstimuloInstance: true);
			PostCalculoDeEstimulo(val2);
			minGenerado = val2.data.estado;
			TData val3 = (TData)(faseTres = new TData());
			val3.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			EstimuloVisual estimuloVisual3 = new EstimuloVisual();
			estimuloVisual3.tipoDeEstimulo = TipoDeEstimulo.visual;
			estimuloVisual3.tipo = DireccionDeEstimulo.dada;
			estimuloVisual3.EstimuloSoloUsaPrioridadesFixed();
			estimuloVisual3.AddParteEstimulada(estimulada);
			KeyValuePair<int, EstimuloVisual> item3 = new KeyValuePair<int, EstimuloVisual>((int)estimulante, estimuloVisual3);
			PoblarConData(val3, item3, datosDeUmbral, deltaTime, out var _, emocionesValoresMods, 1f, 1f, reusarEstimuloInstance: true);
			PostCalculoDeEstimulo(val3);
			maxGenerado = val3.data.estado;
		}

		private void PoblarConData(TData data, KeyValuePair<int, EstimuloVisual> item, DatosDeUmbral datos, float deltaTime, out RangeValueV2 intervalo, EmocionesFemeninasValues? emocionesValoresMods, float? angleMod = null, float? distanceMod = null, bool reusarEstimuloInstance = false)
		{
			EstimuloVisual value = item.Value;
			ParteDelCuerpoHumano parteEstimulada = value.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			ParteQuePuedeEstimular key = (ParteQuePuedeEstimular)item.Key;
			if (value == null)
			{
				throw new ArgumentNullException("estimulo", "estimulo null reference.");
			}
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			float t = angleMod ?? Mathf.InverseLerp(90f, 20f, value.angleDesdePuntoVisual);
			float t2 = distanceMod ?? Mathf.InverseLerp(15f, 0.2f, value.distancia);
			t = Mathf.Lerp(0.333f, 1f, t);
			t2 = Mathf.Lerp(0.333f, 1f, t2);
			float cambio = t * t2;
			intervalo = datos.intervaloDeGeneracion;
			ValorModificable estimulacionGenerada = datos.estimulacionQueGenera;
			OnPreUmbralCalculo(key, parteEstimulada, value, ref cambio, ref intervalo, ref estimulacionGenerada, ref emocionesValoresMods);
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			try
			{
				estado = UmbralBasico.Calcular(cambio, deltaTime, UmbralBasico.TipoDeCambio.porSegundo, intervalo, estimulacionGenerada.total, datos.spotBonuses, datos.promedioMod, datos.modPorEncima, datos.modPorDebajo);
				float estimulacionGenerada2 = estado.estimulacionGeneradaEnFrame;
				OnPostUmbralCalculo(value, ref estimulacionGenerada2);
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

		protected sealed override void PoblarDataConItem(TData data, KeyValuePair<int, EstimuloVisual> item, int index, float deltaTime, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> allitems)
		{
			data.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			PoblarConData(data, item, datosDeUmbral, deltaTime, out var _, null);
		}

		protected override void OnDataGenerada(TData data)
		{
		}

		protected sealed override void PostPoblarDataConItem(TData data, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloVisual> allData)
		{
			TipoDeEstimuloVisual tipoDeEstimuloVisual = data.estimulanteParte.ObtenerTipoDeEstimuloVisual();
			data.estimulo.SetTipoDeEstimuloVisual(tipoDeEstimuloVisual);
			AlterarDataGenerada(data);
		}

		protected virtual void AlterarDataGenerada(TData data)
		{
		}

		protected sealed override bool DataGeneradaEsValida(TData data, int index)
		{
			return true;
		}

		protected sealed override float PreCalculoDeEstimulo(TData data)
		{
			return data.data.estado.estimulacionGeneradaEnFrame;
		}

		protected override bool MaximoAlcanzado(TData data, float valorDeEmovionActual, out float maxEmoValueDeGrupo)
		{
			ParteDelCuerpoHumano parte = data.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			GrupoQueCompartenValores grupoQueCompartenValores = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				grupoQueCompartenValores = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			m_lastMaxEmocionValue = 120f;
			if ((bool)maxEmocionValuePorGrupo)
			{
				m_lastMaxEmocionValue = maxEmocionValuePorGrupo[grupoQueCompartenValores].valor;
			}
			m_lastMaxEmocionValue *= maxEmocionValuePorGrupoMod;
			OnPreLimitarMaxEmocionValue(grupoQueCompartenValores, data.estimulo, ref m_lastMaxEmocionValue);
			maxEmoValueDeGrupo = (m_lastMaxEmocionValue = Mathf.Clamp(m_lastMaxEmocionValue, 0f, 120f));
			return valorDeEmovionActual > m_lastMaxEmocionValue;
		}

		protected sealed override float PostCalculoDeEstimulo(TData data)
		{
			ParteDelCuerpoHumano parte = data.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			GrupoQueCompartenValores parteEstimulada = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				parteEstimulada = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			AplicarModificadoresDeGeneracion(data, parteEstimulada);
			return data.data.estado.estimulacionGeneradaEnFrame;
		}

		private void AplicarModificadoresDeGeneracion(TData data, GrupoQueCompartenValores parteEstimulada)
		{
			if ((bool)modEstimuloGeneradoPorGrupoDeParteEstimulada)
			{
				float valor = modEstimuloGeneradoPorGrupoDeParteEstimulada[parteEstimulada].valor;
				data.data.estado.ModificarGenerado(valor);
			}
		}

		protected override void AplicarMaxValueEmoMods(TData data, bool maximoAlcanzado, float currentEmoValue, float maxEmoValueDeGrupo, out float modificadorDEmocionChange)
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

		protected abstract void OnPostUmbralCalculo(EstimuloVisual estimulo, ref float estimulacionGenerada);

		protected abstract void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, EstimuloVisual estimulo, ref float maxEmotionValue);

		public bool TryInstantiateCalculo(out ICalculoDeEstimuloVisual calculo)
		{
			TData calculo2;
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
