using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Globales
{
	public sealed class PalabrasDeDialogosGenericos : Singleton<PalabrasDeDialogosGenericos>
	{
		[Flags]
		public enum CompatibilidadConPartes
		{
			None = 0,
			siNoHayPartes = 1,
			siHayPartePropia = 2,
			siHayParteOther = 4,
			siHayParteOtherYSiHayPartePropia = 8
		}

		[Serializable]
		public class DialogosDeLocal
		{
			public DiccionaryEnum<TipoDePalabraGenerica, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> tipoDeRespuestaDeTipoDePalabras = new DiccionaryEnum<TipoDePalabraGenerica, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>((TipoDePalabraGenerica x) => (int)x);

			public Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesDeTipoDeRespuesta = new Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>();

			public Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> acciones3PersonaDeTipoDeRespuesta = new Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>();

			public Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> acciones3PersonaPluralDeTipoDeRespuesta = new Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>();

			public Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesConjugadasDeTipoDeRespuesta = new Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>();

			public Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesPluralesDeTipoDeRespuesta = new Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>();

			public Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesPresentesDeTipoDeRespuesta = new Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>();

			public Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesPasadoDeTipoDeRespuesta = new Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>();

			public DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesPersonalesDeTipoDeRespuesta = new DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>((ReaccionHumana x) => (int)x);

			public DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesPersonalesPluralesDeTipoDeRespuesta = new DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>((ReaccionHumana x) => (int)x);

			public DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesPresentesDeTipoDeRespuesta = new DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>((ReaccionHumana x) => (int)x);

			public DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesTerceraPersonaDeTipoDeRespuesta = new DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>((ReaccionHumana x) => (int)x);

			public DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesTerceraPersonaPluralesDeTipoDeRespuesta = new DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>((ReaccionHumana x) => (int)x);

			public DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> peticionesSerConjugadoDeTipoDeRespuesta = new DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>((ReaccionHumana x) => (int)x);

			public DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> sentimientoPerfectoDeTipoDeRespuesta = new DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>((ReaccionHumana x) => (int)x);

			public DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> peticionesPersonalesPositivasDeTipoDeRespuesta = new DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>((Personalidad.TipoDeRespuestaDeDialogoDeHeroina x) => (int)x);

			public DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> peticionesPersonalesNegativasDeTipoDeRespuesta = new DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>((Personalidad.TipoDeRespuestaDeDialogoDeHeroina x) => (int)x);

			public DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> peticionesPresentesPositivasDeTipoDeRespuesta = new DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>((Personalidad.TipoDeRespuestaDeDialogoDeHeroina x) => (int)x);

			public DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> peticionesPresentesNegativasDeTipoDeRespuesta = new DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>((Personalidad.TipoDeRespuestaDeDialogoDeHeroina x) => (int)x);

			public Dictionary<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> intensidadAdverbio = new Dictionary<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>();

			public Dictionary<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> intensidadAdjetivo = new Dictionary<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>>();

			public void Destruir()
			{
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> item in intensidadAdverbio)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item2 in item.Value)
					{
						if (item2.Value != null)
						{
							UnityEngine.Object.Destroy(item2.Value);
						}
					}
				}
				intensidadAdverbio = null;
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> item3 in intensidadAdjetivo)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item4 in item3.Value)
					{
						if (item4.Value != null)
						{
							UnityEngine.Object.Destroy(item4.Value);
						}
					}
				}
				intensidadAdjetivo = null;
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> peticionesSerConjugadoDeTipoDeRespuestum in peticionesSerConjugadoDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item5 in peticionesSerConjugadoDeTipoDeRespuestum.Value)
					{
						if (item5.Value != null)
						{
							UnityEngine.Object.Destroy(item5.Value);
						}
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> peticionesSerConjugadoDeTipoDeRespuestum2 in peticionesSerConjugadoDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item6 in peticionesSerConjugadoDeTipoDeRespuestum2.Value)
					{
						if (item6.Value != null)
						{
							UnityEngine.Object.Destroy(item6.Value);
						}
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> tipoDeRespuestaDeTipoDePalabra in tipoDeRespuestaDeTipoDePalabras)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item7 in tipoDeRespuestaDeTipoDePalabra.Value)
					{
						if (item7.Value != null)
						{
							UnityEngine.Object.Destroy(item7.Value);
						}
					}
				}
				foreach (KeyValuePair<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesDeTipoDeRespuestum in accionesDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item8 in accionesDeTipoDeRespuestum.Value)
					{
						if (item8.Value != null)
						{
							UnityEngine.Object.Destroy(item8.Value);
						}
					}
				}
				foreach (KeyValuePair<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> acciones3PersonaDeTipoDeRespuestum in acciones3PersonaDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item9 in acciones3PersonaDeTipoDeRespuestum.Value)
					{
						if (item9.Value != null)
						{
							UnityEngine.Object.Destroy(item9.Value);
						}
					}
				}
				foreach (KeyValuePair<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> acciones3PersonaPluralDeTipoDeRespuestum in acciones3PersonaPluralDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item10 in acciones3PersonaPluralDeTipoDeRespuestum.Value)
					{
						if (item10.Value != null)
						{
							UnityEngine.Object.Destroy(item10.Value);
						}
					}
				}
				foreach (KeyValuePair<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesConjugadasDeTipoDeRespuestum in accionesConjugadasDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item11 in accionesConjugadasDeTipoDeRespuestum.Value)
					{
						if (item11.Value != null)
						{
							UnityEngine.Object.Destroy(item11.Value);
						}
					}
				}
				foreach (KeyValuePair<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesPluralesDeTipoDeRespuestum in accionesPluralesDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item12 in accionesPluralesDeTipoDeRespuestum.Value)
					{
						if (item12.Value != null)
						{
							UnityEngine.Object.Destroy(item12.Value);
						}
					}
				}
				foreach (KeyValuePair<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesPresentesDeTipoDeRespuestum in accionesPresentesDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item13 in accionesPresentesDeTipoDeRespuestum.Value)
					{
						if (item13.Value != null)
						{
							UnityEngine.Object.Destroy(item13.Value);
						}
					}
				}
				foreach (KeyValuePair<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> accionesPasadoDeTipoDeRespuestum in accionesPasadoDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item14 in accionesPasadoDeTipoDeRespuestum.Value)
					{
						if (item14.Value != null)
						{
							UnityEngine.Object.Destroy(item14.Value);
						}
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesPersonalesDeTipoDeRespuestum in emocionesPersonalesDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item15 in emocionesPersonalesDeTipoDeRespuestum.Value)
					{
						if (item15.Value != null)
						{
							UnityEngine.Object.Destroy(item15.Value);
						}
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesPersonalesPluralesDeTipoDeRespuestum in emocionesPersonalesPluralesDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item16 in emocionesPersonalesPluralesDeTipoDeRespuestum.Value)
					{
						if (item16.Value != null)
						{
							UnityEngine.Object.Destroy(item16.Value);
						}
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesPresentesDeTipoDeRespuestum in emocionesPresentesDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item17 in emocionesPresentesDeTipoDeRespuestum.Value)
					{
						if (item17.Value != null)
						{
							UnityEngine.Object.Destroy(item17.Value);
						}
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesTerceraPersonaDeTipoDeRespuestum in emocionesTerceraPersonaDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item18 in emocionesTerceraPersonaDeTipoDeRespuestum.Value)
					{
						if (item18.Value != null)
						{
							UnityEngine.Object.Destroy(item18.Value);
						}
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> emocionesTerceraPersonaPluralesDeTipoDeRespuestum in emocionesTerceraPersonaPluralesDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item19 in emocionesTerceraPersonaPluralesDeTipoDeRespuestum.Value)
					{
						if (item19.Value != null)
						{
							UnityEngine.Object.Destroy(item19.Value);
						}
					}
				}
				foreach (KeyValuePair<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> sentimientoPerfectoDeTipoDeRespuestum in sentimientoPerfectoDeTipoDeRespuesta)
				{
					foreach (KeyValuePair<int, ListaDeDialogos> item20 in sentimientoPerfectoDeTipoDeRespuestum.Value)
					{
						if (item20.Value != null)
						{
							UnityEngine.Object.Destroy(item20.Value);
						}
					}
				}
				foreach (KeyValuePair<int, ListaDeDialogos> peticionesPersonalesPositivasDeTipoDeRespuestum in peticionesPersonalesPositivasDeTipoDeRespuesta)
				{
					if (peticionesPersonalesPositivasDeTipoDeRespuestum.Value != null)
					{
						UnityEngine.Object.Destroy(peticionesPersonalesPositivasDeTipoDeRespuestum.Value);
					}
				}
				foreach (KeyValuePair<int, ListaDeDialogos> peticionesPersonalesNegativasDeTipoDeRespuestum in peticionesPersonalesNegativasDeTipoDeRespuesta)
				{
					if (peticionesPersonalesNegativasDeTipoDeRespuestum.Value != null)
					{
						UnityEngine.Object.Destroy(peticionesPersonalesNegativasDeTipoDeRespuestum.Value);
					}
				}
				foreach (KeyValuePair<int, ListaDeDialogos> peticionesPresentesPositivasDeTipoDeRespuestum in peticionesPresentesPositivasDeTipoDeRespuesta)
				{
					if (peticionesPresentesPositivasDeTipoDeRespuestum.Value != null)
					{
						UnityEngine.Object.Destroy(peticionesPresentesPositivasDeTipoDeRespuestum.Value);
					}
				}
				foreach (KeyValuePair<int, ListaDeDialogos> peticionesPresentesNegativasDeTipoDeRespuestum in peticionesPresentesNegativasDeTipoDeRespuesta)
				{
					if (peticionesPresentesNegativasDeTipoDeRespuestum.Value != null)
					{
						UnityEngine.Object.Destroy(peticionesPresentesNegativasDeTipoDeRespuestum.Value);
					}
				}
				peticionesSerConjugadoDeTipoDeRespuesta = null;
				tipoDeRespuestaDeTipoDePalabras = null;
				accionesDeTipoDeRespuesta = null;
				acciones3PersonaDeTipoDeRespuesta = null;
				acciones3PersonaPluralDeTipoDeRespuesta = null;
				accionesConjugadasDeTipoDeRespuesta = null;
				accionesPluralesDeTipoDeRespuesta = null;
				accionesPresentesDeTipoDeRespuesta = null;
				accionesPasadoDeTipoDeRespuesta = null;
				emocionesPersonalesDeTipoDeRespuesta = null;
				emocionesPersonalesPluralesDeTipoDeRespuesta = null;
				emocionesPresentesDeTipoDeRespuesta = null;
				emocionesTerceraPersonaDeTipoDeRespuesta = null;
				emocionesTerceraPersonaPluralesDeTipoDeRespuesta = null;
				sentimientoPerfectoDeTipoDeRespuesta = null;
				peticionesPersonalesPositivasDeTipoDeRespuesta = null;
				peticionesPersonalesNegativasDeTipoDeRespuesta = null;
				peticionesPresentesPositivasDeTipoDeRespuesta = null;
				peticionesPresentesNegativasDeTipoDeRespuesta = null;
			}
		}

		[Serializable]
		public class DialogosMapas
		{
			[Serializable]
			public class En
			{
				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> enDentro = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> enSobre = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> enUbicacion = new List<DialogosLocalizadosDeTipoDeRespuesta>();
			}

			[Serializable]
			public class Articulos
			{
				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> el = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> la = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> los = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> las = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> a = new List<DialogosLocalizadosDeTipoDeRespuesta>();
			}

			[Serializable]
			public class DialogosPositivosYNegativos
			{
				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> negativos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> positivos = new List<DialogosLocalizadosDeTipoDeRespuesta>();
			}

			[Serializable]
			public class Pronombres
			{
				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> yo = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> yoEstoy = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> yoMismo = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> porYoMismo = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> tu = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> mi = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> miPlural = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> estas = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> esta = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> me = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> tuyo = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				[CoolArrayItem]
				public List<DialogosLocalizadosDeTipoDeRespuesta> tuyoPlural = new List<DialogosLocalizadosDeTipoDeRespuesta>();
			}

			public interface IParAcciones
			{
				TipoDeEstimulo tipoDeEstimulo { get; }

				DireccionDeEstimuloFlags direccionDeEstimuloV2 { get; }

				CompatibilidadConPartes CompatibilidadConPartes { get; }

				IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> dialogos { get; }

				int tipoDeEstimuloEspecificoInt { get; }
			}

			public interface IParAccionesEspecificas<TEnum> : IParAcciones where TEnum : Enum
			{
				TEnum tipoDeEstimuloEspecifico { get; }
			}

			[Serializable]
			public class Acciones
			{
				[Serializable]
				public class Par : IParAcciones
				{
					public TipoDeEstimulo tipoDeEstimulo;

					public DireccionDeEstimuloFlags direccionDeEstimuloV2 = (DireccionDeEstimuloFlags)(-1);

					public CompatibilidadConPartes CompatibilidadConPartes = (CompatibilidadConPartes)(-1);

					[CoolArrayItem]
					public List<DialogosLocalizadosDeTipoDeRespuesta> dialogos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

					TipoDeEstimulo IParAcciones.tipoDeEstimulo => tipoDeEstimulo;

					DireccionDeEstimuloFlags IParAcciones.direccionDeEstimuloV2 => direccionDeEstimuloV2;

					CompatibilidadConPartes IParAcciones.CompatibilidadConPartes => CompatibilidadConPartes;

					IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> IParAcciones.dialogos => dialogos;

					int IParAcciones.tipoDeEstimuloEspecificoInt => 0;
				}

				public List<Par> dialogosDeAcciones = new List<Par>();
			}

			[Serializable]
			public class AccionesTactilesDerramantes
			{
				[Serializable]
				public class Par : IParAccionesEspecificas<TipoDeEstimuloTactilDerramante>, IParAcciones
				{
					public DireccionDeEstimuloFlags direccionDeEstimuloV2 = (DireccionDeEstimuloFlags)(-1);

					public TipoDeEstimuloTactilDerramante tipoDeDerramamiento;

					public CompatibilidadConPartes CompatibilidadConPartes = (CompatibilidadConPartes)(-1);

					public List<DialogosLocalizadosDeTipoDeRespuesta> dialogos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

					TipoDeEstimuloTactilDerramante IParAccionesEspecificas<TipoDeEstimuloTactilDerramante>.tipoDeEstimuloEspecifico => tipoDeDerramamiento;

					TipoDeEstimulo IParAcciones.tipoDeEstimulo => TipoDeEstimulo.tactil;

					DireccionDeEstimuloFlags IParAcciones.direccionDeEstimuloV2 => direccionDeEstimuloV2;

					CompatibilidadConPartes IParAcciones.CompatibilidadConPartes => CompatibilidadConPartes;

					IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> IParAcciones.dialogos => dialogos;

					int IParAcciones.tipoDeEstimuloEspecificoInt => (int)tipoDeDerramamiento;
				}

				public List<Par> dialogosDeAcciones = new List<Par>();
			}

			[Serializable]
			public class AccionesTactiles
			{
				[Serializable]
				public class Par : IParAccionesEspecificas<TipoDeEstimuloTactil>, IParAcciones
				{
					public DireccionDeEstimuloFlags direccionDeEstimuloV2 = (DireccionDeEstimuloFlags)(-1);

					public TipoDeEstimuloTactil tipoDeEstimuloTactil;

					public CompatibilidadConPartes CompatibilidadConPartes = (CompatibilidadConPartes)(-1);

					public List<DialogosLocalizadosDeTipoDeRespuesta> dialogos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

					TipoDeEstimuloTactil IParAccionesEspecificas<TipoDeEstimuloTactil>.tipoDeEstimuloEspecifico => tipoDeEstimuloTactil;

					TipoDeEstimulo IParAcciones.tipoDeEstimulo => TipoDeEstimulo.tactil;

					DireccionDeEstimuloFlags IParAcciones.direccionDeEstimuloV2 => direccionDeEstimuloV2;

					CompatibilidadConPartes IParAcciones.CompatibilidadConPartes => CompatibilidadConPartes;

					IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> IParAcciones.dialogos => dialogos;

					int IParAcciones.tipoDeEstimuloEspecificoInt => (int)tipoDeEstimuloTactil;
				}

				[Serializable]
				public class ParInvertido : IParAccionesEspecificas<TipoDeEstimuloTactilInvertido>, IParAcciones
				{
					public DireccionDeEstimuloFlags direccionDeEstimuloV2 = (DireccionDeEstimuloFlags)(-1);

					public TipoDeEstimuloTactilInvertido tipoDeEstimuloTactil;

					public CompatibilidadConPartes CompatibilidadConPartes = (CompatibilidadConPartes)(-1);

					public List<DialogosLocalizadosDeTipoDeRespuesta> dialogos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

					TipoDeEstimuloTactilInvertido IParAccionesEspecificas<TipoDeEstimuloTactilInvertido>.tipoDeEstimuloEspecifico => tipoDeEstimuloTactil;

					TipoDeEstimulo IParAcciones.tipoDeEstimulo => TipoDeEstimulo.tactil;

					DireccionDeEstimuloFlags IParAcciones.direccionDeEstimuloV2 => direccionDeEstimuloV2;

					CompatibilidadConPartes IParAcciones.CompatibilidadConPartes => CompatibilidadConPartes;

					IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> IParAcciones.dialogos => dialogos;

					int IParAcciones.tipoDeEstimuloEspecificoInt => (int)tipoDeEstimuloTactil;
				}

				public List<Par> dialogosDeAcciones = new List<Par>();

				public List<ParInvertido> dialogosDeAccionesInvertidas = new List<ParInvertido>();
			}

			[Serializable]
			public class AccionesVisuales
			{
				[Serializable]
				public class Par : IParAccionesEspecificas<TipoDeEstimuloVisual>, IParAcciones
				{
					public DireccionDeEstimuloFlags direccionDeEstimuloV2 = (DireccionDeEstimuloFlags)(-1);

					public TipoDeEstimuloVisual tipoDeEstimuloVisual;

					public CompatibilidadConPartes CompatibilidadConPartes = (CompatibilidadConPartes)(-1);

					public List<DialogosLocalizadosDeTipoDeRespuesta> dialogos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

					TipoDeEstimuloVisual IParAccionesEspecificas<TipoDeEstimuloVisual>.tipoDeEstimuloEspecifico => tipoDeEstimuloVisual;

					TipoDeEstimulo IParAcciones.tipoDeEstimulo => TipoDeEstimulo.visual;

					DireccionDeEstimuloFlags IParAcciones.direccionDeEstimuloV2 => direccionDeEstimuloV2;

					CompatibilidadConPartes IParAcciones.CompatibilidadConPartes => CompatibilidadConPartes;

					IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> IParAcciones.dialogos => dialogos;

					int IParAcciones.tipoDeEstimuloEspecificoInt => (int)tipoDeEstimuloVisual;
				}

				public List<Par> dialogosDeAcciones = new List<Par>();
			}

			[Serializable]
			public class AccionesCoitalesConHerramientas
			{
				[Serializable]
				public class Par : IParAccionesEspecificas<TipoDeEstimuloCoitalConPenes>, IParAcciones
				{
					public DireccionDeEstimuloFlags direccionDeEstimuloV2 = (DireccionDeEstimuloFlags)(-1);

					public TipoDeEstimuloCoitalConPenes tipo;

					public CompatibilidadConPartes CompatibilidadConPartes = (CompatibilidadConPartes)(-1);

					public List<DialogosLocalizadosDeTipoDeRespuesta> dialogos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

					TipoDeEstimuloCoitalConPenes IParAccionesEspecificas<TipoDeEstimuloCoitalConPenes>.tipoDeEstimuloEspecifico => tipo;

					TipoDeEstimulo IParAcciones.tipoDeEstimulo => TipoDeEstimulo.tactil;

					DireccionDeEstimuloFlags IParAcciones.direccionDeEstimuloV2 => direccionDeEstimuloV2;

					CompatibilidadConPartes IParAcciones.CompatibilidadConPartes => CompatibilidadConPartes;

					IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> IParAcciones.dialogos => dialogos;

					int IParAcciones.tipoDeEstimuloEspecificoInt => (int)tipo;
				}

				public List<Par> dialogosDeAcciones = new List<Par>();
			}

			[Serializable]
			public class PeticionesSer : IParesEmocionales
			{
				[Serializable]
				public class Par : IParEmocional
				{
					public ReaccionHumana tipo;

					[CoolArrayItem]
					public List<DialogosLocalizadosDeTipoDeRespuesta> dialogos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

					ReaccionHumana IParEmocional.tipo => tipo;

					IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> IParEmocional.dialogos => dialogos;
				}

				[CoolArrayItem]
				public List<Par> dialogos = new List<Par>();

				IReadOnlyList<IParEmocional> IParesEmocionales.pares => dialogos;
			}

			[Serializable]
			public class Emociones : IParesEmocionales
			{
				[Serializable]
				public class Par : IParEmocional
				{
					public ReaccionHumana tipo;

					[CoolArrayItem]
					public List<DialogosLocalizadosDeTipoDeRespuesta> dialogos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

					ReaccionHumana IParEmocional.tipo => tipo;

					IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> IParEmocional.dialogos => dialogos;
				}

				[CoolArrayItem]
				public List<Par> dialogosDeAcciones = new List<Par>();

				IReadOnlyList<IParEmocional> IParesEmocionales.pares => dialogosDeAcciones;
			}

			[Serializable]
			public class BajasAltasPar
			{
				public TipoDeIntensidad intensidad;

				public BajasAltas listas = new BajasAltas();
			}

			[Serializable]
			public class BajasAltas
			{
				public List<DialogosLocalizadosDeTipoDeRespuesta> baja = new List<DialogosLocalizadosDeTipoDeRespuesta>();

				public List<DialogosLocalizadosDeTipoDeRespuesta> alta = new List<DialogosLocalizadosDeTipoDeRespuesta>();
			}

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> prefijos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> sufijos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			public DialogosPositivosYNegativos peticionesPersonales = new DialogosPositivosYNegativos();

			public DialogosPositivosYNegativos peticionesPresente = new DialogosPositivosYNegativos();

			public Acciones acciones = new Acciones();

			public Acciones acciones3Persona = new Acciones();

			public Acciones acciones3PersonaPlural = new Acciones();

			public Acciones accionesConjugadas = new Acciones();

			public Acciones accionesPlurales = new Acciones();

			public Acciones accionesPresente = new Acciones();

			public Acciones accionesPasado = new Acciones();

			public AccionesTactiles accionesTactiles = new AccionesTactiles();

			public AccionesTactiles accionesTactiles3Persona = new AccionesTactiles();

			public AccionesTactiles accionesTactiles3PersonaPlural = new AccionesTactiles();

			public AccionesTactiles accionesTactilesConjugadas = new AccionesTactiles();

			public AccionesTactiles accionesTactilesPlurales = new AccionesTactiles();

			public AccionesTactiles accionesTactilesPresente = new AccionesTactiles();

			public AccionesTactiles accionesTactilesPasado = new AccionesTactiles();

			public AccionesTactilesDerramantes accionesTactilesDerramantesSobre = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesSobre3Persona = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesSobre3PersonaPlural = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesSobreConjugadas = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesSobrePlurales = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesSobrePresente = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesSobrePasado = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesDentro = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesDentro3Persona = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesDentro3PersonaPlural = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesDentroConjugadas = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesDentroPlurales = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesDentroPresente = new AccionesTactilesDerramantes();

			public AccionesTactilesDerramantes accionesTactilesDerramantesDentroPasado = new AccionesTactilesDerramantes();

			public AccionesCoitalesConHerramientas accionesCoitalesConTool = new AccionesCoitalesConHerramientas();

			public AccionesCoitalesConHerramientas accionesCoitalesConTool3Persona = new AccionesCoitalesConHerramientas();

			public AccionesCoitalesConHerramientas accionesCoitalesConTool3PersonaPlural = new AccionesCoitalesConHerramientas();

			public AccionesCoitalesConHerramientas accionesCoitalesConToolConjugadas = new AccionesCoitalesConHerramientas();

			public AccionesCoitalesConHerramientas accionesCoitalesConToolPlurales = new AccionesCoitalesConHerramientas();

			public AccionesCoitalesConHerramientas accionesCoitalesConToolPresente = new AccionesCoitalesConHerramientas();

			public AccionesCoitalesConHerramientas accionesCoitalesConToolPasado = new AccionesCoitalesConHerramientas();

			public AccionesVisuales accionesVisuales = new AccionesVisuales();

			public AccionesVisuales accionesVisuales3Persona = new AccionesVisuales();

			public AccionesVisuales accionesVisuales3PersonaPlural = new AccionesVisuales();

			public AccionesVisuales accionesVisualesConjugadas = new AccionesVisuales();

			public AccionesVisuales accionesVisualesPlurales = new AccionesVisuales();

			public AccionesVisuales accionesVisualesPresente = new AccionesVisuales();

			public AccionesVisuales accionesVisualesPasado = new AccionesVisuales();

			public PeticionesSer peticionesSerConjugado = new PeticionesSer();

			public Emociones emocionesPersonales = new Emociones();

			public Emociones emocionesPersonalesPlural = new Emociones();

			public Emociones emocionesPresente = new Emociones();

			public Emociones emocionesTerceraPersona = new Emociones();

			public Emociones emocionesTerceraPersonaPlural = new Emociones();

			public Emociones sentimientosPerfectos = new Emociones();

			public BajasAltas intensidadAdverbio = new BajasAltas();

			public BajasAltas intensidadAdjetivo = new BajasAltas();

			public List<BajasAltasPar> intensidadAdverbios = new List<BajasAltasPar>();

			public List<BajasAltasPar> intensidadAdjetivos = new List<BajasAltasPar>();

			public Pronombres pronombres = new Pronombres();

			public Articulos articulos = new Articulos();

			public En en = new En();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> hacerConjugado = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> hacerPlural = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> haciendo = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> eso = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> esoEs = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> esoEsta = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> con = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> deEstar = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> queEstes = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> esoCosa = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> esoCosaPlural = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> esto = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> cuando = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> muy = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> muymuy = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> ponerPerfecto = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> tomarPerfecto = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> voltearPerfecto = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> lejos = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> desde = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> de = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> off = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> why = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> stop = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> hacerPasado = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> again = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> just = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> exclamacionPlacer = new List<DialogosLocalizadosDeTipoDeRespuesta>();

			[CoolArrayItem]
			public List<DialogosLocalizadosDeTipoDeRespuesta> empty = new List<DialogosLocalizadosDeTipoDeRespuesta>();
		}

		private interface IParEmocional
		{
			ReaccionHumana tipo { get; }

			IReadOnlyList<DialogosLocalizadosDeTipoDeRespuesta> dialogos { get; }
		}

		private interface IParesEmocionales
		{
			IReadOnlyList<IParEmocional> pares { get; }
		}

		[Serializable]
		public class Dialogos
		{
			[Serializable]
			public class DialogosPositivosYNegativos
			{
				[CoolArrayItem]
				public List<DialogoInfo> negativos = new List<DialogoInfo>();

				[CoolArrayItem]
				public List<DialogoInfo> positivos = new List<DialogoInfo>();
			}

			[Serializable]
			public class Pronombres
			{
				[CoolArrayItem]
				public List<DialogoInfo> mi = new List<DialogoInfo>();

				[CoolArrayItem]
				public List<DialogoInfo> miPlural = new List<DialogoInfo>();

				[CoolArrayItem]
				public List<DialogoInfo> eso = new List<DialogoInfo>();

				[CoolArrayItem]
				public List<DialogoInfo> estas = new List<DialogoInfo>();

				[CoolArrayItem]
				public List<DialogoInfo> me = new List<DialogoInfo>();

				[CoolArrayItem]
				public List<DialogoInfo> tuyo = new List<DialogoInfo>();

				[CoolArrayItem]
				public List<DialogoInfo> con = new List<DialogoInfo>();
			}

			[Serializable]
			public class Acciones
			{
				[Serializable]
				public class Par
				{
					public TipoDeEstimulo tipo;

					[CoolArrayItem]
					public List<DialogoInfo> dialogos = new List<DialogoInfo>();
				}

				[CoolArrayItem]
				public List<Par> dialogosDeAcciones = new List<Par>();
			}

			[CoolArrayItem]
			public List<DialogoInfo> prefijos = new List<DialogoInfo>();

			public DialogosPositivosYNegativos peticionresPersonales = new DialogosPositivosYNegativos();

			public DialogosPositivosYNegativos peticionesPresente = new DialogosPositivosYNegativos();

			public Acciones accionesPersonales = new Acciones();

			public Acciones accionesPresente = new Acciones();

			public Pronombres pronombres = new Pronombres();

			[CoolArrayItem]
			public List<DialogoInfo> sufijos = new List<DialogoInfo>();
		}

		[SerializeField]
		private DialogosMapas m_userDialogos = new DialogosMapas();

		public DialogosDeLocal US = new DialogosDeLocal();

		public DialogosDeLocal ES = new DialogosDeLocal();

		protected override void InitData(bool esEditorTime)
		{
			LoadListas(US, ES, m_userDialogos.prefijos, TipoDePalabraGenerica.prefijo);
			LoadListas(US, ES, m_userDialogos.sufijos, TipoDePalabraGenerica.sufijo);
			LoadListasPeticionesPersonalesPositivas(US, ES, m_userDialogos.peticionesPersonales.positivos, TipoDePalabraGenerica.peticionPersonal);
			LoadListasPeticionesPersonalesNegativas(US, ES, m_userDialogos.peticionesPersonales.negativos, TipoDePalabraGenerica.peticionPersonal);
			LoadListasPeticionesPresentesPositivas(US, ES, m_userDialogos.peticionesPresente.positivos, TipoDePalabraGenerica.peticionPresente);
			LoadListasPeticionesPresentesNegativas(US, ES, m_userDialogos.peticionesPresente.negativos, TipoDePalabraGenerica.peticionPresente);
			LoadListasAccionTactil(US, ES, m_userDialogos.accionesTactiles.dialogosDeAcciones, TipoDePalabraGenerica.accion);
			LoadListasAccionTactil3Persona(US, ES, m_userDialogos.accionesTactiles3Persona.dialogosDeAcciones, TipoDePalabraGenerica.accion3Persona);
			LoadListasAccionTactil3PersonaPlural(US, ES, m_userDialogos.accionesTactiles3PersonaPlural.dialogosDeAcciones, TipoDePalabraGenerica.accion3PersonaPlural);
			LoadListasAccionTactilConjugada(US, ES, m_userDialogos.accionesTactilesConjugadas.dialogosDeAcciones, TipoDePalabraGenerica.accionConjugada);
			LoadListasAccionTactilPlural(US, ES, m_userDialogos.accionesTactilesPlurales.dialogosDeAcciones, TipoDePalabraGenerica.accionPlural);
			LoadListasAccionTactilPresentes(US, ES, m_userDialogos.accionesTactilesPresente.dialogosDeAcciones, TipoDePalabraGenerica.accionPresente);
			LoadListasAccionTactilPasado(US, ES, m_userDialogos.accionesTactilesPasado.dialogosDeAcciones, TipoDePalabraGenerica.accionPasado);
			LoadListasAccionTactil(US, ES, m_userDialogos.accionesTactiles.dialogosDeAccionesInvertidas, TipoDePalabraGenerica.accion);
			LoadListasAccionTactil3Persona(US, ES, m_userDialogos.accionesTactiles3Persona.dialogosDeAccionesInvertidas, TipoDePalabraGenerica.accion3Persona);
			LoadListasAccionTactil3PersonaPlural(US, ES, m_userDialogos.accionesTactiles3PersonaPlural.dialogosDeAccionesInvertidas, TipoDePalabraGenerica.accion3PersonaPlural);
			LoadListasAccionTactilConjugada(US, ES, m_userDialogos.accionesTactilesConjugadas.dialogosDeAccionesInvertidas, TipoDePalabraGenerica.accionConjugada);
			LoadListasAccionTactilPlural(US, ES, m_userDialogos.accionesTactilesPlurales.dialogosDeAccionesInvertidas, TipoDePalabraGenerica.accionPlural);
			LoadListasAccionTactilPresentes(US, ES, m_userDialogos.accionesTactilesPresente.dialogosDeAccionesInvertidas, TipoDePalabraGenerica.accionPresente);
			LoadListasAccionTactilPasado(US, ES, m_userDialogos.accionesTactilesPasado.dialogosDeAccionesInvertidas, TipoDePalabraGenerica.accionPasado);
			LoadListasAccionTactil(US, ES, m_userDialogos.accionesTactilesDerramantesSobre.dialogosDeAcciones, TipoDePalabraGenerica.accion);
			LoadListasAccionTactil3Persona(US, ES, m_userDialogos.accionesTactilesDerramantesSobre3Persona.dialogosDeAcciones, TipoDePalabraGenerica.accion3Persona);
			LoadListasAccionTactil3PersonaPlural(US, ES, m_userDialogos.accionesTactilesDerramantesSobre3PersonaPlural.dialogosDeAcciones, TipoDePalabraGenerica.accion3PersonaPlural);
			LoadListasAccionTactilConjugada(US, ES, m_userDialogos.accionesTactilesDerramantesSobreConjugadas.dialogosDeAcciones, TipoDePalabraGenerica.accionConjugada);
			LoadListasAccionTactilPlural(US, ES, m_userDialogos.accionesTactilesDerramantesSobrePlurales.dialogosDeAcciones, TipoDePalabraGenerica.accionPlural);
			LoadListasAccionTactilPresentes(US, ES, m_userDialogos.accionesTactilesDerramantesSobrePresente.dialogosDeAcciones, TipoDePalabraGenerica.accionPresente);
			LoadListasAccionTactilPasado(US, ES, m_userDialogos.accionesTactilesDerramantesSobrePasado.dialogosDeAcciones, TipoDePalabraGenerica.accionPasado);
			LoadListasAccionTactil(US, ES, m_userDialogos.accionesTactilesDerramantesDentro.dialogosDeAcciones, TipoDePalabraGenerica.accion);
			LoadListasAccionTactil3Persona(US, ES, m_userDialogos.accionesTactilesDerramantesDentro3Persona.dialogosDeAcciones, TipoDePalabraGenerica.accion3Persona);
			LoadListasAccionTactil3PersonaPlural(US, ES, m_userDialogos.accionesTactilesDerramantesDentro3PersonaPlural.dialogosDeAcciones, TipoDePalabraGenerica.accion3PersonaPlural);
			LoadListasAccionTactilConjugada(US, ES, m_userDialogos.accionesTactilesDerramantesDentroConjugadas.dialogosDeAcciones, TipoDePalabraGenerica.accionConjugada);
			LoadListasAccionTactilPlural(US, ES, m_userDialogos.accionesTactilesDerramantesDentroPlurales.dialogosDeAcciones, TipoDePalabraGenerica.accionPlural);
			LoadListasAccionTactilPresentes(US, ES, m_userDialogos.accionesTactilesDerramantesDentroPresente.dialogosDeAcciones, TipoDePalabraGenerica.accionPresente);
			LoadListasAccionTactilPasado(US, ES, m_userDialogos.accionesTactilesDerramantesDentroPasado.dialogosDeAcciones, TipoDePalabraGenerica.accionPasado);
			LoadListasAccionCoital(US, ES, m_userDialogos.accionesCoitalesConTool.dialogosDeAcciones, TipoDePalabraGenerica.accion);
			LoadListasAccionCoital3Persona(US, ES, m_userDialogos.accionesCoitalesConTool3Persona.dialogosDeAcciones, TipoDePalabraGenerica.accion3Persona);
			LoadListasAccionCoital3PersonaPlural(US, ES, m_userDialogos.accionesCoitalesConTool3PersonaPlural.dialogosDeAcciones, TipoDePalabraGenerica.accion3PersonaPlural);
			LoadListasAccionCoitalConjugada(US, ES, m_userDialogos.accionesCoitalesConToolConjugadas.dialogosDeAcciones, TipoDePalabraGenerica.accionConjugada);
			LoadListasAccionCoitalPlural(US, ES, m_userDialogos.accionesCoitalesConToolPlurales.dialogosDeAcciones, TipoDePalabraGenerica.accionPlural);
			LoadListasAccionCoitalPresentes(US, ES, m_userDialogos.accionesCoitalesConToolPresente.dialogosDeAcciones, TipoDePalabraGenerica.accionPresente);
			LoadListasAccionCoitalPasado(US, ES, m_userDialogos.accionesCoitalesConToolPasado.dialogosDeAcciones, TipoDePalabraGenerica.accionPasado);
			LoadListasAccion(US, ES, m_userDialogos.accionesVisuales.dialogosDeAcciones, TipoDePalabraGenerica.accion);
			LoadListasAccion3Persona(US, ES, m_userDialogos.accionesVisuales3Persona.dialogosDeAcciones, TipoDePalabraGenerica.accion3Persona);
			LoadListasAccion3PersonaPlural(US, ES, m_userDialogos.accionesVisuales3PersonaPlural.dialogosDeAcciones, TipoDePalabraGenerica.accion3PersonaPlural);
			LoadListasAccionConjugada(US, ES, m_userDialogos.accionesVisualesConjugadas.dialogosDeAcciones, TipoDePalabraGenerica.accionConjugada);
			LoadListasAccionPlural(US, ES, m_userDialogos.accionesVisualesPlurales.dialogosDeAcciones, TipoDePalabraGenerica.accionPlural);
			LoadListasAccionPresentes(US, ES, m_userDialogos.accionesVisualesPresente.dialogosDeAcciones, TipoDePalabraGenerica.accionPresente);
			LoadListasAccionPasado(US, ES, m_userDialogos.accionesVisualesPasado.dialogosDeAcciones, TipoDePalabraGenerica.accionPasado);
			LoadListasAccion(US, ES, m_userDialogos.acciones.dialogosDeAcciones, TipoDePalabraGenerica.accion);
			LoadListasAccion3Persona(US, ES, m_userDialogos.acciones3Persona.dialogosDeAcciones, TipoDePalabraGenerica.accion3Persona);
			LoadListasAccion3PersonaPlural(US, ES, m_userDialogos.acciones3PersonaPlural.dialogosDeAcciones, TipoDePalabraGenerica.accion3PersonaPlural);
			LoadListasAccionConjugada(US, ES, m_userDialogos.accionesConjugadas.dialogosDeAcciones, TipoDePalabraGenerica.accionConjugada);
			LoadListasAccionPlural(US, ES, m_userDialogos.accionesPlurales.dialogosDeAcciones, TipoDePalabraGenerica.accionPlural);
			LoadListasAccionPresentes(US, ES, m_userDialogos.accionesPresente.dialogosDeAcciones, TipoDePalabraGenerica.accionPresente);
			LoadListasAccionPasado(US, ES, m_userDialogos.accionesPasado.dialogosDeAcciones, TipoDePalabraGenerica.accionPasado);
			LoadListasEmocionales(m_userDialogos.peticionesSerConjugado, TipoDePalabraGenerica.peticionSerConjugado, US.peticionesSerConjugadoDeTipoDeRespuesta, ES.peticionesSerConjugadoDeTipoDeRespuesta);
			LoadListasEmocionPersonal(US, ES, m_userDialogos.emocionesPersonales, TipoDePalabraGenerica.emocionPersonal);
			LoadListasEmocionPersonalPlural(US, ES, m_userDialogos.emocionesPersonalesPlural, TipoDePalabraGenerica.emocionPersonalPlural);
			LoadListasEmocionPresentes(US, ES, m_userDialogos.emocionesPresente, TipoDePalabraGenerica.emocionPresente);
			LoadListasEmocionTerceraPersona(US, ES, m_userDialogos.emocionesTerceraPersona, TipoDePalabraGenerica.emocionTerceraPersona);
			LoadListasEmocionTerceraPersonaPlural(US, ES, m_userDialogos.emocionesTerceraPersonaPlural, TipoDePalabraGenerica.emocionTerceraPersonaPlural);
			LoadListasSentimientoPerfectos(US, ES, m_userDialogos.sentimientosPerfectos, TipoDePalabraGenerica.sentimientoPerfecto);
			LoadListas(US, ES, m_userDialogos.pronombres.yo, TipoDePalabraGenerica.yo);
			LoadListas(US, ES, m_userDialogos.pronombres.yoEstoy, TipoDePalabraGenerica.yoEstoy);
			LoadListas(US, ES, m_userDialogos.pronombres.yoMismo, TipoDePalabraGenerica.yoMismo);
			LoadListas(US, ES, m_userDialogos.pronombres.porYoMismo, TipoDePalabraGenerica.porYoMismo);
			LoadListas(US, ES, m_userDialogos.pronombres.tu, TipoDePalabraGenerica.tu);
			LoadListas(US, ES, m_userDialogos.pronombres.mi, TipoDePalabraGenerica.mi);
			LoadListas(US, ES, m_userDialogos.pronombres.miPlural, TipoDePalabraGenerica.miPlural);
			LoadListas(US, ES, m_userDialogos.con, TipoDePalabraGenerica.con);
			LoadListas(US, ES, m_userDialogos.articulos.el, TipoDePalabraGenerica.el);
			LoadListas(US, ES, m_userDialogos.articulos.la, TipoDePalabraGenerica.la);
			LoadListas(US, ES, m_userDialogos.articulos.los, TipoDePalabraGenerica.los);
			LoadListas(US, ES, m_userDialogos.articulos.las, TipoDePalabraGenerica.las);
			LoadListas(US, ES, m_userDialogos.articulos.a, TipoDePalabraGenerica.a);
			LoadListas(US, ES, m_userDialogos.en.enDentro, TipoDePalabraGenerica.enDentro);
			LoadListas(US, ES, m_userDialogos.en.enSobre, TipoDePalabraGenerica.enSobre);
			LoadListas(US, ES, m_userDialogos.en.enUbicacion, TipoDePalabraGenerica.enUbicacion);
			LoadListas(US, ES, m_userDialogos.eso, TipoDePalabraGenerica.eso);
			LoadListas(US, ES, m_userDialogos.esoEs, TipoDePalabraGenerica.esoEs);
			LoadListas(US, ES, m_userDialogos.esoEsta, TipoDePalabraGenerica.esoEsta);
			LoadListas(US, ES, m_userDialogos.esoCosa, TipoDePalabraGenerica.esoCosa);
			LoadListas(US, ES, m_userDialogos.esoCosaPlural, TipoDePalabraGenerica.esoCosaPlural);
			LoadListas(US, ES, m_userDialogos.esto, TipoDePalabraGenerica.esto);
			LoadListas(US, ES, m_userDialogos.cuando, TipoDePalabraGenerica.cuando);
			LoadListas(US, ES, m_userDialogos.muy, TipoDePalabraGenerica.muy);
			LoadListas(US, ES, m_userDialogos.muymuy, TipoDePalabraGenerica.muymuy);
			LoadListas(US, ES, m_userDialogos.pronombres.estas, TipoDePalabraGenerica.estas);
			LoadListas(US, ES, m_userDialogos.pronombres.esta, TipoDePalabraGenerica.esta);
			LoadListas(US, ES, m_userDialogos.pronombres.me, TipoDePalabraGenerica.me);
			LoadListas(US, ES, m_userDialogos.pronombres.tuyo, TipoDePalabraGenerica.tuyo);
			LoadListas(US, ES, m_userDialogos.pronombres.tuyoPlural, TipoDePalabraGenerica.tuyoPlural);
			LoadListas(US, ES, m_userDialogos.hacerConjugado, TipoDePalabraGenerica.hacerConjugado);
			LoadListas(US, ES, m_userDialogos.hacerPlural, TipoDePalabraGenerica.hacerPlural);
			LoadListas(US, ES, m_userDialogos.haciendo, TipoDePalabraGenerica.haciendo);
			LoadListas(US, ES, m_userDialogos.deEstar, TipoDePalabraGenerica.deEstar);
			LoadListas(US, ES, m_userDialogos.queEstes, TipoDePalabraGenerica.queEstes);
			LoadListas(US, ES, m_userDialogos.ponerPerfecto, TipoDePalabraGenerica.ponerPerfecto);
			LoadListas(US, ES, m_userDialogos.tomarPerfecto, TipoDePalabraGenerica.tomarPerfecto);
			LoadListas(US, ES, m_userDialogos.voltearPerfecto, TipoDePalabraGenerica.voltearPerfecto);
			LoadListas(US, ES, m_userDialogos.lejos, TipoDePalabraGenerica.lejos);
			LoadListas(US, ES, m_userDialogos.desde, TipoDePalabraGenerica.desde);
			LoadListas(US, ES, m_userDialogos.de, TipoDePalabraGenerica.de);
			LoadListas(US, ES, m_userDialogos.off, TipoDePalabraGenerica.off);
			LoadListas(US, ES, m_userDialogos.why, TipoDePalabraGenerica.why);
			LoadListas(US, ES, m_userDialogos.hacerPasado, TipoDePalabraGenerica.hacerPasado);
			LoadListas(US, ES, m_userDialogos.stop, TipoDePalabraGenerica.stop);
			LoadListas(US, ES, m_userDialogos.again, TipoDePalabraGenerica.again);
			LoadListas(US, ES, m_userDialogos.just, TipoDePalabraGenerica.just);
			foreach (DialogosMapas.BajasAltasPar intensidadAdjetivo in m_userDialogos.intensidadAdjetivos)
			{
				LoadListasBajaAlta(intensidadAdjetivo.listas, TipoDePalabraGenerica.intensidadAdjetivo, Mathf.Abs((int)intensidadAdjetivo.intensidad), US.intensidadAdjetivo, ES.intensidadAdjetivo);
			}
			foreach (DialogosMapas.BajasAltasPar intensidadAdverbio in m_userDialogos.intensidadAdverbios)
			{
				LoadListasBajaAlta(intensidadAdverbio.listas, TipoDePalabraGenerica.intensidadAdverbio, Mathf.Abs((int)intensidadAdverbio.intensidad), US.intensidadAdverbio, ES.intensidadAdverbio);
			}
			LoadListas(US, ES, m_userDialogos.exclamacionPlacer, TipoDePalabraGenerica.exclamacionPlacer);
			LoadListas(US, ES, m_userDialogos.empty, TipoDePalabraGenerica.empty);
		}

		public DialogosDeLocal DialogosDeCurrentLocal()
		{
			if (string.Equals(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura, "US", StringComparison.InvariantCultureIgnoreCase))
			{
				return US;
			}
			if (string.Equals(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.cultura, "ES", StringComparison.InvariantCultureIgnoreCase))
			{
				return ES;
			}
			throw new ArgumentOutOfRangeException();
		}

		private static void LoadListasPeticionesPersonalesPositivas(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, List<DialogosLocalizadosDeTipoDeRespuesta> listaDeMapas, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.peticionPersonal)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosLocalizadosDeTipoDeRespuesta listaDeMapa in listaDeMapas)
			{
				if (listaDeMapa == null)
				{
					throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
				}
				if (listaDeMapa.ParaCultura(Localizacion.US))
				{
					LoadToPeticiones(diagsDeUS.peticionesPersonalesPositivasDeTipoDeRespuesta, listaDeMapa);
					continue;
				}
				if (listaDeMapa.ParaCultura(Localizacion.ES))
				{
					LoadToPeticiones(diagsDeES.peticionesPersonalesPositivasDeTipoDeRespuesta, listaDeMapa);
					continue;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		private static void LoadListasPeticionesPersonalesNegativas(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, List<DialogosLocalizadosDeTipoDeRespuesta> listaDeMapas, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.peticionPersonal)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosLocalizadosDeTipoDeRespuesta listaDeMapa in listaDeMapas)
			{
				if (listaDeMapa == null)
				{
					throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
				}
				if (listaDeMapa.ParaCultura(Localizacion.US))
				{
					LoadToPeticiones(diagsDeUS.peticionesPersonalesNegativasDeTipoDeRespuesta, listaDeMapa);
					continue;
				}
				if (listaDeMapa.ParaCultura(Localizacion.ES))
				{
					LoadToPeticiones(diagsDeES.peticionesPersonalesNegativasDeTipoDeRespuesta, listaDeMapa);
					continue;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		private static void LoadListasPeticionesPresentesPositivas(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, List<DialogosLocalizadosDeTipoDeRespuesta> listaDeMapas, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.peticionPresente)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosLocalizadosDeTipoDeRespuesta listaDeMapa in listaDeMapas)
			{
				if (listaDeMapa == null)
				{
					throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
				}
				if (listaDeMapa.ParaCultura(Localizacion.US))
				{
					LoadToPeticiones(diagsDeUS.peticionesPresentesPositivasDeTipoDeRespuesta, listaDeMapa);
					continue;
				}
				if (listaDeMapa.ParaCultura(Localizacion.ES))
				{
					LoadToPeticiones(diagsDeES.peticionesPresentesPositivasDeTipoDeRespuesta, listaDeMapa);
					continue;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		private static void LoadListasPeticionesPresentesNegativas(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, List<DialogosLocalizadosDeTipoDeRespuesta> listaDeMapas, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.peticionPresente)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosLocalizadosDeTipoDeRespuesta listaDeMapa in listaDeMapas)
			{
				if (listaDeMapa == null)
				{
					throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
				}
				if (listaDeMapa.ParaCultura(Localizacion.US))
				{
					LoadToPeticiones(diagsDeUS.peticionesPresentesNegativasDeTipoDeRespuesta, listaDeMapa);
					continue;
				}
				if (listaDeMapa.ParaCultura(Localizacion.ES))
				{
					LoadToPeticiones(diagsDeES.peticionesPresentesNegativasDeTipoDeRespuesta, listaDeMapa);
					continue;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		private static void LoadListas(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, List<DialogosLocalizadosDeTipoDeRespuesta> listaDeMapas, TipoDePalabraGenerica tipoPalabra)
		{
			foreach (DialogosLocalizadosDeTipoDeRespuesta listaDeMapa in listaDeMapas)
			{
				if (listaDeMapa == null)
				{
					throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
				}
				if (listaDeMapa.ParaCultura(Localizacion.US))
				{
					LoadToTipoDePalabra(diagsDeUS, listaDeMapa, tipoPalabra);
					continue;
				}
				if (listaDeMapa.ParaCultura(Localizacion.ES))
				{
					LoadToTipoDePalabra(diagsDeES, listaDeMapa, tipoPalabra);
					continue;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		private static void LoadListasAccionTactil3PersonaPlural(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accion3PersonaPlural)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.acciones3PersonaPluralDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.acciones3PersonaPluralDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionTactil(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accion)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionTactil3Persona(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accion3Persona)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.acciones3PersonaDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.acciones3PersonaDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionTactilConjugada(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionConjugada)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesConjugadasDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesConjugadasDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionTactilPlural(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionPlural)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesPluralesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesPluralesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionTactilPresentes(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionPresente)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesPresentesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesPresentesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionTactilPasado(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionPasado)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesPasadoDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesPasadoDeTipoDeRespuesta, dialogo, TipoDeEstimulo.tactil, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionCoital3PersonaPlural(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accion3PersonaPlural)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.acciones3PersonaPluralDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.acciones3PersonaPluralDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionCoital(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accion)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionCoital3Persona(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accion3Persona)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.acciones3PersonaDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.acciones3PersonaDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionCoitalConjugada(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionConjugada)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesConjugadasDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesConjugadasDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionCoitalPlural(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionPlural)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesPluralesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesPluralesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionCoitalPresentes(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionPresente)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesPresentesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesPresentesDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionCoitalPasado(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionPasado)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimuloEspecificoInt == 0)
				{
					Debug.LogError("TipoDeEstimuloTactil de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesPasadoDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesPasadoDeTipoDeRespuesta, dialogo, TipoDeEstimulo.coital, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccion3PersonaPlural(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accion3PersonaPlural)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimulo == TipoDeEstimulo.None)
				{
					Debug.LogError("TipoDeEstimulo de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.acciones3PersonaPluralDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.acciones3PersonaPluralDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccion(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accion)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimulo == TipoDeEstimulo.None)
				{
					Debug.LogError("TipoDeEstimulo de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccion3Persona(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accion3Persona)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimulo == TipoDeEstimulo.None)
				{
					Debug.LogError("TipoDeEstimulo de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.acciones3PersonaDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.acciones3PersonaDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionConjugada(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionConjugada)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimulo == TipoDeEstimulo.None)
				{
					Debug.LogError("TipoDeEstimulo de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesConjugadasDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesConjugadasDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionPlural(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionPlural)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimulo == TipoDeEstimulo.None)
				{
					Debug.LogError("TipoDeEstimulo de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesPluralesDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesPluralesDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionPresentes(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionPresente)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimulo == TipoDeEstimulo.None)
				{
					Debug.LogError("TipoDeEstimulo de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesPresentesDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesPresentesDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasAccionPasado(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, IReadOnlyList<DialogosMapas.IParAcciones> pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.accionPasado)
			{
				throw new InvalidOperationException();
			}
			foreach (DialogosMapas.IParAcciones pare in pares)
			{
				if (pare.tipoDeEstimulo == TipoDeEstimulo.None)
				{
					Debug.LogError("TipoDeEstimulo de accion es None");
					continue;
				}
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEstimulo(diagsDeUS.accionesPasadoDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEstimulo(diagsDeES.accionesPasadoDeTipoDeRespuesta, dialogo, pare.tipoDeEstimulo, pare.direccionDeEstimuloV2, pare.tipoDeEstimuloEspecificoInt, pare.CompatibilidadConPartes);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasEmocionales(IParesEmocionales pares, TipoDePalabraGenerica tipoPalabra, DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> US, DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> ES)
		{
			foreach (IParEmocional pare in pares.pares)
			{
				foreach (DialogosLocalizadosDeTipoDeRespuesta dialogo in pare.dialogos)
				{
					if (dialogo == null)
					{
						throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
					}
					if (dialogo.ParaCultura(Localizacion.US))
					{
						LoadToTipoDeEmocion(US, dialogo, pare.tipo);
						continue;
					}
					if (dialogo.ParaCultura(Localizacion.ES))
					{
						LoadToTipoDeEmocion(ES, dialogo, pare.tipo);
						continue;
					}
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		private static void LoadListasEmocionPersonal(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, DialogosMapas.Emociones pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.emocionPersonal)
			{
				throw new InvalidOperationException();
			}
			LoadListasEmocionales(pares, tipoPalabra, diagsDeUS.emocionesPersonalesDeTipoDeRespuesta, diagsDeES.emocionesPersonalesDeTipoDeRespuesta);
		}

		private static void LoadListasEmocionPersonalPlural(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, DialogosMapas.Emociones pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.emocionPersonalPlural)
			{
				throw new InvalidOperationException();
			}
			LoadListasEmocionales(pares, tipoPalabra, diagsDeUS.emocionesPersonalesPluralesDeTipoDeRespuesta, diagsDeES.emocionesPersonalesPluralesDeTipoDeRespuesta);
		}

		private static void LoadListasEmocionPresentes(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, DialogosMapas.Emociones pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.emocionPresente)
			{
				throw new InvalidOperationException();
			}
			LoadListasEmocionales(pares, tipoPalabra, diagsDeUS.emocionesPresentesDeTipoDeRespuesta, diagsDeES.emocionesPresentesDeTipoDeRespuesta);
		}

		private static void LoadListasEmocionTerceraPersona(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, DialogosMapas.Emociones pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.emocionTerceraPersona)
			{
				throw new InvalidOperationException();
			}
			LoadListasEmocionales(pares, tipoPalabra, diagsDeUS.emocionesTerceraPersonaDeTipoDeRespuesta, diagsDeES.emocionesTerceraPersonaDeTipoDeRespuesta);
		}

		private static void LoadListasEmocionTerceraPersonaPlural(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, DialogosMapas.Emociones pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.emocionTerceraPersonaPlural)
			{
				throw new InvalidOperationException();
			}
			LoadListasEmocionales(pares, tipoPalabra, diagsDeUS.emocionesTerceraPersonaPluralesDeTipoDeRespuesta, diagsDeES.emocionesTerceraPersonaPluralesDeTipoDeRespuesta);
		}

		private static void LoadListasSentimientoPerfectos(DialogosDeLocal diagsDeUS, DialogosDeLocal diagsDeES, DialogosMapas.Emociones pares, TipoDePalabraGenerica tipoPalabra)
		{
			if (tipoPalabra != TipoDePalabraGenerica.sentimientoPerfecto)
			{
				throw new InvalidOperationException();
			}
			LoadListasEmocionales(pares, tipoPalabra, diagsDeUS.sentimientoPerfectoDeTipoDeRespuesta, diagsDeES.sentimientoPerfectoDeTipoDeRespuesta);
		}

		private static void LoadToTipoDeEmocion(DiccionaryEnum<ReaccionHumana, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> dicc, DialogosLocalizadosDeTipoDeRespuesta dialogo, ReaccionHumana emo)
		{
			if (!dialogo.IsValid())
			{
				return;
			}
			DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> diccionaryEnum;
			if (dicc.ContainsKey(emo))
			{
				diccionaryEnum = dicc[emo];
			}
			else
			{
				diccionaryEnum = new DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>((Personalidad.TipoDeRespuestaDeDialogoDeHeroina x) => (int)x);
				dicc.Add(emo, diccionaryEnum);
			}
			LoadToDiccTipoDeRespuesta(diccionaryEnum, dialogo);
		}

		private static void LoadToTipoDePalabra(DialogosDeLocal diags, DialogosLocalizadosDeTipoDeRespuesta dialogo, TipoDePalabraGenerica tipoPalabra)
		{
			if (!dialogo.IsValid())
			{
				return;
			}
			DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> diccionaryEnum;
			if (diags.tipoDeRespuestaDeTipoDePalabras.ContainsKey(tipoPalabra))
			{
				diccionaryEnum = diags.tipoDeRespuestaDeTipoDePalabras[tipoPalabra];
			}
			else
			{
				diccionaryEnum = new DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>((Personalidad.TipoDeRespuestaDeDialogoDeHeroina x) => (int)x);
				diags.tipoDeRespuestaDeTipoDePalabras.Add(tipoPalabra, diccionaryEnum);
			}
			LoadToDiccTipoDeRespuesta(diccionaryEnum, dialogo);
		}

		private static void LoadToTipoDeEstimulo(Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> dicc, DialogosLocalizadosDeTipoDeRespuesta dialogo, TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimuloFlags direcciones, int extraEnum, CompatibilidadConPartes compatibleConPartesFlags)
		{
			if (!dialogo.IsValid())
			{
				return;
			}
			if (compatibleConPartesFlags == CompatibilidadConPartes.None)
			{
				Debug.LogError("no es compatible con nada");
				return;
			}
			IReadOnlyList<int> enumValoresInt = typeof(CompatibilidadConPartes).GetEnumValoresInt();
			IReadOnlyList<int> enumValoresInt2 = typeof(DireccionDeEstimuloFlags).GetEnumValoresInt();
			foreach (int item2 in enumValoresInt)
			{
				if (!((int)compatibleConPartesFlags).HasFlag(item2))
				{
					continue;
				}
				foreach (int item3 in enumValoresInt2)
				{
					if (item3 == 0 || !((int)direcciones).HasFlag(item3))
					{
						continue;
					}
					DireccionDeEstimulo item = ((DireccionDeEstimuloFlags)item3).DeFlag();
					(int, int, int, int) key = ((int)tipoDeEstimulo, (int)item, extraEnum, item2);
					DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> diccionaryEnum;
					if (dicc.ContainsKey(key))
					{
						diccionaryEnum = dicc[key];
					}
					else
					{
						diccionaryEnum = new DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>((Personalidad.TipoDeRespuestaDeDialogoDeHeroina x) => (int)x);
						dicc.Add(key, diccionaryEnum);
					}
					LoadToDiccTipoDeRespuesta(diccionaryEnum, dialogo);
				}
			}
		}

		private static void LoadToPeticiones(DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> dicc, DialogosLocalizadosDeTipoDeRespuesta dialogo)
		{
			if (dialogo.IsValid())
			{
				LoadToDiccTipoDeRespuesta(dicc, dialogo);
			}
		}

		private static void LoadToDiccTipoDeRespuesta(DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> dicc, DialogosLocalizadosDeTipoDeRespuesta dialogo)
		{
			IReadOnlyList<int> enumValoresInt = typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumValoresInt();
			int para = (int)dialogo.para;
			foreach (int item in enumValoresInt)
			{
				int otherFalgs = item;
				if (para.IsAnyFlagSet(otherFalgs))
				{
					LoadToTipoDeRespuesta(dicc, dialogo, (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)item, para != -1);
				}
			}
			if (para == -1)
			{
				LoadToTipoDeRespuesta(dicc, dialogo, (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)(-1), insertar: false);
			}
		}

		private static void LoadToTipoDeRespuesta(DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> diccionarioDePalabras, DialogosLocalizadosDeTipoDeRespuesta dialogo, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina, bool insertar)
		{
			if (dialogo.IsValid())
			{
				ListaDeDialogos listaDeDialogos;
				if (diccionarioDePalabras.ContainsKey(tipoDeRespuestaDeDialogoDeHeroina))
				{
					listaDeDialogos = diccionarioDePalabras[tipoDeRespuestaDeDialogoDeHeroina];
				}
				else
				{
					listaDeDialogos = ScriptableObject.CreateInstance<ListaDeDialogos>();
					diccionarioDePalabras.Add(tipoDeRespuestaDeDialogoDeHeroina, listaDeDialogos);
				}
				listaDeDialogos.Add(dialogo.dialogosInfo, insertar);
			}
		}

		private static void LoadListasBajaAlta(DialogosMapas.BajasAltas pares, TipoDePalabraGenerica tipoPalabra, int intensidad, Dictionary<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> US, Dictionary<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> ES)
		{
			foreach (DialogosLocalizadosDeTipoDeRespuesta item in pares.baja)
			{
				if (item == null)
				{
					throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
				}
				if (item.ParaCultura(Localizacion.US))
				{
					LoadBajaAlta(-intensidad, US, item);
					continue;
				}
				if (item.ParaCultura(Localizacion.ES))
				{
					LoadBajaAlta(-intensidad, ES, item);
					continue;
				}
				throw new ArgumentOutOfRangeException();
			}
			foreach (DialogosLocalizadosDeTipoDeRespuesta altum in pares.alta)
			{
				if (altum == null)
				{
					throw new ArgumentNullException("mapa", "mapa de tipo de palabra: " + tipoPalabra.ToString() + " es null, por vaor verificar mapas inspector.");
				}
				if (altum.ParaCultura(Localizacion.US))
				{
					LoadBajaAlta(intensidad, US, altum);
					continue;
				}
				if (altum.ParaCultura(Localizacion.ES))
				{
					LoadBajaAlta(intensidad, ES, altum);
					continue;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		private static void LoadBajaAlta(int id, Dictionary<int, DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> dicc, DialogosLocalizadosDeTipoDeRespuesta dialogo)
		{
			if (!dialogo.IsValid())
			{
				return;
			}
			DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> diccionaryEnum;
			if (dicc.ContainsKey(id))
			{
				diccionaryEnum = dicc[id];
			}
			else
			{
				diccionaryEnum = new DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>((Personalidad.TipoDeRespuestaDeDialogoDeHeroina x) => (int)x);
				dicc.Add(id, diccionaryEnum);
			}
			LoadToDiccTipoDeRespuesta(diccionaryEnum, dialogo);
		}

		public static CompatibilidadConPartes GetCompatibilidad(DialogoInfoGenerico diag)
		{
			bool flag = diag.Contiene(TipoDePalabraGenerica.cosaPropia);
			bool flag2 = diag.Contiene(TipoDePalabraGenerica.cosaOther);
			if (flag && flag2)
			{
				return CompatibilidadConPartes.siHayParteOtherYSiHayPartePropia;
			}
			if (flag)
			{
				return CompatibilidadConPartes.siHayPartePropia;
			}
			if (flag2)
			{
				return CompatibilidadConPartes.siHayParteOther;
			}
			return CompatibilidadConPartes.siNoHayPartes;
		}
	}
}
