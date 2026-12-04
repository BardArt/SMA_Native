using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.Abstracts
{
	public abstract class CalculoDeEmocionesPorMovimientoDeBones : CalculoDeEstimuloPor<CalculoDeEmocionesPorMovimientoDeBonesResultado, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone>, KeyValuePair<int, EstimuloPorManipulacionDeBone>, CalculoDeEmocionesPorMovimientoDeBonesConfiguracion, MovimientosDeBonesByMainInFrame>, ICalculadorDeEstimuloDeMovimientoDeBones, ICalculadorDeEstimulo<ICalculoDeEstimuloPorMovimientoDeBones>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeEstimulo<CalculoDeEmocionesPorMovimientoDeBonesResultado>, ICalculadorDeEstimuloIgnoradorEnPartesHumanas
	{
		[SerializeField]
		private List<ParteDelCuerpoHumano> ignorarSiEstaEn = new List<ParteDelCuerpoHumano>();

		private static Comparison<CalculoDeEmocionesPorMovimientoDeBonesResultado> comparison;

		protected abstract PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana { get; }

		public sealed override DireccionDeEstimulo direccionDeEstimulo => DireccionDeEstimulo.recibida;

		protected abstract float maxEmocionValuePorGrupoMod { get; }

		protected abstract PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo { get; }

		protected abstract FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada { get; }

		protected abstract DatosDeUmbral datosDeUmbral { get; }

		protected abstract FloatPorGrupoDicc maxEmocionValuePorGrupo { get; }

		[Obsolete("", true)]
		public ICalculoDeEstimuloPorMovimientoDeBones calculoMasFuerte => m_masFuerteGenerada;

		[Obsolete("", true)]
		CalculoDeEmocionesPorMovimientoDeBonesResultado ICalculadorDeEstimulo<CalculoDeEmocionesPorMovimientoDeBonesResultado>.calculoMasFuerte => m_masFuerteGenerada;

		ICalculoDeEstimuloPorMovimientoDeBones ICalculadorDeEstimulo<ICalculoDeEstimuloPorMovimientoDeBones>.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(index);
		}

		ICalculoDeEstimuloPorMovimientoDeBones ICalculadorDeEstimulo<ICalculoDeEstimuloPorMovimientoDeBones>.GetCalculoEnFrame(int index)
		{
			return GetCalculoEnFrame(index);
		}

		public void IgnorarParteHumana(ParteDelCuerpoHumano parte, bool ignorar)
		{
			if (ignorar)
			{
				if (!ignorarSiEstaEn.Contains(parte))
				{
					ignorarSiEstaEn.Add(parte);
				}
			}
			else
			{
				while (ignorarSiEstaEn.Contains(parte))
				{
					ignorarSiEstaEn.Remove(parte);
				}
			}
		}

		protected sealed override bool ItemEsValido(KeyValuePair<int, EstimuloPorManipulacionDeBone> item, int index)
		{
			ParteQuePuedeEstimular key = (ParteQuePuedeEstimular)item.Key;
			if (key == ParteQuePuedeEstimular.None)
			{
				return false;
			}
			if (item.Value == null)
			{
				return false;
			}
			if (ignorarSiEstaEn.Contains(item.Value.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana)))
			{
				return false;
			}
			return EstimuloEsValido(key, item.Value);
		}

		protected virtual bool EstimuloEsValido(ParteQuePuedeEstimular estimulanteParte, EstimuloPorManipulacionDeBone estimulo)
		{
			return true;
		}

		[Obsolete("", true)]
		public void GetCalculosDelMasFuerteAlMasDebil(IList<ICalculoDeEstimuloPorMovimientoDeBones> resultado)
		{
			for (int i = 0; i < m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Count; i++)
			{
				resultado.Add(m_dataGeneradaConEstimuloMasFuerteAlMasDebil[i]);
			}
		}

		protected sealed override void SortMasFuerteAlMasDebil(List<CalculoDeEmocionesPorMovimientoDeBonesResultado> calculos)
		{
			if (comparison == null)
			{
				comparison = (CalculoDeEmocionesPorMovimientoDeBonesResultado a, CalculoDeEmocionesPorMovimientoDeBonesResultado b) => -1 * a.data.estado.estimulacionGeneradaEnFrame.CompareTo(b.data.estado.estimulacionGeneradaEnFrame);
			}
			calculos.Sort(comparison);
		}

		protected sealed override void OnOldDataCleared()
		{
		}

		protected sealed override void PoblarDataConItem(CalculoDeEmocionesPorMovimientoDeBonesResultado data, KeyValuePair<int, EstimuloPorManipulacionDeBone> item, int index, float deltaTime, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> alldata)
		{
			data.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			EstimuloPorManipulacionDeBone value = item.Value;
			ParteDelCuerpoHumano parteEstimulada = value.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			ParteQuePuedeEstimular key = (ParteQuePuedeEstimular)item.Key;
			DatosDeUmbral datosDeUmbral = this.datosDeUmbral;
			if (value == null)
			{
				throw new ArgumentNullException("estimulo", "estimulo null reference.");
			}
			if (datosDeUmbral == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			DatosDeUmbral datosDeUmbral2 = datosDeUmbral;
			float cambio = value.velocidadRelativaEmulada;
			RangeValueV2 intervalo = datosDeUmbral2.intervaloDeGeneracion;
			ValorModificable estimulacionGenerada = datosDeUmbral2.estimulacionQueGenera;
			OnPreUmbralCalculo(key, parteEstimulada, value, ref cambio, ref intervalo, ref estimulacionGenerada);
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			try
			{
				estado = UmbralBasico.Calcular(cambio, deltaTime, UmbralBasico.TipoDeCambio.unico, intervalo, estimulacionGenerada.total, datosDeUmbral2.spotBonuses, datosDeUmbral.promedioMod, datosDeUmbral.modPorEncima, datosDeUmbral.modPorDebajo);
				float estimulacionGenerada2 = estado.estimulacionGeneradaEnFrame;
				OnPostUmbralCalculo(key, value, ref estimulacionGenerada2);
				estado.SetEstimulacionGeneradaEnFrame(estimulacionGenerada2);
				estado.SetEstimulacionGeneradaTotal(estimulacionGenerada2);
			}
			catch (Exception)
			{
				Debug.LogWarning("Error calculando UmbralBasico de emocion " + m_Emo.GetType().Name);
				throw;
			}
			value.CopiarA(data.estimulo, convinarPartesEstimuladas: false);
			data.data.estimulanteParte = key;
			data.data.estado = estado;
			if (config.debugPrint)
			{
				MonoBehaviour.print(" su:" + cambio.ToString("0.0000") + " min:" + intervalo.min.ToString("0.0000") + " max:" + intervalo.max.ToString("0.0000") + " lada: " + parteEstimulada.ToString() + " " + estado.PrintStr());
			}
		}

		protected override void OnDataGenerada(CalculoDeEmocionesPorMovimientoDeBonesResultado data)
		{
		}

		protected sealed override void PostPoblarDataConItem(CalculoDeEmocionesPorMovimientoDeBonesResultado data, DiccionaryEnum<ParteQuePuedeEstimular, EstimuloPorManipulacionDeBone> allData)
		{
			AlterarDataGenerada(data);
		}

		protected virtual void AlterarDataGenerada(CalculoDeEmocionesPorMovimientoDeBonesResultado data)
		{
		}

		protected sealed override bool DataGeneradaEsValida(CalculoDeEmocionesPorMovimientoDeBonesResultado data, int index)
		{
			return true;
		}

		protected sealed override float PreCalculoDeEstimulo(CalculoDeEmocionesPorMovimientoDeBonesResultado data)
		{
			return data.data.estado.estimulacionGeneradaEnFrame;
		}

		protected override bool MaximoAlcanzado(CalculoDeEmocionesPorMovimientoDeBonesResultado data, float valorDeEmovionActual, out float maxEmoValueDeGrupo)
		{
			ParteDelCuerpoHumano parte = data.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			ParteQuePuedeEstimular estimulanteParte = data.data.estimulanteParte;
			GrupoQueCompartenValores grupoQueCompartenValores = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				grupoQueCompartenValores = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			maxEmoValueDeGrupo = 120f;
			if ((bool)maxEmocionValuePorGrupo)
			{
				maxEmoValueDeGrupo = maxEmocionValuePorGrupo[grupoQueCompartenValores].valor;
			}
			maxEmoValueDeGrupo *= maxEmocionValuePorGrupoMod;
			OnPreLimitarMaxEmocionValue(grupoQueCompartenValores, estimulanteParte, data.estimulo, ref maxEmoValueDeGrupo);
			maxEmoValueDeGrupo = Mathf.Clamp(maxEmoValueDeGrupo, 0f, 120f);
			return valorDeEmovionActual > maxEmoValueDeGrupo;
		}

		protected sealed override float PostCalculoDeEstimulo(CalculoDeEmocionesPorMovimientoDeBonesResultado data)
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

		private void AplicarModificadoresDeGeneracion(CalculoDeEmocionesPorMovimientoDeBonesResultado data, GrupoQueCompartenValores parteEstimulada)
		{
			if ((bool)modEstimuloGeneradoPorGrupoDeParteEstimulada)
			{
				data.data.estado.ModificarGenerado(modEstimuloGeneradoPorGrupoDeParteEstimulada[parteEstimulada].valor);
			}
		}

		protected override void AplicarMaxValueEmoMods(CalculoDeEmocionesPorMovimientoDeBonesResultado data, bool maximoAlcanzado, float currentEmoValue, float maxEmoValueDeGrupo, out float modificadorDEmocionChange)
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

		protected abstract void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloPorManipulacionDeBone estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada);

		protected abstract void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloPorManipulacionDeBone estimulo, ref float estimulacionGenerada);

		protected abstract void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, ParteQuePuedeEstimular parteEstimulante, EstimuloPorManipulacionDeBone estimulo, ref float maxEmotionValue);

		public bool TryInstantiateCalculo(out ICalculoDeEstimuloPorMovimientoDeBones calculo)
		{
			CalculoDeEmocionesPorMovimientoDeBonesResultado calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
		}
	}
}
