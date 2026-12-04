using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Textos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public class Personalidad : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Trait
		{
			public TraitHumano trait;

			public HumanTraitScore score;

			public Trait Copia()
			{
				return (Trait)MemberwiseClone();
			}
		}

		private class DistinctItemComparer : IEqualityComparer<Trait>
		{
			public bool Equals(Trait x, Trait y)
			{
				return x.trait == y.trait;
			}

			public int GetHashCode(Trait obj)
			{
				return obj.trait.GetHashCode();
			}
		}

		[Flags]
		public enum Tipo
		{
			None = 0,
			[LabelLocalizado("average", "US")]
			neutral = 1,
			[LabelLocalizado("shy", "US")]
			timido = 2,
			[LabelLocalizado("extroverted", "US")]
			extrovertido = 4,
			[LabelLocalizado("submissive", "US")]
			sumiso = 8,
			[LabelLocalizado("perverted", "US")]
			pervertido = 0x10,
			[LabelLocalizado("exhibitionist", "US")]
			exhibicionista = 0x20,
			[LabelLocalizado("respectful", "US")]
			respetuoso = 0x40,
			[LabelLocalizado("rude", "US")]
			grosero = 0x80,
			[LabelLocalizado("honest", "US")]
			honesto = 0x100,
			All = -1
		}

		[Flags]
		public enum TipoSexual
		{
			[LabelLocalizado("None", "US")]
			None = 0,
			[LabelLocalizado("Dominant", "US")]
			dominante = 1,
			[LabelLocalizado("Masochist", "US")]
			masoquista = 2,
			[LabelLocalizado("Hybristophilia", "US")]
			hibristofilia = 3,
			[LabelLocalizado("Submissive", "US")]
			sumisa = 4
		}

		[Flags]
		public enum TipoDeRespuestaDeDialogoDeHeroina
		{
			None = 0,
			amable = 1,
			grosera = 2,
			timida = 4,
			pervertida = 8
		}

		public enum TipoDeRespuestaDeDialogoDePlayer
		{
			None,
			normal,
			timida,
			intelectual,
			pedante,
			confiada,
			pervertida,
			mLady,
			lujosa,
			humilde
		}

		public const float breakPoint = 0.3333333f;

		[Obsolete("reemplazado por dic", true)]
		private ForcedUpdateId m_lastTipoCalculadoID;

		[Obsolete("reemplazado por dic", true)]
		private ForcedUpdateId m_lastTipoCalculadoIgnorandoEmocionesID;

		private Dictionary<(bool, Tipo, bool), Tipo> m_mayorTipoDeSeleccionDeFlags = new Dictionary<(bool, Tipo, bool), Tipo>();

		private Dictionary<(bool, Tipo, bool), ForcedUpdateId> m_updateDeSeleccionDeFlags = new Dictionary<(bool, Tipo, bool), ForcedUpdateId>();

		[Obsolete("reemplazado por dic", true)]
		[SerializeField]
		private Tipo m_lastTipoCalculado;

		[Obsolete("reemplazado por dic", true)]
		[SerializeField]
		private Tipo m_lastTipoCalculadoIgnorandoEmociones;

		[SerializeField]
		private bool clonarMapasDePersonalidad = true;

		private EmocionesFemeninas m_emos;

		private Deseos m_Deseos;

		private DiccionaryEnum<TraitHumano, Trait> m_traitsDic;

		[SerializeField]
		private CollecionDeMapasDePersonalidad.PersonalidadCompleta m_currentPersonalidad = new CollecionDeMapasDePersonalidad.PersonalidadCompleta();

		private Character m_character;

		private static (TipoDeRespuestaDeDialogoDeHeroina, float)[] m_ArrayTempTipoDeRespuesta = new(TipoDeRespuestaDeDialogoDeHeroina, float)[4];

		private static (TipoSexual, float)[] m_ArrayTempTiposSexual = new(TipoSexual, float)[4];

		private List<(TraitHumano, float)> m_TempTraitHumanoScores = new List<(TraitHumano, float)>();

		private List<(Tipo, float)> m_TempTipos = new List<(Tipo, float)>();

		public bool mapaSonClones
		{
			get
			{
				if (!Application.isEditor)
				{
					return true;
				}
				return clonarMapasDePersonalidad;
			}
		}

		public EmocionesFemeninas emos => m_emos;

		public Deseos deseos => m_Deseos;

		private List<Trait> m_traits
		{
			get
			{
				try
				{
					return m_currentPersonalidad.personalidad.traits;
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		public CollecionDeMapasDePersonalidad.PersonalidadCompleta currentPersonalidad => m_currentPersonalidad;

		public Character character => m_character;

		public float alegriaGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.Get(PersonalidadRasgo.vivacidad) / 100f);

		public float alivioGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.GetInvert(PersonalidadRasgo.tension) / 100f);

		public float arousalGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.GetInvert(PersonalidadRasgo.concienciaNormativa) / 100f);

		public float consentGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.Get(PersonalidadRasgo.atrevimientoSocial) / 100f, 0.75f, 1.3333334f);

		public float decepcionGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.Get(PersonalidadRasgo.perfectionismo) / 100f);

		public float desHieloGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.Get(PersonalidadRasgo.aperturaAlCambio) / 100f);

		public float dolorGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.GetInvert(PersonalidadRasgo.resilianza) / 100f);

		public float miedoGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.Get(PersonalidadRasgo.preocupacion) / 100f);

		public float placerGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.Get(PersonalidadRasgo.abstraccion) / 100f, 2f / 3f, 1.5f);

		public float rageGananciaPorPersonalidad => GetEmoGain(currentPersonalidad.personalidad.rasgos.Get(PersonalidadRasgo.dominancia) / 100f);

		public bool actuaComoDominante
		{
			get
			{
				if (ObtenerMayorSexual(out var w) == TipoSexual.dominante)
				{
					return w >= 0.5f;
				}
				return false;
			}
		}

		public bool actuaComoMasoquista
		{
			get
			{
				if (ObtenerMayorSexual(out var w) == TipoSexual.masoquista)
				{
					return w >= 0.5f;
				}
				return false;
			}
		}

		public bool actuaComoHibristofilica
		{
			get
			{
				if (ObtenerMayorSexual(out var w) == TipoSexual.hibristofilia)
				{
					return w >= 0.5f;
				}
				return false;
			}
		}

		public bool actuaComoSumisa
		{
			get
			{
				if (ObtenerMayorSexual(out var w) == TipoSexual.sumisa)
				{
					return w >= 0.5f;
				}
				return false;
			}
		}

		public float dominanciaPorPersonalidad => currentPersonalidad.personalidad.rasgos.Dominante;

		public float masoquismoPorPersonalidad => currentPersonalidad.personalidad.rasgos.Sensible;

		public float hibristofiliaPorPersonalidad => currentPersonalidad.personalidad.rasgos.Preocupacion;

		public float sumicionPorPersonalidad => currentPersonalidad.personalidad.rasgos.Sumiso;

		public float perverticidadPorPersonalidad => currentPersonalidad.personalidad.rasgos.Abierto;

		public float desHonestidadPorPersonalidad => currentPersonalidad.personalidad.rasgos.Desconfiado;

		public float honestidadPorPersonalidad => currentPersonalidad.personalidad.rasgos.Confiado;

		public float timidezPorPersonalidad => currentPersonalidad.personalidad.rasgos.Timido;

		[Obsolete("reemplazado por dominante", true)]
		public float iRespetoPorPersonalidad => currentPersonalidad.personalidad.rasgos.Dominante;

		public float exhibicionismoPorPersonalidad => currentPersonalidad.personalidad.rasgos.Desinhibido;

		public float extroversionPorPersonalidad => currentPersonalidad.personalidad.rasgos.Extrovertido;

		public float optimismoPorPersonalidad => currentPersonalidad.personalidad.rasgos.Autosuficiencia;

		public float amabilidadPorPersonalidad => currentPersonalidad.personalidad.rasgos.Calidez;

		public float respetoPorPersonalidad => currentPersonalidad.personalidad.rasgos.Contenido;

		[Obsolete("reemplazado por pasividad", true)]
		public float terrorPorPersonalidad => currentPersonalidad.personalidad.rasgos.Preocupacion;

		public float terrorExgeradoPorEmociones
		{
			get
			{
				float num = hibristofiliaPorPersonalidad;
				float mod = m_emos.fear.value.mod;
				return Mathf.Clamp01(num + mod);
			}
		}

		public float perverticidad
		{
			get
			{
				float num = perverticidadPorPersonalidad;
				float num2 = m_emos.arousal.value.mod.InPow(2f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.5f);
			}
		}

		public float perverticidadExgeradoPorEmociones
		{
			get
			{
				float num = perverticidadPorPersonalidad;
				float mod = m_emos.arousal.value.mod;
				float mod2 = m_emos.placer.value.mod;
				return Mathf.Clamp01(num + mod + mod2 * 0.5f);
			}
		}

		public float deshonestidad
		{
			get
			{
				float num = desHonestidadPorPersonalidad;
				float num2 = m_emos.decepcion.value.mod.InPow(2f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.666f);
			}
		}

		public float honestidad
		{
			get
			{
				float num = honestidadPorPersonalidad;
				float num2 = m_emos.desHielo.value.mod.InPow(3f);
				float num3 = 1f - m_emos.decepcion.value.mod.OutPow(3f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.2f + num3 * 0.3333333f * 0.2f);
			}
		}

		public float honestidadScore => Mathf.InverseLerp(0.3333333f, 1f, honestidad);

		public float deshonestidadScore => Mathf.InverseLerp(0.3333333f, 0f, honestidad);

		public float sumicion
		{
			get
			{
				float num = sumicionPorPersonalidad;
				float num2 = m_emos.dolor.value.mod.InPow(2f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.666f);
			}
		}

		public float sumicionExgeradoPorEmociones
		{
			get
			{
				float num = sumicionPorPersonalidad;
				float mod = m_emos.dolor.value.mod;
				return Mathf.Clamp01(num + mod);
			}
		}

		public float timidez
		{
			get
			{
				float num = timidezPorPersonalidad;
				float num2 = m_emos.fear.value.mod.InPow(2f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.666f);
			}
		}

		public float timidezExgeradoPorEmociones
		{
			get
			{
				float num = timidezPorPersonalidad;
				float mod = m_emos.dolor.value.mod;
				return Mathf.Clamp01(num + mod);
			}
		}

		public float iRespeto
		{
			get
			{
				float num = dominanciaPorPersonalidad;
				float num2 = m_emos.rage.value.mod.InPow(2f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.666f);
			}
		}

		public float iRespetoExgeradoPorEmociones
		{
			get
			{
				float num = dominanciaPorPersonalidad;
				float mod = m_emos.rage.value.mod;
				return Mathf.Clamp01(num + mod);
			}
		}

		public float exhibicionismo
		{
			get
			{
				float num = exhibicionismoPorPersonalidad;
				float num2 = m_emos.arousal.value.mod.InPow(3f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.5f);
			}
		}

		public float exhibicionismoExgeradoPorEmociones
		{
			get
			{
				float num = exhibicionismoPorPersonalidad;
				float mod = m_emos.arousal.value.mod;
				return Mathf.Clamp01(num + mod);
			}
		}

		public float extroversion
		{
			get
			{
				float num = extroversionPorPersonalidad;
				float num2 = m_emos.alegria.value.mod.InPow(2f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.333f);
			}
		}

		public float extroversionExgeradoPorEmociones
		{
			get
			{
				float num = extroversionPorPersonalidad;
				float mod = m_emos.alegria.value.mod;
				return Mathf.Clamp01(num + mod);
			}
		}

		public float optimismo
		{
			get
			{
				float num = optimismoPorPersonalidad;
				float num2 = m_emos.alegria.value.mod.InPow(2f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.333f);
			}
		}

		[Obsolete("dividido en respeto y amabilidad", true)]
		public float amabilidadRespeto
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public float respeto
		{
			get
			{
				float num = respetoPorPersonalidad;
				float num2 = m_emos.desHielo.value.mod.InPow(4f);
				float num3 = 1f - m_emos.decepcion.value.mod.OutPow(4f);
				float num4 = 1f - m_emos.rage.value.mod.OutPow(4f);
				return Mathf.Clamp01(num + num2 * 0.3333333f * 0.25f + num3 * 0.3333333f * 0.25f + num4 * 0.3333333f * 0.25f);
			}
		}

		public bool optimista => optimismo >= 0.3333333f;

		public bool timido => timidez >= 0.3333333f;

		public bool extrovertido => extroversion >= 0.3333333f;

		public bool sumiso => sumicion >= 0.3333333f;

		public bool pervertido => perverticidad >= 0.3333333f;

		public bool exhibicionista => exhibicionismo >= 0.3333333f;

		public bool respetuoso => respeto >= 0.3333333f;

		public bool grosero => iRespeto >= 0.3333333f;

		public bool honesto => honestidad >= 0.3333333f;

		public bool deshonesto => deshonestidad >= 0.3333333f;

		public bool amable => amabilidadPorPersonalidad >= 0.3333333f;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (!Application.isEditor)
			{
				clonarMapasDePersonalidad = true;
			}
			m_character = this.GetComponentEnRoot<Character>();
			m_emos = this.GetComponentEnCharacter<EmocionesFemeninas>();
			if (m_emos == null)
			{
				throw new ArgumentNullException("m_emos", "m_emos null reference.");
			}
			m_Deseos = this.GetComponentEnCharacter<Deseos>();
			if (m_Deseos == null)
			{
				throw new ArgumentNullException("m_Deseos", "m_Deseos null reference.");
			}
			m_character.loadingAI += M_character_loadingAI;
			SetManualStart();
			m_emos.SetManualStart();
		}

		private void M_character_loadingAI(Character obj)
		{
			ManualStart();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ReconstruirPersonalidad();
			m_emos.ManualStart();
		}

		public void ReconstruirPersonalidad()
		{
			if (m_currentPersonalidad.emociones == null)
			{
				SetMapa(ref m_currentPersonalidad.emociones, Singleton<CollecionDeMapasDePersonalidad>.instance.@default.emociones, clonarMapasDePersonalidad);
			}
			else
			{
				SetMapa(ref m_currentPersonalidad.emociones, m_currentPersonalidad.emociones, clonarMapasDePersonalidad);
			}
			if (m_currentPersonalidad.personalidad == null)
			{
				SetMapa(ref m_currentPersonalidad.personalidad, Singleton<CollecionDeMapasDePersonalidad>.instance.@default.personalidad, clonarMapasDePersonalidad);
			}
			else
			{
				SetMapa(ref m_currentPersonalidad.personalidad, m_currentPersonalidad.personalidad, clonarMapasDePersonalidad);
			}
			if (m_currentPersonalidad.deseos == null)
			{
				SetMapa(ref m_currentPersonalidad.deseos, Singleton<CollecionDeMapasDePersonalidad>.instance.@default.deseos, clonarMapasDePersonalidad);
			}
			else
			{
				SetMapa(ref m_currentPersonalidad.deseos, m_currentPersonalidad.deseos, clonarMapasDePersonalidad);
			}
			m_emos.mapas = m_currentPersonalidad.emociones;
			UpdateTraitsList();
		}

		private void UpdateTraitsList()
		{
			m_traitsDic = new DiccionaryEnum<TraitHumano, Trait>((TraitHumano h) => (int)h);
			foreach (Trait trait in m_traits)
			{
				if (m_traitsDic.ContainsKey(trait.trait))
				{
					Debug.LogWarning("Trait repetido: " + trait.ToString(), base.gameObject);
				}
				else
				{
					m_traitsDic.Add(trait.trait, trait.Copia());
				}
			}
		}

		private static void SetMapa<T>(ref T targetRef, T source, bool clonar) where T : ICloneable
		{
			if (clonar || (!Application.isEditor && !Debug.isDebugBuild))
			{
				targetRef = (T)source.Clone();
			}
			else
			{
				targetRef = source;
			}
			if (!Application.isEditor && !Debug.isDebugBuild && !clonar)
			{
				Debug.LogWarning("Clonar Mapas de tipo " + typeof(T).Name + " debe ser true para builds");
			}
		}

		public void SetGrupoDePrivadaEstimulable(GrupoQueCompartenValores grupoEnum, ParteDelCuerpoHumano parte, TipoDeEstimulo tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.visual:
				SetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.privacidadVisual, grupoEnum, parte);
				break;
			case TipoDeEstimulo.tactil:
				SetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.privacidad, grupoEnum, parte);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString() + " solo se an desarrollado grupos normales y visuales");
			}
		}

		public void SetGrupoDeErogenaEstimulable(GrupoQueCompartenValores grupoEnum, ParteDelCuerpoHumano parte, TipoDeEstimulo tipo)
		{
			switch (tipo)
			{
			case TipoDeEstimulo.visual:
				SetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.erogenoVisual, grupoEnum, parte);
				break;
			case TipoDeEstimulo.tactil:
				SetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.erogeno, grupoEnum, parte);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString() + " solo se an desarrollado grupos normales y visuales");
			}
		}

		public void SetGrupoDeSensibilidadEstimulable(GrupoQueCompartenValores grupoEnum, ParteDelCuerpoHumano parte, TipoDeEstimulo tipo)
		{
			if (tipo == TipoDeEstimulo.tactil)
			{
				SetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.seinsibilidad, grupoEnum, parte);
				return;
			}
			throw new ArgumentOutOfRangeException(tipo.ToString() + " solo se an desarrollado grupos normales y visuales, sensibilidad NO puede ser visual, solo alguna tactil");
		}

		public void SetGrupoDePrivadaEstimulante(GrupoQueCompartenValores grupoEnum, ParteQuePuedeEstimular parteEstimualnte)
		{
			SetGrupo(m_currentPersonalidad.emociones.gruposDePartesEstimulantes.privacidad, grupoEnum, parteEstimualnte);
		}

		public void SetGrupoDeErogenaEstimulante(GrupoQueCompartenValores grupoEnum, ParteQuePuedeEstimular parteEstimualnte)
		{
			SetGrupo(m_currentPersonalidad.emociones.gruposDePartesEstimulantes.erogeno, grupoEnum, parteEstimualnte);
		}

		public void SetGrupoDeSensibilidadEstimulante(GrupoQueCompartenValores grupoEnum, ParteQuePuedeEstimular parteEstimualnte)
		{
			SetGrupo(m_currentPersonalidad.emociones.gruposDePartesEstimulantes.seinsibilidad, grupoEnum, parteEstimualnte);
		}

		public GrupoQueCompartenValores GetGrupoDePrivadaEstimulable(ParteDelCuerpoHumano parte, TipoDeEstimulo tipo)
		{
			return tipo switch
			{
				TipoDeEstimulo.visual => GetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.privacidadVisual, parte), 
				TipoDeEstimulo.tactil => GetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.privacidad, parte), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString() + " solo se an desarrollado grupos normales y visuales"), 
			};
		}

		public GrupoQueCompartenValores GetGrupoDeErogenaEstimulable(ParteDelCuerpoHumano parte, TipoDeEstimulo tipo)
		{
			return tipo switch
			{
				TipoDeEstimulo.visual => GetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.erogenoVisual, parte), 
				TipoDeEstimulo.tactil => GetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.erogeno, parte), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString() + " solo se an desarrollado grupos normales y visuales"), 
			};
		}

		public GrupoQueCompartenValores GetGrupoDeSensibilidadEstimulable(ParteDelCuerpoHumano parte, TipoDeEstimulo tipo)
		{
			if (tipo == TipoDeEstimulo.tactil)
			{
				return GetGrupo(m_currentPersonalidad.emociones.gruposDePartesHumanas.seinsibilidad, parte);
			}
			throw new ArgumentOutOfRangeException(tipo.ToString() + " solo se an desarrollado grupos normales y visuales, sensibilidad NO puede ser visual, solo alguna tactil");
		}

		public GrupoQueCompartenValores GetGrupoDePrivadaEstimulante(ParteQuePuedeEstimular parteEstimualnte)
		{
			return GetGrupo(m_currentPersonalidad.emociones.gruposDePartesEstimulantes.privacidad, parteEstimualnte);
		}

		public GrupoQueCompartenValores GetGrupoDeErogenaEstimulante(ParteQuePuedeEstimular parteEstimualnte)
		{
			return GetGrupo(m_currentPersonalidad.emociones.gruposDePartesEstimulantes.erogeno, parteEstimualnte);
		}

		public GrupoQueCompartenValores GetGrupoDeSensibilidadEstimulante(ParteQuePuedeEstimular parteEstimualnte)
		{
			return GetGrupo(m_currentPersonalidad.emociones.gruposDePartesEstimulantes.seinsibilidad, parteEstimualnte);
		}

		private static GrupoQueCompartenValores GetGrupo(PartesHumanasPorGrupo grupo, ParteDelCuerpoHumano parte)
		{
			return grupo.GetGrupoDeParte(parte);
		}

		private static GrupoQueCompartenValores GetGrupo(PartesEstimulantePorGrupo grupo, ParteQuePuedeEstimular parte)
		{
			return grupo.GetGrupoDeParte(parte);
		}

		private static void SetGrupo(PartesHumanasPorGrupo grupo, GrupoQueCompartenValores grupoEnum, ParteDelCuerpoHumano parte)
		{
			grupo.SetGrupoDeParte(parte, grupoEnum);
		}

		private static void SetGrupo(PartesEstimulantePorGrupo grupo, GrupoQueCompartenValores grupoEnum, ParteQuePuedeEstimular parte)
		{
			grupo.SetGrupoDeParte(parte, grupoEnum);
		}

		public HumanTraitScore GetTraitScore(TraitHumano trait)
		{
			if (m_traitsDic == null)
			{
				UpdateTraitsList();
			}
			if (m_traitsDic.TryGetValue(trait, out var value))
			{
				return value.score;
			}
			Trait trait2 = new Trait();
			trait2.score = HumanTraitScore.normal;
			trait2.trait = trait;
			m_traitsDic.Add(trait, trait2);
			return trait2.score;
		}

		public float GetModPorTraitHumano(TraitHumano trait, float normalValue = 1f, float distancePerLevel = 0.1f, float mod = 1f)
		{
			HumanTraitScore traitScore = GetTraitScore(trait);
			return traitScore switch
			{
				HumanTraitScore.normal => normalValue * mod, 
				HumanTraitScore.alto => (normalValue + distancePerLevel) * mod, 
				HumanTraitScore.muyAlto => (normalValue + distancePerLevel * 2f) * mod, 
				HumanTraitScore.bajo => 1f / (normalValue + distancePerLevel) * mod, 
				HumanTraitScore.muyBajo => 1f / (normalValue + distancePerLevel * 2f) * mod, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		public void SetTraitScore(TraitHumano trait, HumanTraitScore score)
		{
			if (m_traitsDic == null)
			{
				UpdateTraitsList();
			}
			if (m_traitsDic.TryGetValue(trait, out var value))
			{
				value.score = score;
				return;
			}
			Trait trait2 = new Trait();
			trait2.score = score;
			trait2.trait = trait;
			m_traitsDic.Add(trait, trait2);
		}

		public int IntensidadSpot(ref UmbralBasico.Estado estado)
		{
			if (estado.rango == UmbralBasico.RangoEstado.sinEstimulo)
			{
				return 0;
			}
			float num = deshonestidad;
			int result = estado.spotRango switch
			{
				UmbralBasico.RangoEstado.sinEstimulo => (estado.rango == UmbralBasico.RangoEstado.porEncima) ? 1 : (-1), 
				UmbralBasico.RangoEstado.enRango => 0, 
				UmbralBasico.RangoEstado.porDebajo => -1, 
				UmbralBasico.RangoEstado.porEncima => 1, 
				_ => throw new ArgumentOutOfRangeException(estado.spotRango.ToString()), 
			};
			if (num > 0.3333333f)
			{
				if (!Mathf.InverseLerp(0.3333333f, 1f, num).ProcMod())
				{
					return result;
				}
				return 1;
			}
			return result;
		}

		public bool InterestedInModeling(out float modelingScore)
		{
			modelingScore = GetTraitScore(TraitHumano.gustoPorModelaje).GetWeigthDeScore();
			return modelingScore >= 0.75f;
		}

		public bool InterestedInLingerieModeling(out float lingerieModelingScore)
		{
			lingerieModelingScore = GetTraitScore(TraitHumano.gustoPorModelajeUnderwear).GetWeigthDeScore() * GetTraitScore(TraitHumano.gustoPorModelaje).GetWeigthDeScore();
			return lingerieModelingScore >= 0.75f;
		}

		public bool InterestedInEroticModeling(out float eroticModelingScore)
		{
			eroticModelingScore = GetTraitScore(TraitHumano.gustoPorModelajeHerotico).GetWeigthDeScore() * GetTraitScore(TraitHumano.gustoPorModelajeUnderwear).GetWeigthDeScore() * GetTraitScore(TraitHumano.gustoPorModelaje).GetWeigthDeScore();
			return eroticModelingScore >= 0.75f;
		}

		public static void GetPreferredTreatmentForClientsWeights(HumanTraitScore nonSexualScoreEnum, HumanTraitScore softCoreScoreEnum, HumanTraitScore hardcoreScoreEnum, out float nonSexual, out float softCore, out float hardcore)
		{
			float weigthDeScore = nonSexualScoreEnum.GetWeigthDeScore();
			float weigthDeScore2 = softCoreScoreEnum.GetWeigthDeScore();
			float weigthDeScore3 = hardcoreScoreEnum.GetWeigthDeScore();
			nonSexual = MathfExtension.LerpConMedio(-1f, 0.0001f, 1f, weigthDeScore);
			softCore = MathfExtension.LerpConMedio(-1f, 0.0001f, 1f, weigthDeScore2);
			hardcore = MathfExtension.LerpConMedio(-1f, 0.0001f, 1f, weigthDeScore3);
			softCore = ((hardcore > 0f) ? Mathf.Clamp(softCore, 0.0001f, 1f) : softCore);
			nonSexual = ((softCore > 0f) ? Mathf.Clamp(nonSexual, 0.0001f, 1f) : nonSexual);
			nonSexual = Mathf.Clamp01(nonSexual);
			softCore = Mathf.Clamp01(softCore);
			hardcore = Mathf.Clamp01(hardcore);
		}

		public void GetPreferredTreatmentForClientsWeights(out float nonSexual, out float softCore, out float hardcore)
		{
			GetPreferredTreatmentForClientsWeights(GetTraitScore(TraitHumano.gustoPorTratoDeClientes), GetTraitScore(TraitHumano.gustoPorTratoEspecialDeClientes), GetTraitScore(TraitHumano.gustoPorTratoExplicitoDeClientes), out nonSexual, out softCore, out hardcore);
		}

		[Obsolete("debe implementarse de una forma mas profunda, no como post procesado, ej: cambiar los calculos generados de placer a rage", true)]
		public bool EsNegativo(ReaccionHumana reaccion)
		{
			return !reaccion.EsPositiva();
		}

		public bool EsPrivada(ParteDelCuerpoHumano parte, TipoDeEstimulo tipo)
		{
			bool result;
			switch (tipo)
			{
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.agarrante:
				result = parte.EsPrivadaSocialmenteTactil();
				break;
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				result = parte.EsPrivadaSocialmenteVisual();
				break;
			case TipoDeEstimulo.coital:
				result = parte.EsPrivadaSocialmenteCoital();
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			float num = Mathf.Max(exhibicionismo, perverticidad);
			if (num > 0.3333333f)
			{
				if (!Mathf.InverseLerp(0.3333333f, 1f, num).ProcMod())
				{
					return result;
				}
				return false;
			}
			return result;
		}

		public RestriccionDeEdad ObtenerRestriccion()
		{
			PersonalidadDinamica rasgos = currentPersonalidad.personalidad.rasgos;
			float num = rasgos.Get(PersonalidadRasgo.concienciaNormativa) / 100f;
			float value = rasgos.Get(PersonalidadRasgo.aperturaAlCambio) / 100f - num;
			value = Mathf.Clamp(value, -1f, 1f);
			float t = Mathf.InverseLerp(-1f, 1f, value).OutPow(1.2f);
			return Mathf.RoundToInt(Mathf.Lerp(0.51f, 3.49f, t)) switch
			{
				1 => RestriccionDeEdad.pelados, 
				2 => RestriccionDeEdad.adolecentes, 
				3 => RestriccionDeEdad.adultos, 
				_ => RestriccionDeEdad.None, 
			};
		}

		public float CalcularModificadorDeRespuesta(out float overFlowMod, TipoDeRespuestaDeDialogoDePlayer tipo, float puntajeDeTipo, float modExpancion = 1f)
		{
			if (tipo == TipoDeRespuestaDeDialogoDePlayer.None)
			{
				throw new NotSupportedException();
			}
			puntajeDeTipo = Mathf.Clamp(puntajeDeTipo, 0f, 100f);
			HumanTraitScore humanTraitScore = tipo switch
			{
				TipoDeRespuestaDeDialogoDePlayer.normal => GetTraitScore(TraitHumano.gustoPorNormales), 
				TipoDeRespuestaDeDialogoDePlayer.timida => GetTraitScore(TraitHumano.gustoPorTimidos), 
				TipoDeRespuestaDeDialogoDePlayer.intelectual => GetTraitScore(TraitHumano.gustoPorIntelectuales), 
				TipoDeRespuestaDeDialogoDePlayer.pedante => GetTraitScore(TraitHumano.gustoPorPatanes), 
				TipoDeRespuestaDeDialogoDePlayer.confiada => GetTraitScore(TraitHumano.gustoPorConfiados), 
				TipoDeRespuestaDeDialogoDePlayer.pervertida => GetTraitScore(TraitHumano.gustoPorPervertidos), 
				TipoDeRespuestaDeDialogoDePlayer.mLady => GetTraitScore(TraitHumano.gustoPorAutistas), 
				TipoDeRespuestaDeDialogoDePlayer.lujosa => GetTraitScore(TraitHumano.gustoPorDinero), 
				TipoDeRespuestaDeDialogoDePlayer.humilde => GetTraitScore(TraitHumano.gustoPorHumildad), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			RangeValueV2 intervalo = humanTraitScore switch
			{
				HumanTraitScore.normal => new RangeValueV2(0.0001f, 30f), 
				HumanTraitScore.alto => new RangeValueV2(0.0001f, 65f), 
				HumanTraitScore.muyAlto => new RangeValueV2(0.0001f, 100f), 
				HumanTraitScore.bajo => new RangeValueV2(0.0001f, 15f), 
				HumanTraitScore.muyBajo => new RangeValueV2(0.0001f, 2f), 
				_ => throw new ArgumentOutOfRangeException(humanTraitScore.ToString()), 
			};
			intervalo.Expandir(modExpancion);
			UmbralBasico.Estado estado = UmbralBasico.Calcular(puntajeDeTipo, Time.deltaTime, UmbralBasico.TipoDeCambio.unico, intervalo, 1f, SpotBonuses.none, 0.99f);
			if (estado.rango == UmbralBasico.RangoEstado.enRango)
			{
				overFlowMod = 0f;
			}
			else
			{
				overFlowMod = estado.offsetMod;
			}
			return estado.estimulacionGeneradaEnFrame.OutPow(3f);
		}

		public void CalcularModificadorDeRespuestaV2(out float mod, out float overFlowMod, TipoDeRespuestaDeDialogoDePlayer tipo, float puntajeDeTipo, float modExpancion = 1f)
		{
			if (tipo == TipoDeRespuestaDeDialogoDePlayer.None)
			{
				throw new NotSupportedException();
			}
			float num = MathfExtension.LerpConMedio(5f / 6f, 1f, 1.2f, sumicion);
			puntajeDeTipo = Mathf.Clamp(puntajeDeTipo, 0f, 100f);
			HumanTraitScore humanTraitScore = tipo switch
			{
				TipoDeRespuestaDeDialogoDePlayer.normal => GetTraitScore(TraitHumano.gustoPorNormales), 
				TipoDeRespuestaDeDialogoDePlayer.timida => GetTraitScore(TraitHumano.gustoPorTimidos), 
				TipoDeRespuestaDeDialogoDePlayer.intelectual => GetTraitScore(TraitHumano.gustoPorIntelectuales), 
				TipoDeRespuestaDeDialogoDePlayer.pedante => GetTraitScore(TraitHumano.gustoPorPatanes), 
				TipoDeRespuestaDeDialogoDePlayer.confiada => GetTraitScore(TraitHumano.gustoPorConfiados), 
				TipoDeRespuestaDeDialogoDePlayer.pervertida => GetTraitScore(TraitHumano.gustoPorPervertidos), 
				TipoDeRespuestaDeDialogoDePlayer.mLady => GetTraitScore(TraitHumano.gustoPorAutistas), 
				TipoDeRespuestaDeDialogoDePlayer.lujosa => GetTraitScore(TraitHumano.gustoPorDinero), 
				TipoDeRespuestaDeDialogoDePlayer.humilde => GetTraitScore(TraitHumano.gustoPorHumildad), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
			RangeValueV2 intervalo = humanTraitScore switch
			{
				HumanTraitScore.normal => new RangeValueV2(0.0001f, 25f), 
				HumanTraitScore.alto => new RangeValueV2(0.0001f, 55f), 
				HumanTraitScore.muyAlto => new RangeValueV2(0.0001f, 100f), 
				HumanTraitScore.bajo => new RangeValueV2(0.0001f, 12f), 
				HumanTraitScore.muyBajo => new RangeValueV2(0.0001f, 5f), 
				_ => throw new ArgumentOutOfRangeException(humanTraitScore.ToString()), 
			};
			intervalo.Expandir(modExpancion * num);
			UmbralBasico.Estado estado = UmbralBasico.Calcular(puntajeDeTipo, Time.deltaTime, UmbralBasico.TipoDeCambio.unico, intervalo, 1f, SpotBonuses.none, 1f);
			if (estado.rango == UmbralBasico.RangoEstado.porEncima && estado.offsetMod >= 1f)
			{
				overFlowMod = estado.offsetMod - 1f;
			}
			else
			{
				overFlowMod = 0f;
			}
			mod = estado.estimulacionGeneradaEnFrame.OutPow(2f);
		}

		public TipoDeRespuestaDeDialogoDeHeroina ObtenerTipoDeRespuestaSegunPersonalidadYEmociones()
		{
			float item = 0.3333333f;
			float item2 = perverticidad;
			float item3 = iRespeto;
			float item4 = timidez;
			m_ArrayTempTipoDeRespuesta[0] = (TipoDeRespuestaDeDialogoDeHeroina.amable, item);
			m_ArrayTempTipoDeRespuesta[1] = (TipoDeRespuestaDeDialogoDeHeroina.pervertida, item2);
			m_ArrayTempTipoDeRespuesta[2] = (TipoDeRespuestaDeDialogoDeHeroina.grosera, item3);
			m_ArrayTempTipoDeRespuesta[3] = (TipoDeRespuestaDeDialogoDeHeroina.timida, item4);
			return m_ArrayTempTipoDeRespuesta.MaxByOrDefault(((TipoDeRespuestaDeDialogoDeHeroina, float) par) => par.Item2).Item1;
		}

		private static float GetEmoGain(float w, float min = 0.5f, float max = 2f)
		{
			w = w.OutInPow(2f, 2f, 0.5f);
			return MathfExtension.LerpConMedio(min, 1f, max, w);
		}

		public TipoSexual ObtenerMayorSexual(out float w)
		{
			float a = dominanciaPorPersonalidad;
			float b = masoquismoPorPersonalidad;
			float c = hibristofiliaPorPersonalidad;
			float d = sumicionPorPersonalidad;
			MathfExtension.ExagerarWeigths(ref a, ref b, ref c, ref d, 3f);
			float item = a - (b + c + d);
			float item2 = b - (a + c + d);
			float item3 = c - (b + a + d);
			float item4 = d - (b + c + a);
			m_ArrayTempTiposSexual[0] = (TipoSexual.dominante, item);
			m_ArrayTempTiposSexual[1] = (TipoSexual.masoquista, item2);
			m_ArrayTempTiposSexual[2] = (TipoSexual.hibristofilia, item3);
			m_ArrayTempTiposSexual[3] = (TipoSexual.sumisa, item4);
			(TipoSexual, float) tuple = m_ArrayTempTiposSexual.MaxByOrDefault(((TipoSexual, float) par) => par.Item2);
			if (tuple.Item2 < 0.3333333f)
			{
				w = 0f;
				return TipoSexual.None;
			}
			w = Mathf.InverseLerp(0.3333333f, 1f, tuple.Item2);
			return tuple.Item1;
		}

		public TraitHumano? ObtenerMayorTrait(IReadOnlyList<TraitHumano> seleccion, float minScore = 0f)
		{
			try
			{
				for (int i = 1; i < seleccion.Count; i++)
				{
					TraitHumano traitHumano = seleccion[i];
					float weigthDeScore = GetTraitScore(traitHumano).GetWeigthDeScore();
					if (weigthDeScore >= minScore)
					{
						m_TempTraitHumanoScores.Add((traitHumano, weigthDeScore));
					}
				}
				if (m_TempTraitHumanoScores.Count == 0)
				{
					return null;
				}
				(TraitHumano, float) tuple = m_TempTraitHumanoScores[0];
				TraitHumano value = tuple.Item1;
				float num = tuple.Item2;
				for (int j = 1; j < m_TempTraitHumanoScores.Count; j++)
				{
					(TraitHumano, float) tuple2 = m_TempTraitHumanoScores[j];
					if (tuple2.Item2 > num)
					{
						(value, num) = tuple2;
					}
				}
				return value;
			}
			finally
			{
				m_TempTraitHumanoScores.Clear();
			}
		}

		public Tipo ObtenerTipoMayor(bool IgnorarEmociones, ICollection<int> seleccion = null, bool seleccionEsParaIgnorar = true)
		{
			try
			{
				IReadOnlyList<int> enumValoresInt = typeof(Tipo).GetEnumValoresInt();
				for (int i = 0; i < enumValoresInt.Count; i++)
				{
					Tipo tipo = (Tipo)enumValoresInt[i];
					if (tipo == Tipo.All)
					{
						continue;
					}
					if (seleccion != null)
					{
						bool flag = seleccion.Contains(enumValoresInt[i]);
						if ((seleccionEsParaIgnorar && flag) || (!seleccionEsParaIgnorar && !flag))
						{
							continue;
						}
					}
					float item;
					switch (tipo)
					{
					case Tipo.None:
					case Tipo.neutral:
						item = 0f;
						break;
					case Tipo.grosero:
						item = (IgnorarEmociones ? dominanciaPorPersonalidad : iRespeto);
						break;
					case Tipo.pervertido:
						item = (IgnorarEmociones ? perverticidadPorPersonalidad : perverticidad);
						break;
					case Tipo.timido:
						item = (IgnorarEmociones ? timidezPorPersonalidad : timidez);
						break;
					case Tipo.sumiso:
						item = (IgnorarEmociones ? sumicionPorPersonalidad : sumicion);
						break;
					case Tipo.exhibicionista:
						item = (IgnorarEmociones ? exhibicionismoPorPersonalidad : exhibicionismo);
						break;
					case Tipo.extrovertido:
						item = (IgnorarEmociones ? extroversionPorPersonalidad : extroversion);
						break;
					case Tipo.respetuoso:
						item = (IgnorarEmociones ? respetoPorPersonalidad : respeto);
						break;
					case Tipo.honesto:
						item = (IgnorarEmociones ? honestidadPorPersonalidad : honestidad);
						break;
					default:
						throw new ArgumentOutOfRangeException(tipo.ToString());
					}
					m_TempTipos.Add((tipo, item));
				}
				Tipo tipo2;
				if (m_TempTipos.Count == 0)
				{
					tipo2 = Tipo.neutral;
				}
				else
				{
					(Tipo, float) tuple = m_TempTipos.MaxByOrDefault(((Tipo, float) it) => it.Item2);
					if (!(tuple.Item2 < 0.3333333f))
					{
						(tipo2, _) = tuple;
					}
					else
					{
						tipo2 = Tipo.neutral;
					}
				}
				if (tipo2 != Tipo.neutral)
				{
					return tipo2;
				}
				if (seleccion == null || (!seleccionEsParaIgnorar && seleccion.Contains(1)) || (seleccionEsParaIgnorar && !seleccion.Contains(1)))
				{
					return tipo2;
				}
				return Tipo.None;
			}
			finally
			{
				m_TempTipos.Clear();
			}
		}

		public Tipo ObtenerTipoMayorDeCurrentFrame(bool IgnorarEmociones, IList<int> seleccion = null, bool seleccionEsParaIgnorar = true, bool forzarActualizacion = false)
		{
			(bool, Tipo, bool) key = (IgnorarEmociones, seleccion?.ToFlags<Tipo>() ?? Tipo.All, seleccionEsParaIgnorar);
			if (!m_updateDeSeleccionDeFlags.TryGetValue(key, out var value))
			{
				value = ForcedUpdateId.Create(-1);
				m_updateDeSeleccionDeFlags.Add(key, value);
			}
			if (!m_mayorTipoDeSeleccionDeFlags.TryGetValue(key, out var value2))
			{
				value2 = Tipo.None;
				m_mayorTipoDeSeleccionDeFlags.Add(key, value2);
			}
			if (forzarActualizacion || !value.IsCurrent())
			{
				value2 = ObtenerTipoMayor(IgnorarEmociones, seleccion, seleccionEsParaIgnorar);
				m_updateDeSeleccionDeFlags[key] = ForcedUpdateId.current;
				m_mayorTipoDeSeleccionDeFlags[key] = value2;
			}
			return value2;
		}
	}
}
