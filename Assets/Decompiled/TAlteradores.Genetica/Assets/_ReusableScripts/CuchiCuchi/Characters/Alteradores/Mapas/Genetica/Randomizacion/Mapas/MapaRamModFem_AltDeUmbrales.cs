using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.Umbrales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Randomizacion.Mapas
{
	[CreateAssetMenu(fileName = "MapaRamModFem_AltDeUmbrales", menuName = "Objetos/Genetica/Randomizado/Mapas de Alteradores De Umbrales")]
	public class MapaRamModFem_AltDeUmbrales : MapaDeModificacionDeRandomizadoParaAltDeUmbral
	{
		protected override IDictionary<Type, ValueTupleAltUmbral> ObtenerNombresDeTyposDeAlteradoresHolder()
		{
			return new Dictionary<Type, ValueTupleAltUmbral>
			{
				{
					typeof(AlteracionesDePlacerPorCaricias),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorCaricias"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorCaricias"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorCaricias"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorCaricias"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorCaricias"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorCaricias"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorPenetracion),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracion"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracion"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracion"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracion"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracion"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracion"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorPenetracionApertura),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionApertura"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionApertura"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionApertura"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionApertura"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionApertura"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionApertura"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorPenetracionMovimiento),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionMovimiento"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionMovimiento"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionMovimiento"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionMovimiento"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionMovimiento"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionMovimiento"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorPenetracionProfundidad_Vaginal),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionProfundidad_Vaginal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionProfundidad_Vaginal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionProfundidad_Vaginal"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Vaginal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Vaginal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Vaginal"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorPenetracionProfundidad_Anal),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionProfundidad_Anal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionProfundidad_Anal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionProfundidad_Anal"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Anal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Anal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Anal"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorPenetracionAnchura_Vaginal),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionAnchura_Vaginal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionAnchura_Vaginal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionAnchura_Vaginal"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Vaginal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Vaginal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Vaginal"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorPenetracionAnchura_Anal),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionAnchura_Anal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionAnchura_Anal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionAnchura_Anal"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Anal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Anal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Anal"), 3f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorPenetracionProfundidad_Vaginal),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionProfundidad_Vaginal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionProfundidad_Vaginal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionProfundidad_Vaginal"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Vaginal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Vaginal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Vaginal"), 3f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorPenetracionProfundidad_Anal),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionProfundidad_Anal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionProfundidad_Anal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionProfundidad_Anal"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Anal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Anal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Anal"), 3f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorPenetracionAnchura_Vaginal),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionAnchura_Vaginal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionAnchura_Vaginal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionAnchura_Vaginal"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Vaginal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Vaginal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Vaginal"), 3f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorPenetracionAnchura_Anal),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionAnchura_Anal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionAnchura_Anal"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionAnchura_Anal"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Anal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Anal"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Anal"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorPenetracionProfundidad_Facial),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionProfundidad_Facial"), 4f, 4f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionProfundidad_Facial"), 4f, 4f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionProfundidad_Facial"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Facial"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Facial"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionProfundidad_Facial"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorPenetracionAnchura_Facial),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionAnchura_Facial"), 4f, 4f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorPenetracionAnchura_Facial"), 4f, 4f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorPenetracionAnchura_Facial"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Facial"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Facial"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorPenetracionAnchura_Facial"), 3f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorPenetracionProfundidad_Facial),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionProfundidad_Facial"), 4f, 4f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionProfundidad_Facial"), 4f, 4f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionProfundidad_Facial"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Facial"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Facial"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionProfundidad_Facial"), 3f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorPenetracionAnchura_Facial),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionAnchura_Facial"), 4f, 4f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionAnchura_Facial"), 4f, 4f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionAnchura_Facial"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Facial"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Facial"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionAnchura_Facial"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorMirar),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorMirar"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorMirar"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorMirar"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorMirar"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorMirar"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorMirar"), 3f, 2f))
				},
				{
					typeof(AlteracionesDePlacerPorSerMirado),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorSerMirado"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("PlacerPorSerMirado"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("PlacerPorSerMirado"), 3.33f, 3f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorSerMirado"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorSerMirado"), 3f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("PlacerPorSerMirado"), 3f, 2f))
				},
				{
					typeof(AlteracionesDeRagePorCaricias),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorCaricias"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorCaricias"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorCaricias"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorCaricias"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorCaricias"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorCaricias"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeRagePorGolpes),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorGolpes"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorGolpes"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorGolpes"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorGolpes"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorGolpes"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorGolpes"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeRagePorPenetracion),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorPenetracion"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorPenetracion"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorPenetracion"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPenetracion"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPenetracion"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPenetracion"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeRagePorMirar),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorMirar"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorMirar"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorMirar"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorMirar"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorMirar"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorMirar"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeRagePorSerMirado),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorSerMirado"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorSerMirado"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorSerMirado"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorSerMirado"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorSerMirado"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorSerMirado"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeRagePorDesvestidura),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorDesvestidura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorDesvestidura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorDesvestidura"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorDesvestidura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorDesvestidura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorDesvestidura"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeRagePorPeticionDesvestidura),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorPeticionDesvestidura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorPeticionDesvestidura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorPeticionDesvestidura"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPeticionDesvestidura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPeticionDesvestidura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPeticionDesvestidura"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeRagePorEjecutarPose),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorEjecutarPose"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorEjecutarPose"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorEjecutarPose"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorEjecutarPose"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorEjecutarPose"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorEjecutarPose"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeRagePorPeticionEjecutarPose),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorPeticionEjecutarPose"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("RagePorPeticionEjecutarPose"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("RagePorPeticionEjecutarPose"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPeticionEjecutarPose"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPeticionEjecutarPose"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("RagePorPeticionEjecutarPose"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorCaricias),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorCaricias"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorCaricias"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorCaricias"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorCaricias"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorCaricias"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorCaricias"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorGolpes),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorGolpes"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorGolpes"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorGolpes"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorGolpes"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorGolpes"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorGolpes"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorPenetracion),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracion"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracion"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracion"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracion"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracion"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracion"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorPenetracionApertura),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionApertura"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionApertura"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionApertura"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionApertura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionApertura"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionApertura"), 2f, 2f))
				},
				{
					typeof(AlteracionesDeDolorPorPenetracionMovimiento),
					new ValueTupleAltUmbral((AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionMovimiento"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreIntervalo("DolorPorPenetracionMovimiento"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreGeneracion("DolorPorPenetracionMovimiento"), 2.5f, 2.5f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionMovimiento"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionMovimiento"), 2f, 2f), (AlteracionesDeDatosDeUmbral.ObtenerNombreSpot("DolorPorPenetracionMovimiento"), 2f, 2f))
				}
			};
		}
	}
}
