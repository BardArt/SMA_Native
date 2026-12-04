using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Textos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public class GeneradorDeDialogosGenericosDeInteracciones : Singleton<GeneradorDeDialogosGenericosDeInteracciones>
	{
		[Serializable]
		public class Par
		{
			public TipoDePersonaje tipoDePersonaje;

			public bool esMultiple;

			public DialogosLocalizadosDeTipoDeRespuesta respuestas;
		}

		public DialogosLocalizadosGenericos dialogosAccion;

		public DialogosLocalizadosGenericos dialogosAccion3Persona;

		public DialogosLocalizadosGenericos dialogosAccionPresente;

		public DialogosLocalizadosGenericos dialogosAccionPasado;

		public DialogosLocalizadosGenericos dialogosAccionConCosaPropia;

		public DialogosLocalizadosGenericos dialogosAccion3PersonaConCosaPropia;

		public DialogosLocalizadosGenericos dialogosAccionPresenteConCosaPropia;

		public DialogosLocalizadosGenericos dialogosAccionPasadoConCosaPropia;

		[Header("Los tipso de personaje a lenguaje humano")]
		public List<Par> tipoDePersonajesRespuestas = new List<Par>();

		private Dictionary<(TipoDePersonaje, bool), DialogosLocalizadosDeTipoDeRespuesta> m_respuestaDeTipoDePersonaje = new Dictionary<(TipoDePersonaje, bool), DialogosLocalizadosDeTipoDeRespuesta>();

		public IReadOnlyDictionary<(TipoDePersonaje, bool), DialogosLocalizadosDeTipoDeRespuesta> respuestaDeTipoDePersonaje => m_respuestaDeTipoDePersonaje;

		protected override void DoAwake()
		{
			base.DoAwake();
			for (int i = 0; i < tipoDePersonajesRespuestas.Count; i++)
			{
				Par par = tipoDePersonajesRespuestas[i];
				m_respuestaDeTipoDePersonaje.Add((par.tipoDePersonaje, par.esMultiple), par.respuestas);
			}
		}

		public DialogosLocalizadosGenericos[] GetDialogosGenericos()
		{
			return null;
		}

		public bool TryObtenerDialogoTipoDePersonaje(TipoDePersonaje tipoDePersonaje, bool plural, out string noMutado)
		{
			if (!m_respuestaDeTipoDePersonaje.TryGetValue((tipoDePersonaje, plural), out var value))
			{
				noMutado = null;
				return false;
			}
			noMutado = value.Obtener().NoMutado(0, Localizacion.US);
			return true;
		}

		public string ObtenerDialogoTipoDePersonaje(TipoDePersonaje tipoDePersonaje, bool plural)
		{
			DialogosLocalizadosDeTipoDeRespuesta dialogosLocalizadosDeTipoDeRespuesta = null;
			try
			{
				dialogosLocalizadosDeTipoDeRespuesta = m_respuestaDeTipoDePersonaje[(tipoDePersonaje, plural)];
			}
			catch (Exception)
			{
				throw;
			}
			return dialogosLocalizadosDeTipoDeRespuesta.Obtener().NoMutado(0, Localizacion.US);
		}

		public static string ObtenerDialogoGeneric(UnityEngine.Object contexto, DialogosLocalizadosGenericos sinCosaPropia, DialogosLocalizadosGenericos conCosaPropia, ObtenerDialogosUtil Util, Character modelo, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, ReaccionHumana reaccionHumana, DireccionDeEstimulo direccion, TipoDeEstimulo tipoDeEstimulo, bool usaParteEstimulada, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, string tag, bool ignorarRedundancia, bool ignorarContextoErrado, RestriccionDeEdad? restriccion)
		{
			DialogosLocalizadosGenericos lista = (usaParteEstimulada ? conCosaPropia : sinCosaPropia);
			return ObtenerDialogo(contexto, lista, Util, modelo, reaccionHumana, direccion, tipoDeEstimulo, estimulada, estimulante, tag, ignorarRedundancia, ignorarContextoErrado, tipoDeRespuesta, restriccion);
		}

		public static string ObtenerDialogo(UnityEngine.Object contexto, DialogosLocalizadosGenericos lista, ObtenerDialogosUtil Util, Character modelo, ReaccionHumana reaccionHumana, DireccionDeEstimulo direccion, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, string tag, bool ignorarRedundancia, bool ignorarContextoErrado, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, RestriccionDeEdad? restriccion)
		{
			Util.ReInit(modelo, contexto);
			if (!ObtenerDialogoHelper.ObtenerDialogo(Util, lista, tipoDeRespuesta, modelo, reaccionHumana, direccion, contexto, tipoDeEstimulo, estimulada, estimulante, tag, out var dialogo, ignorarRedundancia, ignorarContextoErrado, restriccion))
			{
				Debug.LogError("No se encontro dialogo", contexto);
				return "Error";
			}
			return dialogo;
		}
	}
}
