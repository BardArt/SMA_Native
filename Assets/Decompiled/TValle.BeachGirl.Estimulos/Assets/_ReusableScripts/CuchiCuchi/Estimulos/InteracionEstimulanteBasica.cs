using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	public abstract class InteracionEstimulanteBasica : IInteracionEstimulanteBasica, IClearable, IEsConvinable, IEsConvinable<InteracionEstimulanteBasica>, IInteracionEstimulanteBasicaPertenecibleDeCharacter, IInteracionEstimulanteInversible, IInteracionEstimulanteReutilizable, IPoolableItem
	{
		[Serializable]
		private struct DataPrioridadesPartes
		{
			public bool siempreFixed;

			public bool partesCambiaron;

			public bool overridingPrincipal;

			public float prioridadFixed;

			public float prioridadErogena;

			public float prioridadSensible;

			public float prioridadPrivada;

			public ParteDelCuerpoHumano principalFixed;

			public ParteDelCuerpoHumano principalErogena;

			public ParteDelCuerpoHumano principalSensible;

			public ParteDelCuerpoHumano principalPrivada;

			public ParteDelCuerpoHumano principalOverrided;

			public float prioridadGeneral
			{
				get
				{
					if (partesCambiaron)
					{
						throw new InvalidOperationException();
					}
					return (prioridadFixed + prioridadErogena + prioridadSensible + prioridadPrivada) / 4f;
				}
			}

			public void CheckCalculoDePrioridades(IParteDelCuerpoHumanoPrioridades estimuladoPrioridades, TipoDeEstimulo tipo, IReadOnlyList<ParteDelCuerpoHumano> partesEstimuladas)
			{
				if (!partesCambiaron)
				{
					return;
				}
				if (siempreFixed)
				{
					switch (tipo)
					{
					case TipoDeEstimulo.tactil:
					case TipoDeEstimulo.desvestidura:
					case TipoDeEstimulo.ejecucionDePose:
					case TipoDeEstimulo.manipulandoBone:
						principalPrivada = (principalSensible = (principalErogena = (principalFixed = partesEstimuladas.ObtenerLaDeMayorPrioridadTactilFixed(Sexo.femenino))));
						prioridadPrivada = (prioridadSensible = (prioridadErogena = (prioridadFixed = principalFixed.PrioridadTactilFixed(Sexo.femenino))));
						break;
					case TipoDeEstimulo.visual:
					case TipoDeEstimulo.peticionDesvestidura:
					case TipoDeEstimulo.peticionEjecucionDePose:
					case TipoDeEstimulo.guiandoBone:
						principalPrivada = (principalSensible = (principalErogena = (principalFixed = partesEstimuladas.ObtenerLaDeMayorPrioridadVisualFixed(Sexo.femenino))));
						prioridadPrivada = (prioridadSensible = (prioridadErogena = (prioridadFixed = principalFixed.PrioridadVisualFixed(Sexo.femenino))));
						break;
					case TipoDeEstimulo.coital:
						principalPrivada = (principalSensible = (principalErogena = (principalFixed = partesEstimuladas.ObtenerLaDeMayorPrioridadCoitalFixed(Sexo.femenino))));
						prioridadPrivada = (prioridadSensible = (prioridadErogena = (prioridadFixed = principalFixed.PrioridadCoitalFixed(Sexo.femenino))));
						break;
					default:
						throw new ArgumentOutOfRangeException(tipo.ToString());
					}
					partesCambiaron = false;
					return;
				}
				switch (tipo)
				{
				case TipoDeEstimulo.tactil:
					principalFixed = estimuladoPrioridades.ObtenerLaDeMayorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, partesEstimuladas);
					principalErogena = estimuladoPrioridades.ObtenerLaDeMayorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor, partesEstimuladas);
					principalSensible = estimuladoPrioridades.ObtenerLaDeMayorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor, partesEstimuladas);
					principalPrivada = estimuladoPrioridades.ObtenerLaDeMayorPrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor, partesEstimuladas);
					prioridadFixed = estimuladoPrioridades.PrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, principalFixed);
					prioridadErogena = estimuladoPrioridades.PrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor, principalErogena);
					prioridadSensible = estimuladoPrioridades.PrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor, principalSensible);
					prioridadPrivada = estimuladoPrioridades.PrioridadTactil(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor, principalPrivada);
					break;
				case TipoDeEstimulo.visual:
				case TipoDeEstimulo.desvestidura:
				case TipoDeEstimulo.peticionDesvestidura:
				case TipoDeEstimulo.ejecucionDePose:
				case TipoDeEstimulo.peticionEjecucionDePose:
				case TipoDeEstimulo.guiandoBone:
				case TipoDeEstimulo.manipulandoBone:
					principalFixed = estimuladoPrioridades.ObtenerLaDeMayorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, partesEstimuladas);
					principalErogena = estimuladoPrioridades.ObtenerLaDeMayorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor, partesEstimuladas);
					principalSensible = estimuladoPrioridades.ObtenerLaDeMayorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor, partesEstimuladas);
					principalPrivada = estimuladoPrioridades.ObtenerLaDeMayorPrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor, partesEstimuladas);
					prioridadFixed = estimuladoPrioridades.PrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, principalFixed);
					prioridadErogena = estimuladoPrioridades.PrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor, principalErogena);
					prioridadSensible = estimuladoPrioridades.PrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor, principalSensible);
					prioridadPrivada = estimuladoPrioridades.PrioridadVisual(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor, principalPrivada);
					break;
				case TipoDeEstimulo.coital:
					principalFixed = estimuladoPrioridades.ObtenerLaDeMayorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, partesEstimuladas);
					principalErogena = estimuladoPrioridades.ObtenerLaDeMayorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor, partesEstimuladas);
					principalSensible = estimuladoPrioridades.ObtenerLaDeMayorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor, partesEstimuladas);
					principalPrivada = estimuladoPrioridades.ObtenerLaDeMayorPrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor, partesEstimuladas);
					prioridadFixed = estimuladoPrioridades.PrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, principalFixed);
					prioridadErogena = estimuladoPrioridades.PrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor, principalErogena);
					prioridadSensible = estimuladoPrioridades.PrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor, principalSensible);
					prioridadPrivada = estimuladoPrioridades.PrioridadCoital(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor, principalPrivada);
					break;
				default:
					throw new ArgumentOutOfRangeException(tipo.ToString());
				}
				partesCambiaron = false;
			}
		}

		[Serializable]
		private class DataPartes : IClearable
		{
			[SerializeField]
			public List<ParteDelCuerpoHumano> partesDelCuerpoHumanoEstimuladas = new List<ParteDelCuerpoHumano>();

			public HashSet<int> partesDelCuerpoHumanoEstimuladasSet = new HashSet<int>();

			public void Clear()
			{
				partesDelCuerpoHumanoEstimuladas.Clear();
				partesDelCuerpoHumanoEstimuladasSet.Clear();
			}
		}

		[Serializable]
		private struct Data
		{
			public Guid estimuloID;

			public Guid estimuloOriginalID;

			public Guid estimuloInvertidoID;

			public bool normalDefinida;

			public Vector normalGlobalDelEstimulo;

			public bool posicionDefinida;

			public Vector posicionGlobalDelEstimulo;

			public DireccionDeEstimulo tipo;

			public Side side;

			public TipoDeEstimulo tipoDeEstimulo;

			public bool esUnaVez;

			public bool tieneCopiaInvertida;

			public bool esCopiaInvertida;
		}

		[Serializable]
		private struct DataReferences
		{
			public MonoBehaviour estimulado;

			public Component estimulante;

			public Transform transformEstimulado;

			public Transform transformEstimuladoSegundario;

			public Transform transformEstimulante;

			public Transform transformEstimulanteSegundario;

			public IParteDelCuerpoHumanoPrioridades estimuladoPrioridades;
		}

		[SerializeField]
		private Data m_Data;

		[SerializeField]
		private DataReferences m_DataRef;

		[SerializeField]
		private DataPartes m_DataPartes = new DataPartes();

		[SerializeField]
		private DataPrioridadesPartes m_DataPrioridadesPartes;

		[Obsolete("", true)]
		private Action<ParteDelCuerpoHumano> m_partAdder;

		public bool ignorarWarnings;

		private bool m_CLEAR_IGNORAPARTE;

		[NonSerialized]
		private Guid m_ownerPoolID;

		public float prioridadGeneral
		{
			get
			{
				CheckCalculoDePrioridades();
				return m_DataPrioridadesPartes.prioridadGeneral;
			}
		}

		public float prioridadFixed
		{
			get
			{
				CheckCalculoDePrioridades();
				return m_DataPrioridadesPartes.prioridadFixed;
			}
		}

		public float prioridadErogena
		{
			get
			{
				CheckCalculoDePrioridades();
				return m_DataPrioridadesPartes.prioridadErogena;
			}
		}

		public float prioridadSensible
		{
			get
			{
				CheckCalculoDePrioridades();
				return m_DataPrioridadesPartes.prioridadSensible;
			}
		}

		public float prioridadPrivada
		{
			get
			{
				CheckCalculoDePrioridades();
				return m_DataPrioridadesPartes.prioridadPrivada;
			}
		}

		public ParteDelCuerpoHumano principalFixed
		{
			get
			{
				CheckCalculoDePrioridades();
				if (m_DataPrioridadesPartes.overridingPrincipal)
				{
					return m_DataPrioridadesPartes.principalOverrided;
				}
				return m_DataPrioridadesPartes.principalFixed;
			}
		}

		public ParteDelCuerpoHumano principalErogena
		{
			get
			{
				CheckCalculoDePrioridades();
				if (m_DataPrioridadesPartes.overridingPrincipal)
				{
					return m_DataPrioridadesPartes.principalOverrided;
				}
				return m_DataPrioridadesPartes.principalErogena;
			}
		}

		public ParteDelCuerpoHumano principalSensible
		{
			get
			{
				CheckCalculoDePrioridades();
				if (m_DataPrioridadesPartes.overridingPrincipal)
				{
					return m_DataPrioridadesPartes.principalOverrided;
				}
				return m_DataPrioridadesPartes.principalSensible;
			}
		}

		public ParteDelCuerpoHumano principalPrivada
		{
			get
			{
				CheckCalculoDePrioridades();
				if (m_DataPrioridadesPartes.overridingPrincipal)
				{
					return m_DataPrioridadesPartes.principalOverrided;
				}
				return m_DataPrioridadesPartes.principalPrivada;
			}
		}

		public double prioridad => prioridadGeneral * 0.1f * (float)m_Data.tipoDeEstimulo.Prioridad();

		public int CantidadDePartes => m_DataPartes.partesDelCuerpoHumanoEstimuladas.Count;

		public MonoBehaviour estimulado => m_DataRef.estimulado;

		public Component estimulante => m_DataRef.estimulante;

		public Transform transformEstimulante => m_DataRef.transformEstimulante;

		public Transform transformEstimulanteSegundario => m_DataRef.transformEstimulanteSegundario;

		public IParteDelCuerpoHumanoPrioridades estimuladoPrioridades => m_DataRef.estimuladoPrioridades;

		public Transform transformEstimulado => m_DataRef.transformEstimulado;

		public Transform transformEstimuladoSegundario => m_DataRef.transformEstimuladoSegundario;

		public DireccionDeEstimulo tipo
		{
			get
			{
				return m_Data.tipo;
			}
			set
			{
				m_Data.tipo = value;
			}
		}

		public Side side
		{
			get
			{
				return m_Data.side;
			}
			set
			{
				m_Data.side = value;
			}
		}

		public bool esUnaVez
		{
			get
			{
				return m_Data.esUnaVez;
			}
			set
			{
				m_Data.esUnaVez = value;
			}
		}

		public TipoDeEstimulo tipoDeEstimulo
		{
			get
			{
				return m_Data.tipoDeEstimulo;
			}
			set
			{
				m_Data.tipoDeEstimulo = value;
			}
		}

		public bool normalDefinida => m_Data.normalDefinida;

		public Vector3 normalGlobalDelEstimulo => m_Data.normalGlobalDelEstimulo.ObtenerVectorGlobal();

		public bool posicionDefinida => m_Data.posicionDefinida;

		public Vector3 posicionGlobalDelEstimulo => m_Data.posicionGlobalDelEstimulo.ObtenerVectorGlobal();

		public Guid estimuloID => m_Data.estimuloID;

		public Guid estimuloOriginalID => m_Data.estimuloOriginalID;

		public Guid estimuloInvertidoID => m_Data.estimuloInvertidoID;

		[Obsolete("Reemplazado por parteprincipal con contexto", true)]
		public ParteDelCuerpoHumano partePrincipalEstimulada
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public IReadOnlyList<ParteDelCuerpoHumano> partesDelCuerpoHumanoEstimuladas => m_DataPartes.partesDelCuerpoHumanoEstimuladas;

		public IReadOnlyCollection<int> partesDelCuerpoHumanoEstimuladasSet => m_DataPartes.partesDelCuerpoHumanoEstimuladasSet;

		[Obsolete("", true)]
		protected Action<ParteDelCuerpoHumano> partAdder
		{
			get
			{
				if (m_partAdder == null)
				{
					m_partAdder = add;
				}
				return m_partAdder;
			}
		}

		protected virtual bool allowDownCopy => false;

		public Component GetRealEstimulante
		{
			get
			{
				if (!m_Data.esCopiaInvertida)
				{
					return estimulante;
				}
				return estimulado;
			}
		}

		public bool tieneCopiaInvertida => m_Data.tieneCopiaInvertida;

		public bool esCopiaInvertida => m_Data.esCopiaInvertida;

		Guid IPoolableItem.poolOwner => m_ownerPoolID;

		protected void CheckCalculoDePrioridades()
		{
			m_DataPrioridadesPartes.CheckCalculoDePrioridades(m_DataRef.estimuladoPrioridades, m_Data.tipoDeEstimulo, m_DataPartes.partesDelCuerpoHumanoEstimuladas);
		}

		public ParteDelCuerpoHumano PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return contexto switch
			{
				PrioridadDeParteDelCuerpoHumanoContexto.@fixed => principalFixed, 
				PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor => principalErogena, 
				PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor => principalSensible, 
				PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor => principalPrivada, 
				_ => throw new ArgumentOutOfRangeException(contexto.ToString()), 
			};
		}

		public void ForzarEstimulante(Component forzando)
		{
			m_DataRef.estimulante = forzando;
		}

		public void ForzarEstimulado(MonoBehaviour forzando)
		{
			m_DataRef.estimulado = forzando;
		}

		public void OverridePartePrincipalEstimulada(ParteDelCuerpoHumano overriding)
		{
			AddParteEstimulada(overriding);
			m_DataPrioridadesPartes.overridingPrincipal = true;
			m_DataPrioridadesPartes.principalOverrided = overriding;
		}

		public void DefinirReferencias(MonoBehaviour Estimulado, IParteDelCuerpoHumanoPrioridades EstimuladoPrioridades, Component Estimulante, Transform TransformEstimulante, Transform TransformEstimulanteSegundario)
		{
			if (EstimuladoPrioridades == null)
			{
				throw new ArgumentNullException("EstimuladoPrioridades", "EstimuladoPrioridades null reference.");
			}
			m_DataRef.estimulado = Estimulado;
			m_DataRef.estimuladoPrioridades = EstimuladoPrioridades;
			m_DataRef.estimulante = Estimulante;
			m_DataRef.transformEstimulante = TransformEstimulante;
			m_DataRef.transformEstimulanteSegundario = TransformEstimulanteSegundario;
		}

		public void DefinirTransformsYVectores(Transform TransformEstimulado, Vector3? NormalGlobalDelEstimulo, Vector3? PosicionGlobalDelEstimulo, Transform TransformEstimuladoSegundario = null)
		{
			if (TransformEstimulado == null)
			{
				throw new ArgumentNullException("TransformEstimulado", "TransformEstimulado null reference.");
			}
			if ((bool)TransformEstimuladoSegundario)
			{
				m_DataRef.transformEstimuladoSegundario = TransformEstimuladoSegundario;
			}
			m_DataRef.transformEstimulado = TransformEstimulado;
			if (!NormalGlobalDelEstimulo.HasValue)
			{
				throw new NotSupportedException("Normal no puede ser null");
			}
			if (!PosicionGlobalDelEstimulo.HasValue)
			{
				throw new NotSupportedException("Posicion no puede ser null");
			}
			if (NormalGlobalDelEstimulo.Value == Vector3.zero)
			{
				Debug.LogError("Normal del estimulo era zero", TransformEstimulado);
				NormalGlobalDelEstimulo = -TransformEstimulado.forward;
			}
			m_Data.normalGlobalDelEstimulo.Poblar(Vector.TipoDeVector.normal, NormalGlobalDelEstimulo.Value, TransformEstimulado);
			m_Data.normalDefinida = true;
			m_Data.posicionGlobalDelEstimulo.Poblar(Vector.TipoDeVector.punto, PosicionGlobalDelEstimulo.Value, TransformEstimulado);
			m_Data.posicionDefinida = true;
		}

		public ParteDelCuerpoHumano ObtenerParteEn(int index)
		{
			return m_DataPartes.partesDelCuerpoHumanoEstimuladas[index];
		}

		[Obsolete("", true)]
		private void add(ParteDelCuerpoHumano parte)
		{
			if (m_DataPartes.partesDelCuerpoHumanoEstimuladasSet.Add((int)parte))
			{
				m_DataPartes.partesDelCuerpoHumanoEstimuladas.Add(parte);
			}
		}

		[Obsolete("", true)]
		protected void CargarPartesEstimuladas()
		{
			CargarPartesEstimuladas(partAdder);
		}

		[Obsolete("", true)]
		protected virtual void CargarPartesEstimuladas(Action<ParteDelCuerpoHumano> adder)
		{
			Debug.Log("ninguna parte humana sera cargada a " + GetType().Name);
		}

		public bool AddParteEstimulada(ParteDelCuerpoHumano parte)
		{
			if (m_DataPartes.partesDelCuerpoHumanoEstimuladasSet.Add((int)parte))
			{
				m_DataPartes.partesDelCuerpoHumanoEstimuladas.Add(parte);
				m_DataPrioridadesPartes.partesCambiaron = true;
				return true;
			}
			return false;
		}

		public void AddPartesEstimuladas(IReadOnlyList<ParteDelCuerpoHumano> partes)
		{
			for (int i = 0; i < partes.Count; i++)
			{
				AddParteEstimulada(partes[i]);
			}
		}

		public bool ContineAlgunaDeEstasPartes(IReadOnlyList<ParteDelCuerpoHumano> partes)
		{
			for (int i = 0; i < partes.Count; i++)
			{
				ParteDelCuerpoHumano item = partes[i];
				if (m_DataPartes.partesDelCuerpoHumanoEstimuladasSet.Contains((int)item))
				{
					return true;
				}
			}
			return false;
		}

		public bool ContineParte(ParteDelCuerpoHumano parte)
		{
			return m_DataPartes.partesDelCuerpoHumanoEstimuladasSet.Contains((int)parte);
		}

		public virtual void CopiarA(object resultado, bool convinarPartesEstimuladas)
		{
			if (!(resultado is InteracionEstimulanteBasica interacionEstimulanteBasica))
			{
				return;
			}
			if (!m_Data.normalGlobalDelEstimulo.isValid)
			{
				Debug.LogWarning("Normal de estimulo NO definida", m_DataRef.estimulado);
			}
			if (!m_Data.posicionGlobalDelEstimulo.isValid)
			{
				Debug.LogWarning("Posicion de estimulo NO definida", m_DataRef.estimulado);
			}
			if (m_DataRef.estimuladoPrioridades == null)
			{
				Debug.LogError("Copiando estimulo incompleto", m_DataRef.estimulado);
			}
			interacionEstimulanteBasica.m_Data = m_Data;
			interacionEstimulanteBasica.m_DataRef = m_DataRef;
			CheckCalculoDePrioridades();
			interacionEstimulanteBasica.m_DataPrioridadesPartes = m_DataPrioridadesPartes;
			if (!convinarPartesEstimuladas)
			{
				interacionEstimulanteBasica.m_DataPartes.Clear();
			}
			interacionEstimulanteBasica.AddPartesEstimuladas(m_DataPartes.partesDelCuerpoHumanoEstimuladas);
			if (!convinarPartesEstimuladas)
			{
				interacionEstimulanteBasica.m_DataPrioridadesPartes.partesCambiaron = false;
			}
			if (m_Data.tipoDeEstimulo == TipoDeEstimulo.None)
			{
				Debug.LogError("Copiando Estimulo de tipo: " + GetType().Name + ", de estimulado: " + estimulado?.name + ", de estimulante: " + estimulante?.name + ". tiene tipo de estimulo: " + TipoDeEstimulo.None, estimulado ? estimulado : estimulante);
				if (m_Data.Equals(default(Data)))
				{
					Debug.LogError("ademas este estimulo esta Limpio, es decir no se esta copiando nada");
				}
			}
		}

		public virtual void Clear()
		{
			if (!m_CLEAR_IGNORAPARTE)
			{
				ClearPartesEstimuladas();
			}
			m_DataRef.estimuladoPrioridades = null;
			m_DataRef.estimulado = null;
			m_DataRef.estimulante = null;
			m_DataRef.transformEstimulado = null;
			m_DataRef.transformEstimuladoSegundario = null;
			m_DataRef.transformEstimulante = null;
			m_DataRef.transformEstimulanteSegundario = null;
			m_DataRef = default(DataReferences);
			m_Data = default(Data);
			m_DataPrioridadesPartes = default(DataPrioridadesPartes);
		}

		public void ClearPartesEstimuladas()
		{
			m_Data.side = Side.none;
			m_DataPartes.Clear();
		}

		public void ClearIgnorandoPartesEstimuladas()
		{
			m_CLEAR_IGNORAPARTE = true;
			try
			{
				Clear();
			}
			finally
			{
				m_CLEAR_IGNORAPARTE = false;
			}
		}

		public bool Convinable(object other)
		{
			InteracionEstimulanteBasica other2 = other as InteracionEstimulanteBasica;
			return Convinable(other2);
		}

		public bool Convinable(InteracionEstimulanteBasica other)
		{
			if (other == null)
			{
				return false;
			}
			if (other.m_Data.tipo == m_Data.tipo && other.m_Data.tipoDeEstimulo == m_Data.tipoDeEstimulo)
			{
				return ConvinableCon(other);
			}
			return false;
		}

		protected abstract bool ConvinableCon(InteracionEstimulanteBasica other);

		public void EstimuloSoloUsaPrioridadesFixed()
		{
			m_DataPrioridadesPartes.siempreFixed = true;
			m_DataRef.estimuladoPrioridades = ParteDelCuerpoHumanoPrioridadesOnlyFixed.instanceFemenina;
		}

		void IInteracionEstimulanteReutilizable.GenerateNewID()
		{
			m_Data.estimuloID = Guid.NewGuid();
		}

		void IInteracionEstimulanteInversible.ClearInvertedCopy()
		{
			m_Data.tieneCopiaInvertida = false;
			m_Data.estimuloInvertidoID = Guid.Empty;
		}

		void IInteracionEstimulanteInversible.ClearOriginalCopy()
		{
			m_Data.esCopiaInvertida = false;
			m_Data.estimuloOriginalID = Guid.Empty;
		}

		void IInteracionEstimulanteInversible.SwitchReferencias()
		{
			MonoBehaviour monoBehaviour = m_DataRef.estimulado;
			IParteDelCuerpoHumanoPrioridades parteDelCuerpoHumanoPrioridades = m_DataRef.estimuladoPrioridades;
			Component component = m_DataRef.estimulante;
			Transform transform = m_DataRef.transformEstimulante;
			Transform transform2 = m_DataRef.transformEstimulado;
			Vector3? vector = m_Data.normalGlobalDelEstimulo.originalVector;
			Vector3? vector2 = m_Data.posicionGlobalDelEstimulo.originalVector;
			DefinirReferencias((MonoBehaviour)component, parteDelCuerpoHumanoPrioridades, monoBehaviour, transform2, null);
			DefinirTransformsYVectores(transform, vector, vector2);
		}

		void IInteracionEstimulanteInversible.SetAsInvertedCopy(IInteracionEstimulanteBasica Original)
		{
			InteracionEstimulanteBasica interacionEstimulanteBasica = (InteracionEstimulanteBasica)Original;
			m_Data.esCopiaInvertida = true;
			interacionEstimulanteBasica.m_Data.tieneCopiaInvertida = true;
			m_Data.estimuloOriginalID = interacionEstimulanteBasica.estimuloID;
			interacionEstimulanteBasica.m_Data.estimuloInvertidoID = estimuloID;
		}

		void IPoolableItem.SetOwner(ref Guid id)
		{
			m_ownerPoolID = id;
		}

		bool IPoolableItem.Compare(ref Guid id)
		{
			return m_ownerPoolID == id;
		}
	}
}
