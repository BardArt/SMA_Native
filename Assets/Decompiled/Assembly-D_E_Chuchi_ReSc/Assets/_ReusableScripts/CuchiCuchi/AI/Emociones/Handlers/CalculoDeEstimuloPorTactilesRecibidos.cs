using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public abstract class CalculoDeEstimuloPorTactilesRecibidos<TData> : CalculoDeEstimuloPor<TData, DictionaryDeEstimulosTactiles, KeyValuePair<(int direccion, int estimulante), (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido))>, CalculoDeEstimuloPorCariciasConfig, TouchesByMainInFrame>, ICalculadorDeEstimuloTactil, ICalculadorDeEstimulo<ICalculoDeEstimuloTactil>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorArregladorDeInstanciasDeEstimulos<ICalculoDeEstimuloTactil>, ICalculadorDeEstimulo<CalculoDeEstimuloPorCariciasResultado>, ICalculadorSimulable, ICalculadorDeEstimuloClasificable where TData : CalculoDeEstimuloPorCariciasResultado, IClearable, new()
	{
		private SimplePoolDeClearables<EstimuloTactil> m_pool = new SimplePoolDeClearables<EstimuloTactil>();

		private SimplePoolDeClearables<EstimuloTactilDeSemen> m_poolSemen = new SimplePoolDeClearables<EstimuloTactilDeSemen>();

		private static Comparison<TData> comparison;

		protected bool suavizar = true;

		public bool aplicarModsDeIntercalos = true;

		[SerializeField]
		private BufferedCoolDown m_BufferedCoolDown = new BufferedCoolDown();

		protected abstract PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana { get; }

		public sealed override DireccionDeEstimulo direccionDeEstimulo => DireccionDeEstimulo.recibida;

		public sealed override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.tactil;

		[Obsolete("", true)]
		ICalculoDeEstimuloTactil ICalculadorDeEstimulo<ICalculoDeEstimuloTactil>.calculoMasFuerte => m_masFuerteGenerada;

		[Obsolete("", true)]
		CalculoDeEstimuloPorCariciasResultado ICalculadorDeEstimulo<CalculoDeEstimuloPorCariciasResultado>.calculoMasFuerte => m_masFuerteGenerada;

		[Obsolete("no tiene sentido si tiene direccionDeEstimulo como miembro, ademas los estimulos dados vienen con las partes invertidas, osea, los calculos no serian los correctos", true)]
		protected abstract bool estimuloEsValidoSiEsEstimuloDado { get; }

		protected abstract float bufferParaGenerarEstimulo { get; }

		protected abstract PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo { get; }

		protected abstract PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo { get; }

		protected abstract FloatPorGrupoDicc maxEmocionValuePorGrupo { get; }

		protected abstract FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulante { get; }

		protected abstract FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada { get; }

		protected abstract DatosDeUmbral datosDeUmbral { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Incremento { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Expancion { get; }

		ICalculoDeEstimuloTactil ICalculadorDeEstimulo<ICalculoDeEstimuloTactil>.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(index);
		}

		ICalculoDeEstimuloTactil ICalculadorDeEstimulo<ICalculoDeEstimuloTactil>.GetCalculoEnFrame(int index)
		{
			return GetCalculoEnFrame(index);
		}

		CalculoDeEstimuloPorCariciasResultado ICalculadorDeEstimulo<CalculoDeEstimuloPorCariciasResultado>.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(index);
		}

		CalculoDeEstimuloPorCariciasResultado ICalculadorDeEstimulo<CalculoDeEstimuloPorCariciasResultado>.GetCalculoEnFrame(int index)
		{
			return GetCalculoEnFrame(index);
		}

		protected override void OnPoolReturningItem(SimplePoolDeClearables<TData> pool, TData itemReturning)
		{
			base.OnPoolReturningItem(pool, itemReturning);
			PoolReturnItem(itemReturning.estimulo);
			if (itemReturning.estimuloInvertido != null)
			{
				PoolReturnItem(itemReturning.estimuloInvertido);
			}
			itemReturning.SetEstimuloInstance(null, null);
		}

		private void PoolReturnItem(EstimuloTactil estimulo)
		{
			if (estimulo is EstimuloTactilDeSemen item)
			{
				m_poolSemen.ReturnItem(item);
			}
			else
			{
				m_pool.ReturnItem(estimulo);
			}
		}

		protected EstimuloTactil ObtenerInstanciaDeEstimuloDesdePool(EstimuloTactil original)
		{
			if (original is EstimuloTactilDeSemen)
			{
				return m_poolSemen.GetItem();
			}
			return m_pool.GetItem();
		}

		[Obsolete("", true)]
		public void GetCalculosDelMasFuerteAlMasDebil(IList<ICalculoDeEstimuloTactil> resultado)
		{
			for (int i = 0; i < m_dataGeneradaConEstimuloMasFuerteAlMasDebil.Count; i++)
			{
				resultado.Add(m_dataGeneradaConEstimuloMasFuerteAlMasDebil[i]);
			}
		}

		public void GetCalculosDelMasFuerteAlMasDebil(IList<CalculoDeEstimuloPorCariciasResultado> resultado)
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

		protected virtual bool EstimuloEsValidoV2(ParteQuePuedeEstimular estimulanteParte, (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido)) par)
		{
			return par.original.tipo == direccionDeEstimulo;
		}

		protected sealed override DictionaryDeEstimulosTactiles GetEstimulosEnFrame(TouchesByMainInFrame collecor)
		{
			return m_EstimuloByMainInFrame.frameTouchesConPrioridad;
		}

		protected sealed override void OnOldDataCleared()
		{
		}

		protected sealed override bool ItemEsValido(KeyValuePair<(int direccion, int estimulante), (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido))> item, int index)
		{
			return EstimuloEsValidoV2((ParteQuePuedeEstimular)item.Key.estimulante, item.Value);
		}

		protected sealed override void PoblarDataConItem(TData data, KeyValuePair<(int direccion, int estimulante), (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido))> item, int index, float deltaTime, DictionaryDeEstimulosTactiles allItems)
		{
			data.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			PoblarConData(item, data, datosDeUmbral, allItems, deltaTime, out var _, null);
			bool haySignal = data.data.estado.estimulacionGeneradaEnFrame > 0f;
			float num = bufferParaGenerarEstimulo * 2f;
			if (num > 0f)
			{
				CalculoDeEstimuloEnFrame.ApplyBufferToEstimulado(ref haySignal, num, m_BufferedCoolDown, ref data.data.estado);
			}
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
			OnPreLimitarMaxEmocionValue(grupoQueCompartenValores, estimulante, estimulanteParte, data.estimulo, ref maxEmoValueDeGrupo);
			maxEmoValueDeGrupo = Mathf.Clamp(maxEmoValueDeGrupo, 0f, 120f);
			return valorDeEmovionActual > maxEmoValueDeGrupo;
		}

		protected sealed override float PostCalculoDeEstimulo(TData data)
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

		private void AplicarModificadoresDeGeneracion(TData data, GrupoQueCompartenValores parteEstimulada, GrupoQueCompartenValores parteEstimulante)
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

		public void SimularGlobal(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, EmocionesFemeninasValues? emocionesValoresMods, out ICalculoDeEstimuloCompleto faseTres)
		{
			SimularGlobal(estimulante, estimulada, deltaTime, out intervalo, out minGenerado, out maxGenerado, out var _, out var _, emocionesValoresMods, out faseTres);
		}

		public void SimularGlobal(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, out float maxEmoValue, out UmbralBasico.TipoDeCambio tipoDeCambio, EmocionesFemeninasValues? emocionesValoresMods)
		{
			SimularGlobal(estimulante, estimulada, deltaTime, out intervalo, out minGenerado, out maxGenerado, out maxEmoValue, out tipoDeCambio, emocionesValoresMods, out var _);
		}

		public void SimularGlobal(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, out float maxEmoValue, out UmbralBasico.TipoDeCambio tipoDeCambio, EmocionesFemeninasValues? emocionesValoresMods, out ICalculoDeEstimuloCompleto faseTres)
		{
			bool flag = suavizar;
			try
			{
				suavizar = false;
				TData val = new TData();
				val.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
				EstimuloTactil estimuloTactil = new EstimuloTactil();
				estimuloTactil.tipoDeEstimulo = TipoDeEstimulo.tactil;
				estimuloTactil.EstimuloSoloUsaPrioridadesFixed();
				estimuloTactil.AddParteEstimulada(estimulada);
				estimuloTactil.velocidadRelativaEmuladaMaxima = 1f;
				KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> keyValuePar = new KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>(((int)direccionDeEstimulo, (int)estimulante), (estimuloTactil, (null, 0)));
				PoblarConData(keyValuePar, val, datosDeUmbral, null, deltaTime, out intervalo, emocionesValoresMods, reusarEstimuloInstance: true);
				TData val2 = new TData();
				val2.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
				EstimuloTactil estimuloTactil2 = new EstimuloTactil();
				estimuloTactil2.tipoDeEstimulo = TipoDeEstimulo.tactil;
				estimuloTactil2.EstimuloSoloUsaPrioridadesFixed();
				estimuloTactil2.AddParteEstimulada(estimulada);
				estimuloTactil2.velocidadRelativaEmuladaMaxima = intervalo.min + 1E-05f;
				KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> keyValuePar2 = new KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>(((int)direccionDeEstimulo, (int)estimulante), (estimuloTactil2, (null, 0)));
				PoblarConData(keyValuePar2, val2, datosDeUmbral, null, deltaTime, out var _, emocionesValoresMods, reusarEstimuloInstance: true);
				PostCalculoDeEstimulo(val2);
				minGenerado = val2.data.estado;
				TData val3 = new TData();
				val3.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
				faseTres = val3;
				EstimuloTactil estimuloTactil3 = new EstimuloTactil();
				estimuloTactil3.tipoDeEstimulo = TipoDeEstimulo.tactil;
				estimuloTactil3.EstimuloSoloUsaPrioridadesFixed();
				estimuloTactil3.AddParteEstimulada(estimulada);
				estimuloTactil3.velocidadRelativaEmuladaMaxima = Mathf.Lerp(intervalo.min, intervalo.max, datosDeUmbral.promedioMod);
				KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))> keyValuePar3 = new KeyValuePair<(int, int), (EstimuloTactil, (EstimuloTactil, int))>(((int)direccionDeEstimulo, (int)estimulante), (estimuloTactil3, (null, 0)));
				PoblarConData(keyValuePar3, val3, datosDeUmbral, null, deltaTime, out var _, emocionesValoresMods, reusarEstimuloInstance: true);
				PostCalculoDeEstimulo(val3);
				maxGenerado = val3.data.estado;
				MaximoAlcanzado(val3, 1f, out maxEmoValue);
				tipoDeCambio = ObtenerTipoDeCambio();
			}
			finally
			{
				suavizar = flag;
			}
		}

		private void PoblarConData(KeyValuePair<(int direccion, int estimulante), (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido))> keyValuePar, TData resultado, DatosDeUmbral datos, DictionaryDeEstimulosTactiles allItems, float deltaTime, out RangeValueV2 intervalo, EmocionesFemeninasValues? emocionesValoresMods, bool reusarEstimuloInstance = false)
		{
			ParteQuePuedeEstimular item = (ParteQuePuedeEstimular)keyValuePar.Key.estimulante;
			ParteQuePuedeEstimular item2 = (ParteQuePuedeEstimular)keyValuePar.Value.Item2.estimulanteInvertido;
			EstimuloTactil item3 = keyValuePar.Value.original;
			EstimuloTactil item4 = keyValuePar.Value.Item2.invertido;
			ParteDelCuerpoHumano parteDelCuerpoHumano = ((!(item3 is EstimuloTactilDeSemen { penetrando: not null, penetrando: var penetrando })) ? item3.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana) : penetrando.Value);
			ParteDelCuerpoHumano overriding = ParteDelCuerpoHumano.pecho;
			if (item3.tieneCopiaInvertida && item4 != null)
			{
				overriding = item4.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			}
			if (item3 == null)
			{
				throw new ArgumentNullException("estimulo", "estimulo null reference.");
			}
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			GrupoQueCompartenValores g = GrupoQueCompartenValores.f;
			GrupoQueCompartenValores g2 = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				g = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parteDelCuerpoHumano);
			}
			if ((bool)mapaDeParteEstimulanteGrupo)
			{
				g2 = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(item);
			}
			float cambio = item3.velocidadRelativaEmuladaMaxima;
			if (suavizar)
			{
				SmoothFloatsV2 smoothDeParte = GetSmoothDeParte(item);
				smoothDeParte.Add(item3.velocidadRelativaEmuladaMaxima);
				cambio = smoothDeParte.suavizado;
			}
			intervalo = datos.intervaloDeGeneracion;
			ValorModificable estimulacionGenerada = datos.estimulacionQueGenera;
			if (aplicarModsDeIntercalos)
			{
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Incremento)
				{
					intervalo.Increase(modsDeIntervaloPorGrupoEstimulado_Incremento[g].valor);
				}
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Expancion)
				{
					intervalo.Expandir(modsDeIntervaloPorGrupoEstimulado_Expancion[g].valor);
				}
				if ((bool)modsDeIntervaloPorGrupoEstimulante_Incremento)
				{
					intervalo.Increase(modsDeIntervaloPorGrupoEstimulante_Incremento[g2].valor);
				}
				if ((bool)modsDeIntervaloPorGrupoEstimulante_Expancion)
				{
					intervalo.Expandir(modsDeIntervaloPorGrupoEstimulante_Expancion[g2].valor);
				}
			}
			OnPreUmbralCalculo(item, parteDelCuerpoHumano, item3, ref cambio, ref intervalo, ref estimulacionGenerada, ref emocionesValoresMods);
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			try
			{
				estado = UmbralBasico.Calcular(cambio, deltaTime, ObtenerTipoDeCambio(), intervalo, estimulacionGenerada.total, datos.spotBonuses, datos.promedioMod, datos.modPorEncima, datos.modPorDebajo);
				float estimulacionGenerada2 = estado.estimulacionGeneradaEnFrame;
				OnPostUmbralCalculo(item, item3, ref estimulacionGenerada2);
				estado.SetEstimulacionGeneradaEnFrame(estimulacionGenerada2);
				estado.SetEstimulacionGeneradaTotal(estimulacionGenerada2);
			}
			catch (Exception)
			{
				Debug.LogWarning("Error calculando UmbralBasico de caricias de emocion " + m_Emo.GetType().Name);
				throw;
			}
			EstimuloTactil estimuloTactil;
			EstimuloTactil estimuloTactil2;
			if (!reusarEstimuloInstance)
			{
				estimuloTactil = ObtenerInstanciaDeEstimuloDesdePool(item3);
				item3.CopiarA(estimuloTactil, convinarPartesEstimuladas: false);
				estimuloTactil.OverridePartePrincipalEstimulada(parteDelCuerpoHumano);
				if (item4 != null && item3.tieneCopiaInvertida)
				{
					estimuloTactil2 = ObtenerInstanciaDeEstimuloDesdePool(item4);
					item4.CopiarA(estimuloTactil2, convinarPartesEstimuladas: false);
					estimuloTactil2.OverridePartePrincipalEstimulada(overriding);
				}
				else
				{
					estimuloTactil2 = null;
				}
			}
			else
			{
				estimuloTactil = item3;
				estimuloTactil2 = item4;
			}
			resultado.SetEstimuloInstance(estimuloTactil, estimuloTactil2);
			resultado.data.estimulanteParte = item;
			resultado.data.estimulanteParteInvertido = item2;
			resultado.data.estado = estado;
			if (config.debugPrint)
			{
				MonoBehaviour.print("vel:" + item3.velocidadRelativaEmuladaMaxima.ToString("0.0000") + " su:" + cambio.ToString("0.0000") + " min:" + intervalo.min.ToString("0.0000") + " max:" + intervalo.max.ToString("0.0000") + " lada: " + parteDelCuerpoHumano.ToString() + "  lante: " + item.ToString() + " " + estado.PrintStr());
			}
		}

		protected abstract UmbralBasico.TipoDeCambio ObtenerTipoDeCambio();

		protected override void OnDataGenerada(TData data)
		{
		}

		protected override void PostPoblarDataConItem(TData data, DictionaryDeEstimulosTactiles allData)
		{
			TipoDeEstimuloTactil tipoDeEstimuloTactil = data.estimulo.ObtenerTipoDeEstimuloTactil(contextoDePrioridadDeParteHumana, data.data.estimulanteParte, esGolpe: false);
			data.estimulo.SetTipoDeEstimuloTactil(tipoDeEstimuloTactil);
			if (data.estimulo.tieneCopiaInvertida && data.estimuloInvertido != null)
			{
				data.estimuloInvertido.SetTipoDeEstimuloTactil(data.estimulo.tipoDeEstimuloTactil);
			}
			AlterarDataGenerada(data);
		}

		protected virtual void AlterarDataGenerada(TData data)
		{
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

		protected abstract void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloTactil estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues? emocionesValoresMods);

		protected abstract void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float estimulacionGenerada);

		protected abstract void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, ParteQuePuedeEstimular parteEstimulante, EstimuloTactil estimulo, ref float maxEmotionValue);

		public bool TryInstantiateCalculo(out ICalculoDeEstimuloTactil calculo)
		{
			TData calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
		}

		public bool TryInstantiateCalculo(out CalculoDeEstimuloPorCariciasResultado calculo)
		{
			TData calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
		}

		public void FixEstimulosInstancesTypes(ICalculoDeEstimuloTactil original, ICalculoDeEstimuloTactil instanciado)
		{
			if (original.estimulo != null && instanciado.estimulo != null && original.estimulo.GetType() != instanciado.estimulo.GetType())
			{
				PoolReturnItem(instanciado.estimulo);
				EstimuloTactil instance = ObtenerInstanciaDeEstimuloDesdePool(original.estimulo);
				EstimuloTactil estimuloInvertido = instanciado.estimuloInvertido;
				instanciado.FixEstimuloInstanceTypes(instance, estimuloInvertido);
			}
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
	public abstract class CalculoDeEstimuloPorTactilesRecibidos : CalculoDeEstimuloPorTactilesRecibidos<CalculoDeEstimuloPorCariciasResultado>, ICalculadorDeEstimuloIgnoradorEnPartesHumanas, ICalculadorDeEstimulo, IComponentAwakeable
	{
		[SerializeField]
		private List<ParteDelCuerpoHumano> ignorarSiEstaTocandoEn = new List<ParteDelCuerpoHumano>();

		public void IgnorarParteHumana(ParteDelCuerpoHumano parte, bool ignorar)
		{
			if (ignorar)
			{
				if (!ignorarSiEstaTocandoEn.Contains(parte))
				{
					ignorarSiEstaTocandoEn.Add(parte);
				}
			}
			else
			{
				while (ignorarSiEstaTocandoEn.Contains(parte))
				{
					ignorarSiEstaTocandoEn.Remove(parte);
				}
			}
		}

		protected override bool EstimuloEsValidoV2(ParteQuePuedeEstimular estimulanteParte, (EstimuloTactil original, (EstimuloTactil invertido, int estimulanteInvertido)) par)
		{
			if (!base.EstimuloEsValidoV2(estimulanteParte, par))
			{
				return false;
			}
			if (ignorarSiEstaTocandoEn.Contains(par.original.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana)))
			{
				return false;
			}
			return true;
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
