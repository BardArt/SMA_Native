using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeEmociones", menuName = "Objetos/Emociones/MapaDeEmociones")]
	public class MapaDeEmociones : ScriptableObject, ICloneable
	{
		[Serializable]
		public class ModificadoresDeIntervalosSegunGrupo_Estimulados
		{
			[Serializable]
			public class InteraccionesSoloIncrementos
			{
				public FloatPorGrupoDicc incPorCaricias;

				public FloatPorGrupoDicc incPorPenetracion;
			}

			[Serializable]
			public class Interacciones
			{
				public Par porCaricias = new Par();

				[Tooltip("para velocidad, apertura, movimiento")]
				public Par porPenetracionVelAperMov = new Par();

				[HideInInspector]
				[Obsolete("")]
				public Par porPenetracionProfundidad = new Par();

				public Par porPenetracionAnchura = new Par();
			}

			[Serializable]
			public class Par
			{
				public FloatPorGrupoDicc incremento;

				public FloatPorGrupoDicc expancion;
			}

			public Interacciones erogeno = new Interacciones();

			public InteraccionesSoloIncrementos privacidad = new InteraccionesSoloIncrementos();

			public Interacciones sensibilidad = new Interacciones();
		}

		[Serializable]
		public class ModificadoresDeIntervalosSegunGrupo_Estimulantes
		{
			[Serializable]
			public class InteraccionesSoloIncrementos
			{
				public FloatPorGrupoDicc incPorCaricias;

				public FloatPorGrupoDicc incPorPenetracion;
			}

			[Serializable]
			public class Interacciones
			{
				public Par porCaricias = new Par();

				public Par porPenetracion = new Par();
			}

			[Serializable]
			public class Par
			{
				public FloatPorGrupoDicc incremento;

				public FloatPorGrupoDicc expancion;
			}

			public Interacciones erogeno = new Interacciones();

			public InteraccionesSoloIncrementos privacidad = new InteraccionesSoloIncrementos();

			public Interacciones sensibilidad = new Interacciones();
		}

		[Serializable]
		public class ModificadoresDeIntervalosSegunEmocion
		{
			[Serializable]
			public class InteracionesRage : InteraccionesConcentArousal
			{
				public ModificadoresSegunConcentArousal porVer = new ModificadoresSegunConcentArousal();

				public ModificadoresSegunConcentArousalAdvance porSiendoVisto = new ModificadoresSegunConcentArousalAdvance();

				public ModificadoresSegunConcentArousal porSerDesvestidoPorOtro = new ModificadoresSegunConcentArousal();

				public ModificadoresSegunConcentArousal porSerDesvestidoPorSiMismo = new ModificadoresSegunConcentArousal();

				public ModificadoresSegunConcentArousal porEjecucionDePosePorOtro = new ModificadoresSegunConcentArousal();

				public ModificadoresSegunConcentArousal porEjecucionDePosePorSiMismo = new ModificadoresSegunConcentArousal();
			}

			[Serializable]
			public class InteraccionesPlacer
			{
				public ModificadoresSegunPlacerArousal porPenetracionProfundidad = new ModificadoresSegunPlacerArousal();

				public ModificadoresSegunPlacerArousal porPenetracionAnchura = new ModificadoresSegunPlacerArousal();

				public ModificadoresSegunPlacerArousal porPenetracionMovimiento = new ModificadoresSegunPlacerArousal();

				public ModificadoresSegunPlacerArousal porPenetracionApertura = new ModificadoresSegunPlacerArousal();

				public ModificadoresSegunPlacerArousal porPenetracion = new ModificadoresSegunPlacerArousal();

				public ModificadoresSegunPlacerArousal porCaricias = new ModificadoresSegunPlacerArousal();

				public ModificadoresSegunPlacerArousal porVer = new ModificadoresSegunPlacerArousal();

				public ModificadoresSegunPlacerArousal porSiendoVisto = new ModificadoresSegunPlacerArousal();
			}

			[Serializable]
			public class InteraccionesCaricaiasPlacerArousal : InteraccionesCaricias<ModificadoresSegunPlacerArousal>
			{
			}

			[Serializable]
			public class InteraccionesPlacerArousal : InteraccionesCompletas<ModificadoresSegunPlacerArousal>
			{
			}

			[Serializable]
			public class InteraccionesConcentArousal : InteraccionesBasicas<ModificadoresSegunConcentArousalAdvance>
			{
			}

			public abstract class InteraccionesCaricias<Tmapa> where Tmapa : new()
			{
				public Tmapa porCaricias = new Tmapa();
			}

			public abstract class InteraccionesBasicas<Tmapa> : InteraccionesCaricias<Tmapa> where Tmapa : new()
			{
				public Tmapa porPenetracion = new Tmapa();
			}

			public abstract class InteraccionesCompletas<Tmapa> : InteraccionesBasicas<Tmapa> where Tmapa : new()
			{
				public Tmapa porPenetracionProfundidad = new Tmapa();

				public Tmapa porPenetracionAnchura = new Tmapa();

				public Tmapa porPenetracionMovimiento = new Tmapa();

				public Tmapa porPenetracionApertura = new Tmapa();
			}

			[Serializable]
			public class ModificadoresSegunConcentArousal
			{
				public FloatPorGrupoDicc concentRequeridoPorGrupo;

				public ModifcadorDeIntervalo concentVsArousal;
			}

			[Serializable]
			public class ModificadoresSegunConcentArousalAdvance : ModificadoresSegunConcentArousal
			{
				[Tooltip("segun la parte interactuando, es decir pene y mano modificar de manera diferente")]
				public FloatPorGrupoDicc modificadorDeConcentRequeridoPorGrupoEstimulante;

				public ModifcadorDeIntervalo cambioVsArousal;
			}

			[Serializable]
			public class ModificadoresSegunPlacerArousal
			{
				public ModifcadorDeIntervalo vsPlacer;

				public ModifcadorDeIntervalo vsArousal;
			}

			public InteraccionesPlacer placer = new InteraccionesPlacer();

			public InteracionesRage rage = new InteracionesRage();

			public InteraccionesCaricaiasPlacerArousal rage_Golpes = new InteraccionesCaricaiasPlacerArousal();

			public InteraccionesPlacerArousal dolor = new InteraccionesPlacerArousal();
		}

		[Serializable]
		public class UmbralData
		{
			[Serializable]
			public class UmbralesDeEmocionDeAcciones
			{
				public DatosDeUmbral PorOtros;

				public DatosDeUmbral porSiMismo;
			}

			[Serializable]
			public class UmbralesDeEmocionPenetracionCompleta : UmbralesDeEmocionPenetracionAdvance
			{
				[HideInInspector]
				[Obsolete("", true)]
				public DatosDeUmbral porProfundidadVaginal;

				public DatosDeUmbralSinIntervalo porProfundidadVaginalV2;

				public DatosDeUmbral porAnchuraVaginal;

				[HideInInspector]
				[Obsolete("", true)]
				public DatosDeUmbral porProfundidadAnal;

				public DatosDeUmbralSinIntervalo porProfundidadAnalV2;

				public DatosDeUmbral porAnchuraAnal;
			}

			[Serializable]
			public class UmbralesDeEmocionPenetracionCompleta_ConBoca : UmbralesDeEmocionPenetracionCompleta
			{
				[HideInInspector]
				[Obsolete("", true)]
				public DatosDeUmbral porPenetracionFacialProfundidad;

				public DatosDeUmbralSinIntervalo porPenetracionFacialProfundidadV2;

				public DatosDeUmbral porPenetracionFacialAnchura;
			}

			[Serializable]
			public class UmbralesDeEmocionPenetracionAdvance : UmbralesDeEmocionPenetracionBasica
			{
				public DatosDeUmbral porPenetracionApertura;

				public DatosDeUmbral porPenetracionMovimiento;
			}

			[Serializable]
			public class UmbralesDeEmocionPenetracionBasica
			{
				public DatosDeUmbral porPenetracion;
			}

			[Serializable]
			public class UmbralesDeEmocionCaricias
			{
				public DatosDeUmbral porCaricias;
			}

			[Serializable]
			public class UmbralesDeEmocionGolpes : UmbralesDeEmocionCaricias
			{
				public DatosDeUmbral porGolpes;
			}

			[Serializable]
			public class UmbralesDeEmocionVision
			{
				public DatosDeUmbral mirando;

				public DatosDeUmbral siendoMirado;
			}

			[Header("Placer")]
			public UmbralesDeEmocionCaricias placer_Caricias = new UmbralesDeEmocionCaricias();

			public UmbralesDeEmocionPenetracionCompleta_ConBoca placer_Penetracion = new UmbralesDeEmocionPenetracionCompleta_ConBoca();

			public UmbralesDeEmocionVision placer_Vision = new UmbralesDeEmocionVision();

			[Header("Rage")]
			public UmbralesDeEmocionGolpes rage_Caricias = new UmbralesDeEmocionGolpes();

			public UmbralesDeEmocionPenetracionBasica rage_Penetracion = new UmbralesDeEmocionPenetracionBasica();

			public UmbralesDeEmocionVision rage_Vision = new UmbralesDeEmocionVision();

			public UmbralesDeEmocionDeAcciones rage_Desvestidura = new UmbralesDeEmocionDeAcciones();

			public UmbralesDeEmocionDeAcciones rage_EjecucionDePose = new UmbralesDeEmocionDeAcciones();

			[Header("Dolor")]
			public UmbralesDeEmocionGolpes dolor_Caricias = new UmbralesDeEmocionGolpes();

			public UmbralesDeEmocionPenetracionCompleta_ConBoca dolor_Penetracion = new UmbralesDeEmocionPenetracionCompleta_ConBoca();
		}

		[Serializable]
		public class MaxEmocionValuePorGrupo
		{
			public MaxPlacerPorGrupo placer;

			public FloatPorGrupoDicc placerModificacionAlArousalMaximo;
		}

		[Serializable]
		public class ModificadoresDeGeneradoPorGrupo
		{
			public FloatPorGrupoDicc erogenoEstimulados;

			public FloatPorGrupoDicc erogenoEstimulantes;

			public FloatPorGrupoDicc erogenoVisualEstimulados;

			public FloatPorGrupoDicc privacidadEstimulados;

			public FloatPorGrupoDicc privacidadEstimulantes;

			public FloatPorGrupoDicc privacidadVisualEstimulantes;

			public FloatPorGrupoDicc seinsibilidadEstimulados;

			public FloatPorGrupoDicc seinsibilidadEstimulantes;
		}

		[Serializable]
		public class GruposDePartesHumanas
		{
			public PartesHumanasPorGrupo seinsibilidad;

			public PartesHumanasPorGrupo erogeno;

			public PartesHumanasPorGrupo erogenoVisual;

			public PartesHumanasPorGrupo privacidad;

			public PartesHumanasPorGrupo privacidadVisual;
		}

		[Serializable]
		public class GruposDePartesEstimulantes
		{
			public PartesEstimulantePorGrupo seinsibilidad;

			public PartesEstimulantePorGrupo erogeno;

			public PartesEstimulantePorGrupo privacidad;
		}

		[Header("Confprmacion de grupos segun partes")]
		public GruposDePartesHumanas gruposDePartesHumanas = new GruposDePartesHumanas();

		public GruposDePartesEstimulantes gruposDePartesEstimulantes = new GruposDePartesEstimulantes();

		[Header("max emocion por grupo de cada tipo de emocion")]
		[Header("OJO recordar que max emos estan en configuracion global")]
		public MaxEmocionValuePorGrupo maxEmocionValuePorGrupo = new MaxEmocionValuePorGrupo();

		[Header("datos de generacion de estimulacion")]
		public UmbralData umbralData = new UmbralData();

		[Header("modificadores De estimulacion Generada")]
		public ModificadoresDeGeneradoPorGrupo modificadoresDeGeneradoPorGrupo = new ModificadoresDeGeneradoPorGrupo();

		[Header("modificadores de intervalos Por Emocion")]
		public ModificadoresDeIntervalosSegunEmocion modificadoresDeIntervalosSegunEmocion = new ModificadoresDeIntervalosSegunEmocion();

		[Header("modificadores de intervalos Por Grupo de parte estimulada")]
		public ModificadoresDeIntervalosSegunGrupo_Estimulados modificadoresDeIntervalosSegunGrupo = new ModificadoresDeIntervalosSegunGrupo_Estimulados();

		[Header("modificadores de intervalos Por Grupo de parte Estimulante")]
		public ModificadoresDeIntervalosSegunGrupo_Estimulantes modificadoresDeIntervalosSegunGrupoEstimulante = new ModificadoresDeIntervalosSegunGrupo_Estimulantes();

		public object Clone()
		{
			return this.Clonar(clonarUnityObjects: true, clonarValores: false);
		}
	}
}
