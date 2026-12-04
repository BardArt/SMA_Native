using System;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica
{
	[CreateAssetMenu(fileName = "SujetoMapasFemeninosDefectoGetter", menuName = "Objetos/Genetica/Sujeto Mapas Femeninos Defecto Getter")]
	public sealed class SujetoMapasFemeninosDefectoGetter : MapaSingleton<SujetoMapasFemeninosDefectoGetter>
	{
		[NonSerialized]
		private SujetoIdentificableNpcAlteradoresFemeninos m_default;

		[NonSerialized]
		private SujetoIdentificableNpcAlteradoresFemeninos m_african;

		[NonSerialized]
		private SujetoIdentificableNpcAlteradoresFemeninos m_anime;

		[NonSerialized]
		private SujetoIdentificableNpcAlteradoresFemeninos m_asian;

		[NonSerialized]
		private SujetoIdentificableNpcAlteradoresFemeninos m_latina;

		[NonSerialized]
		private SujetoIdentificableNpcAlteradoresFemeninos m_caucasica;

		[SerializeField]
		private MapaDeAlteracionesAparienciaFemeninaIndependiente m_aparienciaDefault;

		[SerializeField]
		private MapaDeAlteracionesAparienciaFemeninaBase m_aparienciaAfrican;

		[SerializeField]
		private MapaDeAlteracionesAparienciaFemeninaBase m_aparienciaAnime;

		[SerializeField]
		private MapaDeAlteracionesAparienciaFemeninaBase m_aparienciaAsian;

		[SerializeField]
		private MapaDeAlteracionesAparienciaFemeninaBase m_aparienciaLatina;

		[SerializeField]
		private MapaDeAlteracionesAparienciaFemeninaBase m_aparienciaCaucasica;

		[SerializeField]
		private MapaDeAlteracionesPersonalidadFemeninaIndependiente m_personalidad;

		public SujetoIdentificableNpcAlteradoresFemeninos @default
		{
			get
			{
				InitMapa(ref m_default, m_aparienciaDefault, m_personalidad);
				return m_default;
			}
		}

		public SujetoIdentificableNpcAlteradoresFemeninos african
		{
			get
			{
				InitMapa(ref m_african, m_aparienciaAfrican, m_personalidad);
				return m_african;
			}
		}

		public SujetoIdentificableNpcAlteradoresFemeninos anime
		{
			get
			{
				InitMapa(ref m_anime, m_aparienciaAnime, m_personalidad);
				return m_anime;
			}
		}

		public SujetoIdentificableNpcAlteradoresFemeninos asian
		{
			get
			{
				InitMapa(ref m_asian, m_aparienciaAsian, m_personalidad);
				return m_asian;
			}
		}

		public SujetoIdentificableNpcAlteradoresFemeninos latina
		{
			get
			{
				InitMapa(ref m_latina, m_aparienciaLatina, m_personalidad);
				return m_latina;
			}
		}

		public SujetoIdentificableNpcAlteradoresFemeninos caucasica
		{
			get
			{
				InitMapa(ref m_caucasica, m_aparienciaCaucasica, m_personalidad);
				return m_caucasica;
			}
		}

		public MapaDeAlteracionesPersonalidadFemeninaIndependiente personalidadDefaultMapa => m_personalidad;

		protected override void OnJuegoLanzado()
		{
			destruirMapas();
		}

		public void SetMaps(MapaDeAlteracionesAparienciaFemeninaIndependiente aparienciaDefault, MapaDeAlteracionesAparienciaFemeninaIndependiente aparienciaAfrican, MapaDeAlteracionesAparienciaFemeninaIndependiente aparienciaAnime, MapaDeAlteracionesAparienciaFemeninaIndependiente aparienciaAsian, MapaDeAlteracionesAparienciaFemeninaIndependiente aparienciaLatina, MapaDeAlteracionesAparienciaFemeninaIndependiente aparienciaCaucasica, MapaDeAlteracionesPersonalidadFemeninaIndependiente Personalidad)
		{
			if (MapaSingleton<SujetoMapasFemeninosDefectoGetter>.init)
			{
				throw new NotSupportedException("No se pueden cambiar los mapas despues q el mapa ha iniciado");
			}
			m_aparienciaDefault = aparienciaDefault;
			m_aparienciaAfrican = aparienciaAfrican;
			m_aparienciaAnime = aparienciaAnime;
			m_aparienciaAsian = aparienciaAsian;
			m_aparienciaLatina = aparienciaLatina;
			m_aparienciaCaucasica = aparienciaCaucasica;
			m_personalidad = Personalidad;
		}

		public SujetoIdentificableNpcAlteradoresFemeninos Random()
		{
			int num = UnityEngine.Random.Range(0, 6);
			return num switch
			{
				0 => @default, 
				1 => african, 
				2 => anime, 
				3 => asian, 
				4 => latina, 
				5 => caucasica, 
				_ => throw new ArgumentOutOfRangeException(num.ToString()), 
			};
		}

		private void OnDisable()
		{
			destruirMapas();
		}

		private void destruirMapas()
		{
			DestroyMapa(ref m_default);
			DestroyMapa(ref m_african);
			DestroyMapa(ref m_anime);
			DestroyMapa(ref m_asian);
			DestroyMapa(ref m_latina);
			DestroyMapa(ref m_caucasica);
		}

		private static void InitMapa(ref SujetoIdentificableNpcAlteradoresFemeninos mapa, MapaDeAlteracionesAparienciaFemeninaBase apariencia, MapaDeAlteracionesPersonalidadFemeninaBase personaldiad)
		{
			if (!(mapa != null))
			{
				mapa = ScriptableObject.CreateInstance<SujetoIdentificableNpcAlteradoresFemeninos>();
				string stringID = apariencia.name + " " + personaldiad.name;
				mapa.SetStringID(stringID);
				mapa.name = stringID;
				mapa.aparienciaFisicaMapa = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresAparienciaFemeninos>();
				mapa.personalidadMapa = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresPersonalidadFemeninos>();
				mapa.aparienciaFisicaMapa.SetStringID(apariencia.name);
				mapa.personalidadMapa.SetStringID(personaldiad.name);
				mapa.aparienciaFisicaMapa.name = apariencia.name;
				mapa.personalidadMapa.name = personaldiad.name;
				mapa.aparienciaFisicaMapa.@base = apariencia;
				mapa.personalidadMapa.@base = personaldiad;
			}
		}

		private static void DestroyMapa(ref SujetoIdentificableNpcAlteradoresFemeninos mapa)
		{
			if (!(mapa == null))
			{
				if (mapa.aparienciaFisicaMapa != null)
				{
					mapa.aparienciaFisicaMapa.@base = null;
				}
				if (mapa.personalidadMapa != null)
				{
					mapa.personalidadMapa.@base = null;
				}
				mapa.Destruir();
				mapa = null;
			}
		}
	}
}
