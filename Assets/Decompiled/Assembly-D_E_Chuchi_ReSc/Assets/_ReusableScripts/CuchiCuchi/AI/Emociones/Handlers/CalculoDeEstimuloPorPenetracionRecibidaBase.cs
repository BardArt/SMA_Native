using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public abstract class CalculoDeEstimuloPorPenetracionRecibidaBase<TData, TResult> : CalculoDeEstimuloEnFrame<CalculoDeEstimuloPorPenetracionConfig, PenetracionesByMainInFrame>, ICalculadorDeEstimuloCoital, ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>, ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable, ICalculadorDeEstimulo<CalculoDeEstimuloPorPenetracionHoleResultado>, ICalculadorDeEstimuloClasificable, ICalculadorSimulable, ICalculadorDeEstimuloOnCalculoCallbacksCoitales<CalculoDeEstimuloPorPenetracionHoleResultado>, ICalculadorDeEstimuloOnCalculoCallbacksCoitalProfundidad<CalculoDeEstimuloPorPenetracionHoleResultado>, ICalculadorDeEstimuloOnCalculoCallbacksCoitalPenetracion<CalculoDeEstimuloPorPenetracionHoleResultado>, ICalculadorDeEstimuloOnCalculoCallbacksCoitalAnchura<CalculoDeEstimuloPorPenetracionHoleResultado> where TData : CalculoDeEstimuloPorPenetracionHoleResultado, IClearable, new() where TResult : CalculoDeEstimuloPorPenetracionResultado<TData>, IClearable, new()
	{
		[Obsolete("", true)]
		private struct masFuerte
		{
			public ForcedUpdateId id;

			public CalculoDeEstimuloPorPenetracionHoleResultado valor;
		}

		[Obsolete("", true)]
		private masFuerte m_masFuerte;

		protected const int penetrationIndex = 1;

		[Header("Basica")]
		public bool aplicarModsDeIntervalos = true;

		[Obsolete("", true)]
		private List<ICalculoDeEstimuloCoitalHole> m_calculosTEMP = new List<ICalculoDeEstimuloCoitalHole>();

		[SerializeField]
		protected TResult m_Resultado = new TResult();

		public bool generar = true;

		public bool generarPorPenetracion = true;

		private List<PenetracionesByMainInFrame.Penetracion> m_PeneTemp = new List<PenetracionesByMainInFrame.Penetracion>();

		protected SimplePoolDeClearables<TData> m_pool = new SimplePoolDeClearables<TData>();

		protected List<TData> m_dataGenerada = new List<TData>();

		protected List<TData> m_dataNoGenerada = new List<TData>();

		protected List<TData> m_masFuerteAMasDebil = new List<TData>();

		[SerializeField]
		private BufferedCoolDown m_BufferedCoolDownDePenetracion = new BufferedCoolDown();

		private static Comparison<TData> comparison = (TData x, TData y) => y.estimuloGeneradoEnFrame.CompareTo(x.estimuloGeneradoEnFrame);

		public int cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil => m_masFuerteAMasDebil.Count;

		public int cantidadDeCalculosEnFrame => m_dataGenerada.Count;

		protected abstract PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana { get; }

		[Obsolete("", true)]
		public override bool puedeSerUsadoPorAI => true;

		public DireccionDeEstimulo direccionDeEstimulo => DireccionDeEstimulo.recibida;

		public override TipoDeEstimulo tipoDeEstimulo => TipoDeEstimulo.coital;

		[Obsolete("ahora todos los resultado y estados de resultados deben ser registrados", true)]
		public bool estimuloExisteEnFrame => m_Resultado.existeEstimulo;

		[Obsolete("", true)]
		public CalculoDeEstimuloPorPenetracionHoleResultado calculoMasFuerte
		{
			get
			{
				UpdateMasFuerte();
				return m_masFuerte.valor;
			}
		}

		[Obsolete("", true)]
		public ICalculoDeEstimulo calculoMasFuerteBase => calculoMasFuerte;

		[Obsolete("", true)]
		ICalculoDeEstimuloCoitalHole ICalculadorDeEstimulo<ICalculoDeEstimuloCoitalHole>.calculoMasFuerte
		{
			get
			{
				UpdateMasFuerte();
				return m_masFuerte.valor;
			}
		}

		[Obsolete("", true)]
		CalculoDeEstimuloPorPenetracionHoleResultado ICalculadorDeEstimulo<CalculoDeEstimuloPorPenetracionHoleResultado>.calculoMasFuerte
		{
			get
			{
				UpdateMasFuerte();
				return m_masFuerte.valor;
			}
		}

		protected abstract DatosDeUmbral datosDeUmbralPenetracion { get; }

		protected abstract FloatPorGrupoDicc maxEmocionValuePorGrupo { get; }

		protected abstract PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo { get; }

		protected abstract PartesEstimulantePorGrupo mapaDeParteEstimulanteGrupo { get; }

		protected abstract FloatPorGrupoDicc parteEstimulante_EmocionGeneradaModPorGrupo { get; }

		protected abstract FloatPorGrupoDicc parteEstimulada_EmocionGeneradaModPorGrupo { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Incremento_Velocidad { get; }

		protected abstract FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulado_Expancion_Velocidad { get; }

		[Obsolete("realisticamente, con lo q seeste penetrando no deberia modificar los intervalos", true)]
		protected FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Incremento => null;

		[Obsolete("realisticamente, con lo q seeste penetrando no deberia modificar los intervalos", true)]
		protected FloatPorGrupoDicc modsDeIntervaloPorGrupoEstimulante_Expancion => null;

		public TResult resultado => m_Resultado;

		public List<TData> dataGenerada => m_dataGenerada;

		public List<TData> masFuerteAMasDebil => m_masFuerteAMasDebil;

		protected abstract float bufferParaGenerarEstimuloPorPenetracion { get; }

		public bool esGolpe => false;

		public event CalculadorOnCalculadoCallbacksHandler<CalculoDeEstimuloPorPenetracionHoleResultado> calculadoDeEstimulo;

		public event CalculadorOnCalculadoCallbacksHandler<CalculoDeEstimuloPorPenetracionHoleResultado> calculadoDeEstimuloPorProfundidad;

		public event CalculadorOnCalculadoTotalCallbacksHandler calculadoTotalDeFramePorProfundidad;

		public event CalculadorOnCalculadoCallbacksHandler<CalculoDeEstimuloPorPenetracionHoleResultado> calculadoDeEstimuloPorPenetracion;

		public event CalculadorOnCalculadoTotalCallbacksHandler calculadoTotalDeFramePorPenetracion;

		public event CalculadorOnCalculadoCallbacksHandler<CalculoDeEstimuloPorPenetracionHoleResultado> calculadoDeEstimuloPorAnchura;

		public event CalculadorOnCalculadoTotalCallbacksHandler calculadoTotalDeFramePorAnchura;

		public ICalculoDeEstimulo GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(int index)
		{
			return m_masFuerteAMasDebil[index];
		}

		public ICalculoDeEstimulo GetCalculoEnFrameBase(int index)
		{
			return m_dataGenerada[index];
		}

		public ICalculoDeEstimuloCoitalHole GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return m_masFuerteAMasDebil[index];
		}

		public ICalculoDeEstimuloCoitalHole GetCalculoEnFrame(int index)
		{
			return m_dataGenerada[index];
		}

		CalculoDeEstimuloPorPenetracionHoleResultado ICalculadorDeEstimulo<CalculoDeEstimuloPorPenetracionHoleResultado>.GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index)
		{
			return m_masFuerteAMasDebil[index];
		}

		CalculoDeEstimuloPorPenetracionHoleResultado ICalculadorDeEstimulo<CalculoDeEstimuloPorPenetracionHoleResultado>.GetCalculoEnFrame(int index)
		{
			return m_dataGenerada[index];
		}

		public bool TryInstantiateCalculo(out CalculoDeEstimuloPorPenetracionHoleResultado calculo)
		{
			calculo = new CalculoDeEstimuloPorPenetracionHoleResultado();
			return true;
		}

		public bool TryInstantiateCalculoBase(out ICalculoDeEstimulo calculo)
		{
			ICalculoDeEstimuloCoitalHole calculo2;
			bool result = TryInstantiateCalculo(out calculo2);
			calculo = calculo2;
			return result;
		}

		public bool TryInstantiateCalculo(out ICalculoDeEstimuloCoitalHole calculo)
		{
			calculo = new CalculoDeEstimuloPorPenetracionHoleResultado();
			return true;
		}

		[Obsolete("", true)]
		ICalculoDeEstimuloCoital ICalculadorDeEstimuloCoital.GetCalculos()
		{
			return m_Resultado;
		}

		[Obsolete("", true)]
		private void UpdateMasFuerte()
		{
			if (!m_masFuerte.id.IsCurrent())
			{
				this.GetMasFuerte(out var masFuerte, m_calculosTEMP);
				m_masFuerte.valor = (CalculoDeEstimuloPorPenetracionHoleResultado)masFuerte;
				for (int i = 0; i < m_calculosTEMP.Count; i++)
				{
					m_masFuerteAMasDebil.Add((TData)m_calculosTEMP[i]);
				}
				m_masFuerte.id = ForcedUpdateId.current;
			}
		}

		[Obsolete("", true)]
		public void GetCalculosDelMasFuerteAlMasDebil(IList<CalculoDeEstimuloPorPenetracionHoleResultado> resultado)
		{
			for (int i = 0; i < m_masFuerteAMasDebil.Count; i++)
			{
				resultado.Add(m_masFuerteAMasDebil[i]);
			}
		}

		[Obsolete("", true)]
		public void GetCalculosDelMasFuerteAlMasDebil(IList<ICalculoDeEstimuloCoitalHole> resultado)
		{
			for (int i = 0; i < m_masFuerteAMasDebil.Count; i++)
			{
				resultado.Add(m_masFuerteAMasDebil[i]);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			ClearOldData();
		}

		protected sealed override void Updating(float deltaTime)
		{
			ClearOldData();
		}

		protected sealed override void DoUpdate(ref float generadoNoLimitado, ref float generadoLimitado, ref float cambiarValorDeEmocionDespuesDeTiempoMod, float deltaTime)
		{
			if (!m_EstimuloByMainInFrame.estimulosInFrame || !generar)
			{
				return;
			}
			try
			{
				m_EstimuloByMainInFrame.ObtenerPenetraciones(m_PeneTemp);
				GenerarData(m_PeneTemp, deltaTime);
				Calcular(out generadoNoLimitado, out generadoLimitado, out var porPenetracionNoLimitado, out var porPenetracionLimitado, out var porProfundidadNoLimitado, out var porProfundidadLimitado, out var porAnchuraNoLimitado, out var porAnchuraLimitado);
				this.calculadoTotalDeFramePorPenetracion?.Invoke(porPenetracionNoLimitado, porPenetracionLimitado, this);
				this.calculadoTotalDeFramePorProfundidad?.Invoke(porProfundidadNoLimitado, porProfundidadLimitado, this);
				this.calculadoTotalDeFramePorAnchura?.Invoke(porAnchuraNoLimitado, porAnchuraLimitado, this);
			}
			finally
			{
				m_PeneTemp.Clear();
			}
		}

		protected abstract bool ItemEsValido(PenetracionesByMainInFrame.Penetracion item, int index);

		private void ClearOldData()
		{
			m_Resultado.Clear();
			m_Resultado.Poblar(m_Emo, this, TipoDeCalculoDeEstimulo.frame);
			if (m_dataGenerada.Count > 0)
			{
				m_masFuerteAMasDebil.Clear();
			}
			for (int i = 0; i < m_dataGenerada.Count; i++)
			{
				m_pool.ReturnItem(m_dataGenerada[i]);
			}
			for (int j = 0; j < m_dataNoGenerada.Count; j++)
			{
				m_pool.ReturnItem(m_dataNoGenerada[j]);
			}
			if (m_dataGenerada.Count > 0)
			{
				m_dataGenerada.Clear();
			}
			if (m_dataNoGenerada.Count > 0)
			{
				m_dataNoGenerada.Clear();
			}
		}

		private void GenerarData(IList<PenetracionesByMainInFrame.Penetracion> penetraciones, float deltaTime)
		{
			for (int i = 0; i < penetraciones.Count; i++)
			{
				PenetracionesByMainInFrame.Penetracion penetracion = penetraciones[i];
				if (!ItemEsValido(penetracion, i))
				{
					continue;
				}
				TData item = m_pool.GetItem();
				item.Poblar(m_Emo, this);
				item.data.tipo = TipoDeCalculoDeEstimulo.frame;
				bool num = PoblarConData(penetracion, item, deltaTime);
				PostPoblarDataConItem(item, penetraciones);
				float num2 = 0f;
				if (item.data.penetracion.rango != UmbralBasico.RangoEstado.sinEstimulo)
				{
					num2 = item.data.penetracion.estimulacionGeneradaEnFrame;
					this.calculadoDeEstimuloPorPenetracion?.Invoke(item, num2, this);
				}
				float num3 = 0f;
				if (item.data.profundidad.rango != UmbralBasico.RangoEstado.sinEstimulo)
				{
					num3 = item.data.profundidad.estimulacionGeneradaEnFrame;
					this.calculadoDeEstimuloPorProfundidad?.Invoke(item, num3, this);
				}
				float num4 = 0f;
				if (item.data.anchura.rango != UmbralBasico.RangoEstado.sinEstimulo)
				{
					num4 = item.data.anchura.estimulacionGeneradaEnFrame;
					this.calculadoDeEstimuloPorAnchura?.Invoke(item, num4, this);
				}
				float num5 = 0f;
				if (item.data.anchura.rango != UmbralBasico.RangoEstado.sinEstimulo || item.data.apertura.rango != UmbralBasico.RangoEstado.sinEstimulo || item.data.movimiento.rango != UmbralBasico.RangoEstado.sinEstimulo || item.data.penetracion.rango != UmbralBasico.RangoEstado.sinEstimulo || item.data.profundidad.rango != UmbralBasico.RangoEstado.sinEstimulo)
				{
					num5 += num4;
					num5 += item.data.apertura.estimulacionGeneradaEnFrame;
					num5 += item.data.movimiento.estimulacionGeneradaEnFrame;
					num5 += num2;
					num5 += num3;
					this.calculadoDeEstimulo?.Invoke(item, num5, this);
				}
				if (!num)
				{
					m_dataNoGenerada.Add(item);
					continue;
				}
				m_dataGenerada.Add(item);
				m_Resultado.PoblarAdd(item, contextoDePrioridadDeParteHumana);
				if (num5 > 0f)
				{
					m_masFuerteAMasDebil.Add(item);
				}
			}
			m_masFuerteAMasDebil.Sort(comparison);
		}

		private bool PoblarConData(PenetracionesByMainInFrame.Penetracion penetracion, TData resultado, float deltaTime)
		{
			ParteQuePuedeEstimular estimulanteParte = penetracion.estimulanteParte;
			ParteDelCuerpoHumano parte = penetracion.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
			if (penetracion.estimulo == null)
			{
				throw new ArgumentNullException("estimulo", "estimulo null reference.");
			}
			GrupoQueCompartenValores grupoDeParte = GrupoQueCompartenValores.f;
			GrupoQueCompartenValores grupoDeParteEstimulante = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				grupoDeParte = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			if ((bool)mapaDeParteEstimulanteGrupo)
			{
				grupoDeParteEstimulante = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(estimulanteParte);
			}
			resultado.data.estimulanteParte = estimulanteParte;
			penetracion.estimulo.CopiarA(resultado.estimulo, convinarPartesEstimuladas: false);
			if (penetracion.estimulo.tieneCopiaInvertida && penetracion.estimuloInverted != null && resultado.estimuloInvertido != null)
			{
				resultado.data.estimulanteParteInvertido = penetracion.estimulanteParteInvertida;
				penetracion.estimuloInverted.CopiarA(resultado.estimuloInvertido, convinarPartesEstimuladas: false);
			}
			return PoblarConData(grupoDeParte, grupoDeParteEstimulante, deltaTime, penetracion, resultado);
		}

		private void PostPoblarDataConItem(TData data, IList<PenetracionesByMainInFrame.Penetracion> allData)
		{
			TipoDeEstimuloCoital tipoDeEstimuloCoital = data.data.estimulanteParte.ObtenerTipoDeEstimuloCoital();
			data.estimulo.tipoDeEstimuloCoital = tipoDeEstimuloCoital;
			if (data.estimulo.tieneCopiaInvertida && data.estimuloInvertido != null)
			{
				data.estimuloInvertido.tipoDeEstimuloCoital = tipoDeEstimuloCoital;
			}
			if (data.estimulo.penetradoPor is IPenetrableProp penetrableProp)
			{
				data.estimulo.tipoDeProp = penetrableProp.tipoDeProp;
			}
			AlterarDataGenerada(data);
		}

		protected virtual void AlterarDataGenerada(TData data)
		{
		}

		private void Calcular(out float generadoNoLimitado, out float generadoLimitado, out float porPenetracionNoLimitado, out float porPenetracionLimitado, out float porProfundidadNoLimitado, out float porProfundidadLimitado, out float porAnchuraNoLimitado, out float porAnchuraLimitado)
		{
			porPenetracionNoLimitado = (porPenetracionLimitado = 0f);
			porProfundidadNoLimitado = (porProfundidadLimitado = 0f);
			porAnchuraNoLimitado = (porAnchuraLimitado = 0f);
			generadoNoLimitado = (generadoLimitado = 0f);
			float total = m_Emo.value.total;
			for (int i = 0; i < m_dataGenerada.Count; i++)
			{
				TData val = m_dataGenerada[i];
				ParteDelCuerpoHumano parte = val.estimulo.PartePrincipalEstimulada(contextoDePrioridadDeParteHumana);
				ParteQuePuedeEstimular estimulanteParte = val.data.estimulanteParte;
				GrupoQueCompartenValores grupoDeParte = GrupoQueCompartenValores.f;
				GrupoQueCompartenValores grupoDeParteEstimulante = GrupoQueCompartenValores.f;
				if ((bool)mapaDeParteHumanaEstimuladaGrupo)
				{
					grupoDeParte = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
				}
				if ((bool)mapaDeParteEstimulanteGrupo)
				{
					grupoDeParteEstimulante = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(estimulanteParte);
				}
				float num = CalcularSubResultado(grupoDeParte, grupoDeParteEstimulante, val);
				float estimulacionGeneradaEnFrame = val.data.penetracion.estimulacionGeneradaEnFrame;
				float estimulacionGeneradaEnFrame2 = val.data.profundidad.estimulacionGeneradaEnFrame;
				float estimulacionGeneradaEnFrame3 = val.data.anchura.estimulacionGeneradaEnFrame;
				porPenetracionNoLimitado += estimulacionGeneradaEnFrame;
				porProfundidadNoLimitado += estimulacionGeneradaEnFrame2;
				porAnchuraNoLimitado += estimulacionGeneradaEnFrame3;
				generadoNoLimitado += num;
				if (MaximoAlcanzado(val, grupoDeParte, grupoDeParteEstimulante, val.estimulo, total, out var maxEmoValueDeGrupo))
				{
					val.data.penetracion.SetPostModificador(0f);
					val.data.apertura.SetPostModificador(0f);
					val.data.movimiento.SetPostModificador(0f);
					val.data.profundidad.SetPostModificador(0f);
					val.data.anchura.SetPostModificador(0f);
					continue;
				}
				float postModificador = Mathf.InverseLerp(maxEmoValueDeGrupo, maxEmoValueDeGrupo * 0.9f, total);
				val.data.penetracion.SetPostModificador(postModificador);
				val.data.apertura.SetPostModificador(postModificador);
				val.data.movimiento.SetPostModificador(postModificador);
				val.data.profundidad.SetPostModificador(postModificador);
				val.data.anchura.SetPostModificador(postModificador);
				generadoLimitado += num;
				porPenetracionLimitado += estimulacionGeneradaEnFrame;
				porProfundidadLimitado += estimulacionGeneradaEnFrame2;
				porAnchuraLimitado += estimulacionGeneradaEnFrame3;
			}
		}

		protected virtual bool MaximoAlcanzado(TData data, GrupoQueCompartenValores grupoDeParte, GrupoQueCompartenValores grupoDeParteEstimulante, EstimuloPenetrante estimulo, float valorDeEmovionActual, out float maxEmoValueDeGrupo)
		{
			return MaximoAlcanzado(grupoDeParte, grupoDeParteEstimulante, estimulo, valorDeEmovionActual, out maxEmoValueDeGrupo);
		}

		protected bool MaximoAlcanzado(GrupoQueCompartenValores grupoDeParte, GrupoQueCompartenValores grupoDeParteEstimulante, EstimuloPenetrante estimulo, float valorDeEmovionActual, out float maxEmoValueDeGrupo)
		{
			maxEmoValueDeGrupo = 120f;
			if ((bool)maxEmocionValuePorGrupo)
			{
				maxEmoValueDeGrupo = maxEmocionValuePorGrupo[grupoDeParte].valor;
			}
			OnPreLimitarMaxEmocionValue(grupoDeParte, grupoDeParteEstimulante, estimulo, ref maxEmoValueDeGrupo);
			maxEmoValueDeGrupo = Mathf.Clamp(maxEmoValueDeGrupo, 0f, 120f);
			return valorDeEmovionActual > maxEmoValueDeGrupo;
		}

		protected virtual float CalcularSubResultado(GrupoQueCompartenValores grupoDeParte, GrupoQueCompartenValores grupoDeParteEstimulante, TData d)
		{
			return 0f + CalcularDeEstado(grupoDeParte, grupoDeParteEstimulante, ref d.data.penetracion);
		}

		protected float CalcularDeEstado(GrupoQueCompartenValores estimuladoGrupo, GrupoQueCompartenValores estimulanteGrupo, ref UmbralBasico.Estado estado)
		{
			if (estado.estimulacionGeneradaEnFrame <= 0f)
			{
				return 0f;
			}
			AplicarModificadoresDeGeneracion(ref estado, estimuladoGrupo, estimulanteGrupo);
			return estado.estimulacionGeneradaEnFrame;
		}

		protected void AplicarModificadoresDeGeneracion(ref UmbralBasico.Estado estado, GrupoQueCompartenValores parteEstimulada, GrupoQueCompartenValores parteEstimulante)
		{
			if ((bool)parteEstimulante_EmocionGeneradaModPorGrupo)
			{
				estado.ModificarGenerado(parteEstimulante_EmocionGeneradaModPorGrupo[parteEstimulante].valor);
			}
			if ((bool)parteEstimulada_EmocionGeneradaModPorGrupo)
			{
				estado.ModificarGenerado(parteEstimulada_EmocionGeneradaModPorGrupo[parteEstimulada].valor);
			}
		}

		protected virtual bool PoblarConData(GrupoQueCompartenValores grupoDeParte, GrupoQueCompartenValores grupoDeParteEstimulante, float deltaTime, PenetracionesByMainInFrame.Penetracion penetracion, TData resultado)
		{
			if (generarPorPenetracion)
			{
				EmocionesFemeninasValues emocionesValoresMods = default(EmocionesFemeninasValues);
				RangeValueV2 intervalo;
				bool haySignal = PoblarPenetracionData(grupoDeParte, deltaTime, penetracion, ref resultado.data.penetracion, out intervalo, datosDeUmbralPenetracion, ref emocionesValoresMods);
				float num = bufferParaGenerarEstimuloPorPenetracion * 2f;
				if (num > 0f)
				{
					CalculoDeEstimuloEnFrame.ApplyBufferToEstimulado(ref haySignal, num, m_BufferedCoolDownDePenetracion, ref resultado.data.profundidad);
				}
				return haySignal;
			}
			return false;
		}

		public RangeValueV2 ObtenerRangoDeMotion(FemalePenetracionTipo tipo, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			SimularPenetracion(tipo, 1f, out var intervalo, ref emocionesValoresMods);
			return intervalo;
		}

		public void SimularPenetracion(FemalePenetracionTipo tipo, float timeSpanSeconds, out RangeValueV2 intervalo, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			bool debugPrint = config.debugPrint;
			if (!config.debugPrintSimulated)
			{
				config.debugPrint = false;
			}
			ParteDelCuerpoHumano parte = tipo switch
			{
				FemalePenetracionTipo.anus => ParteDelCuerpoHumano.ano, 
				FemalePenetracionTipo.vag => ParteDelCuerpoHumano.vag, 
				FemalePenetracionTipo.facial => ParteDelCuerpoHumano.bocaInterno, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			GrupoQueCompartenValores estimuladoGrupo = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				estimuladoGrupo = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			PenetracionesByMainInFrame.Penetracion penetracion = new PenetracionesByMainInFrame.Penetracion(esSimulacionInstance: true);
			penetracion.tipo = tipo;
			EstimuloPenetrante estimuloPenetrante = new EstimuloPenetrante();
			estimuloPenetrante.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante.tipoDeEstimulo = TipoDeEstimulo.coital;
			penetracion.SetEstimuloInstance(estimuloPenetrante, null, ParteQuePuedeEstimular.None, ParteQuePuedeEstimular.None);
			estimuloPenetrante.AddParteEstimulada(parte);
			estimuloPenetrante.velocidadDeCambios = new PenetrationInfoLocal
			{
				profundidadHoleLocal = 1f,
				profundidadPeneLocal = 1f
			};
			estimuloPenetrante.tipo = DireccionDeEstimulo.recibida;
			estimuloPenetrante.tipoDeEstimuloCoital = TipoDeEstimuloCoital.conPene;
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			PoblarPenetracionData(estimuladoGrupo, timeSpanSeconds, penetracion, ref estado, out intervalo, datosDeUmbralPenetracion, ref emocionesValoresMods, suavizar: false);
			config.debugPrint = debugPrint;
		}

		public void SimularGlobal(ParteQuePuedeEstimular estimulante, ParteDelCuerpoHumano estimulada, float deltaTime, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, EmocionesFemeninasValues? emocionesValoresMods, out ICalculoDeEstimuloCompleto faseTres)
		{
			FemalePenetracionTipo femalePenetracionTipo = estimulada switch
			{
				ParteDelCuerpoHumano.ano => FemalePenetracionTipo.anus, 
				ParteDelCuerpoHumano.vag => FemalePenetracionTipo.vag, 
				ParteDelCuerpoHumano.bocaInterno => FemalePenetracionTipo.facial, 
				_ => throw new ArgumentOutOfRangeException(estimulada.ToString()), 
			};
			EmocionesFemeninasValues emocionesValoresMods2 = emocionesValoresMods ?? m_emocionesDeOwner.ObtenerModsFemeninos();
			SimularPenetracion(estimulante, femalePenetracionTipo, deltaTime, out intervalo, out minGenerado, out maxGenerado, out var _, ref emocionesValoresMods2, out var penetracion);
			TData data = (TData)(faseTres = m_pool.GetItem());
			PoblarConData(penetracion, data, deltaTime);
			PostPoblarDataConItem(data, null);
		}

		public void SimularPenetracion(ParteQuePuedeEstimular estimulante, FemalePenetracionTipo tipo, float timeSpanSeconds, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, out float maxEmoValue, ref EmocionesFemeninasValues emocionesValoresMods)
		{
			SimularPenetracion(estimulante, tipo, timeSpanSeconds, out intervalo, out minGenerado, out maxGenerado, out maxEmoValue, ref emocionesValoresMods, out var _);
		}

		public void SimularPenetracion(ParteQuePuedeEstimular estimulante, FemalePenetracionTipo tipo, float timeSpanSeconds, out RangeValueV2 intervalo, out UmbralBasico.Estado minGenerado, out UmbralBasico.Estado maxGenerado, out float maxEmoValue, ref EmocionesFemeninasValues emocionesValoresMods, out PenetracionesByMainInFrame.Penetracion penetracion)
		{
			bool debugPrint = config.debugPrint;
			if (!config.debugPrintSimulated)
			{
				config.debugPrint = false;
			}
			ParteDelCuerpoHumano parte = tipo switch
			{
				FemalePenetracionTipo.anus => ParteDelCuerpoHumano.ano, 
				FemalePenetracionTipo.vag => ParteDelCuerpoHumano.vag, 
				FemalePenetracionTipo.facial => ParteDelCuerpoHumano.bocaInterno, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			GrupoQueCompartenValores grupoQueCompartenValores = GrupoQueCompartenValores.f;
			GrupoQueCompartenValores grupoQueCompartenValores2 = GrupoQueCompartenValores.f;
			if ((bool)mapaDeParteHumanaEstimuladaGrupo)
			{
				grupoQueCompartenValores = mapaDeParteHumanaEstimuladaGrupo.GetGrupoDeParte(parte);
			}
			if ((bool)mapaDeParteEstimulanteGrupo)
			{
				grupoQueCompartenValores2 = mapaDeParteEstimulanteGrupo.GetGrupoDeParte(estimulante);
			}
			penetracion = new PenetracionesByMainInFrame.Penetracion(esSimulacionInstance: true);
			penetracion.tipo = tipo;
			EstimuloPenetrante estimuloPenetrante = new EstimuloPenetrante();
			estimuloPenetrante.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante.tipoDeEstimulo = TipoDeEstimulo.coital;
			penetracion.SetEstimuloInstance(estimuloPenetrante, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante.AddParteEstimulada(parte);
			estimuloPenetrante.velocidadDeCambios = new PenetrationInfoLocal
			{
				profundidadHoleLocal = 1f,
				profundidadPeneLocal = 1f
			};
			UmbralBasico.Estado estado = default(UmbralBasico.Estado);
			PoblarPenetracionData(grupoQueCompartenValores, timeSpanSeconds, penetracion, ref estado, out intervalo, datosDeUmbralPenetracion, ref emocionesValoresMods, suavizar: false);
			EstimuloPenetrante estimuloPenetrante2 = new EstimuloPenetrante();
			estimuloPenetrante2.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante2.tipoDeEstimulo = TipoDeEstimulo.coital;
			penetracion.SetEstimuloInstance(estimuloPenetrante2, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante2.AddParteEstimulada(parte);
			float num = intervalo.min + 1E-05f;
			estimuloPenetrante2.velocidadDeCambios = new PenetrationInfoLocal
			{
				profundidadHoleLocal = num,
				profundidadPeneLocal = num
			};
			minGenerado = default(UmbralBasico.Estado);
			PoblarPenetracionData(grupoQueCompartenValores, timeSpanSeconds, penetracion, ref minGenerado, out var _, datosDeUmbralPenetracion, ref emocionesValoresMods, suavizar: false);
			AplicarModificadoresDeGeneracion(ref minGenerado, grupoQueCompartenValores, grupoQueCompartenValores2);
			EstimuloPenetrante estimuloPenetrante3 = new EstimuloPenetrante();
			estimuloPenetrante3.EstimuloSoloUsaPrioridadesFixed();
			estimuloPenetrante3.tipoDeEstimulo = TipoDeEstimulo.coital;
			penetracion.SetEstimuloInstance(estimuloPenetrante3, null, estimulante, ParteQuePuedeEstimular.None);
			estimuloPenetrante3.AddParteEstimulada(parte);
			float num2 = Mathf.Lerp(intervalo.min, intervalo.max, datosDeUmbralPenetracion.promedioMod);
			estimuloPenetrante3.velocidadDeCambios = new PenetrationInfoLocal
			{
				profundidadHoleLocal = num2,
				profundidadPeneLocal = num2
			};
			maxGenerado = default(UmbralBasico.Estado);
			PoblarPenetracionData(grupoQueCompartenValores, timeSpanSeconds, penetracion, ref maxGenerado, out var _, datosDeUmbralPenetracion, ref emocionesValoresMods, suavizar: false);
			AplicarModificadoresDeGeneracion(ref maxGenerado, grupoQueCompartenValores, grupoQueCompartenValores2);
			MaximoAlcanzado(grupoQueCompartenValores, grupoQueCompartenValores2, estimuloPenetrante3, 1f, out maxEmoValue);
			config.debugPrint = debugPrint;
		}

		private bool PoblarPenetracionData(GrupoQueCompartenValores estimuladoGrupo, float deltaTime, PenetracionesByMainInFrame.Penetracion penetracion, ref UmbralBasico.Estado resultado, out RangeValueV2 intervalo, DatosDeUmbral datos, ref EmocionesFemeninasValues emocionesValoresMods, bool suavizar = true)
		{
			float num = penetracion.estimulo.velocidadDeCambios.profundidadHoleLocal;
			if (num < 0f)
			{
				num = 0f;
			}
			if (datos == null)
			{
				throw new ArgumentNullException("datos", "datos null reference.");
			}
			float cambioSuavizado;
			if (suavizar)
			{
				ParteQuePuedeEstimular estimulanteParte = penetracion.estimulanteParte;
				SmoothFloatsV2 smoothDeId = GetSmoothDeId((int)estimulanteParte * (int)(penetracion.tipo + 1));
				smoothDeId.Add(num);
				cambioSuavizado = smoothDeId.suavizado;
			}
			else
			{
				cambioSuavizado = num;
			}
			intervalo = datos.intervaloDeGeneracion;
			ValorModificable estimulacionGenerada = datos.estimulacionQueGenera;
			if (aplicarModsDeIntervalos)
			{
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Incremento_Velocidad)
				{
					intervalo.Increase(modsDeIntervaloPorGrupoEstimulado_Incremento_Velocidad[estimuladoGrupo].valor);
				}
				if ((bool)modsDeIntervaloPorGrupoEstimulado_Expancion_Velocidad)
				{
					intervalo.Expandir(modsDeIntervaloPorGrupoEstimulado_Expancion_Velocidad[estimuladoGrupo].valor);
				}
			}
			OnPreUmbralCalculoPenetracion(penetracion, ref cambioSuavizado, ref intervalo, ref estimulacionGenerada, ref emocionesValoresMods);
			try
			{
				resultado = UmbralBasico.Calcular(cambioSuavizado, deltaTime, UmbralBasico.TipoDeCambio.porSegundo, intervalo, estimulacionGenerada.total, datos.spotBonuses, datos.promedioMod, datos.modPorEncima, datos.modPorDebajo);
			}
			catch (Exception)
			{
				Debug.LogWarning("Error calculando UmbralBasico de penetracion  de emocion " + m_Emo.GetType().Name);
				throw;
			}
			float estimulacionGenerada2 = resultado.estimulacionGeneradaEnFrame;
			OnPostUmbralCalculoPenetracion(penetracion, ref estimulacionGenerada2);
			estimulacionGenerada2 = Mathf.Clamp(estimulacionGenerada2, 0f, float.MaxValue);
			resultado.SetEstimulacionGeneradaEnFrame(estimulacionGenerada2);
			resultado.SetEstimulacionGeneradaTotal(estimulacionGenerada2);
			if (config.debugPrint && config.debugPrintPenetracion && (!config.debugPrintSoloGenerada || (config.debugPrintSoloGenerada && estimulacionGenerada2 > 0f)))
			{
				MonoBehaviour.print("vel:" + num.ToString("0.0000") + " su:" + cambioSuavizado.ToString("0.0000") + " min:" + intervalo.min.ToString("0.0000") + " max:" + intervalo.max.ToString("0.0000") + " " + resultado.PrintStr());
			}
			return resultado.estimulacionGeneradaEnFrame > 0f;
		}

		protected abstract void OnPreUmbralCalculoPenetracion(PenetracionesByMainInFrame.Penetracion penetracion, ref float cambioSuavizado, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada, ref EmocionesFemeninasValues emocionesValoresMods);

		protected abstract void OnPostUmbralCalculoPenetracion(PenetracionesByMainInFrame.Penetracion penetracion, ref float estimulacionGenerada);

		protected abstract void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, GrupoQueCompartenValores estimulante, EstimuloPenetrante estimulo, ref float maxEmotionValue);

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
