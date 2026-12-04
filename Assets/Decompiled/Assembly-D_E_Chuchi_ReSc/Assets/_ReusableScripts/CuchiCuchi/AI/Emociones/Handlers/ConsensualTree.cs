using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public static class ConsensualTree
	{
		[Serializable]
		public struct Data : IEquatable<Data>
		{
			public TipoDeEstimulo tipoDeEstimulo;

			public DireccionDeEstimulo direccion;

			public ParteDelCuerpoHumano parteEstimulada;

			public ParteQuePuedeEstimular parteEstimulante;

			public string tag;

			public (TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string) ToKey()
			{
				return (tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, tag);
			}

			public double Getpriorida()
			{
				double num = tipoDeEstimulo.Prioridad();
				switch (tipoDeEstimulo)
				{
				case TipoDeEstimulo.desvestidura:
				case TipoDeEstimulo.ejecucionDePose:
				case TipoDeEstimulo.manipulandoBone:
					num *= parteEstimulante.PrioridadManipulativa();
					return num * (double)parteEstimulada.PrioridadTactilFixed(Sexo.femenino);
				case TipoDeEstimulo.tactil:
					num *= parteEstimulante.Prioridad();
					return num * (double)parteEstimulada.PrioridadTactilFixed(Sexo.femenino);
				case TipoDeEstimulo.visual:
				case TipoDeEstimulo.peticionDesvestidura:
				case TipoDeEstimulo.peticionEjecucionDePose:
				case TipoDeEstimulo.guiandoBone:
					num *= parteEstimulante.Prioridad();
					return num * (double)parteEstimulada.PrioridadVisualFixed(Sexo.femenino);
				case TipoDeEstimulo.coital:
					num *= parteEstimulante.Prioridad();
					return num * (double)parteEstimulada.PrioridadCoitalFixed(Sexo.femenino);
				default:
					throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
				}
			}

			public static Data FromKey((TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string) key)
			{
				Data result = default(Data);
				(result.tipoDeEstimulo, result.direccion, result.parteEstimulada, result.parteEstimulante, result.tag) = key;
				return result;
			}

			public override bool Equals(object obj)
			{
				if (obj is Data p)
				{
					return Equals(p);
				}
				return false;
			}

			public bool Equals(Data p)
			{
				if (tipoDeEstimulo == p.tipoDeEstimulo && direccion == p.direccion && parteEstimulada == p.parteEstimulada && parteEstimulante == p.parteEstimulante)
				{
					if (!(tag == p.tag))
					{
						if (string.IsNullOrEmpty(tag))
						{
							return string.IsNullOrEmpty(p.tag);
						}
						return false;
					}
					return true;
				}
				return false;
			}

			public override int GetHashCode()
			{
				return (tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, (tag == null) ? string.Empty : tag).GetHashCode();
			}

			public static bool operator ==(Data lhs, Data rhs)
			{
				return lhs.Equals(rhs);
			}

			public static bool operator !=(Data lhs, Data rhs)
			{
				return !(lhs == rhs);
			}
		}

		private static readonly Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), List<Data>> m_overridesMem = new Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), List<Data>>();

		private static readonly Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), HashSet<Data>> m_overridesSetMem = new Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), HashSet<Data>>();

		private static readonly Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), List<Data>> m_overridesInvertedMem = new Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), List<Data>>();

		private static readonly Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), HashSet<Data>> m_overridesInvertedSetMem = new Dictionary<(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string), HashSet<Data>>();

		public static IReadOnlyList<Data> OverridesInverted(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag)
		{
			Data data = new Data
			{
				tipoDeEstimulo = tipoDeEstimulo,
				direccion = direccion,
				parteEstimulada = parteEstimulada,
				parteEstimulante = parteEstimulante,
				tag = tag
			};
			(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string) key = data.ToKey();
			if (!m_overridesInvertedMem.TryGetValue(key, out var value))
			{
				value = OverridesInvertedSet(tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, tag).ToList();
				value.Sort((Data x, Data y) => y.Getpriorida().CompareTo(x.Getpriorida()));
				m_overridesInvertedMem.Add(key, value);
			}
			return value;
		}

		public static IReadOnlyCollection<Data> OverridesInvertedSet(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag)
		{
			Data data = new Data
			{
				tipoDeEstimulo = tipoDeEstimulo,
				direccion = direccion,
				parteEstimulada = parteEstimulada,
				parteEstimulante = parteEstimulante,
				tag = tag
			};
			(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string) key = data.ToKey();
			if (!m_overridesInvertedSetMem.TryGetValue(key, out var value))
			{
				value = new HashSet<Data>();
				m_overridesInvertedSetMem.Add(key, value);
				OverridesInverted(tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, tag, value);
			}
			return value;
		}

		public static void OverridesInverted(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			switch (direccion)
			{
			case DireccionDeEstimulo.recibida:
				OverridesInvertedRecibidas(tipoDeEstimulo, parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case DireccionDeEstimulo.dada:
				OverridesInvertedDadas(tipoDeEstimulo, parteEstimulada, parteEstimulante, tag, resultado);
				break;
			default:
				throw new ArgumentOutOfRangeException(direccion.ToString());
			}
		}

		private static void OverridesInvertedDadas(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.None:
				Debug.LogWarning("tipo de TipoDeEstimulo es None");
				break;
			case TipoDeEstimulo.visual:
				OverrideInvertedDadasGenericVisual(parteEstimulada, parteEstimulante, tag, addSelf: false, resultado);
				break;
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.coital:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		private static void OverridesInvertedRecibidas(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			OverrideInvertedRecibidaGeneric(tipoDeEstimulo, parteEstimulada, parteEstimulante, tag, addSelf: false, resultado);
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.None:
				Debug.LogWarning("tipo de TipoDeEstimulo es None");
				break;
			case TipoDeEstimulo.coital:
			{
				OverrideInvertedCoitalRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				for (int i = 0; i < ParteQuePuedeEstimularHelper.puedenManipular.Count; i++)
				{
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.manipulandoBone, parteEstimulada, ParteQuePuedeEstimularHelper.puedenManipular[i], tag, addSelf: true, resultado);
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.desvestidura, parteEstimulada, ParteQuePuedeEstimularHelper.puedenManipular[i], tag, addSelf: true, resultado);
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.ejecucionDePose, parteEstimulada, ParteQuePuedeEstimularHelper.puedenManipular[i], tag, addSelf: true, resultado);
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.tactil, parteEstimulada, ParteQuePuedeEstimularHelper.puedenManipular[i], tag, addSelf: true, resultado);
				}
				for (int j = 0; j < ParteQuePuedeEstimularHelper.puedenComunicar.Count; j++)
				{
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.guiandoBone, parteEstimulada, ParteQuePuedeEstimularHelper.puedenComunicar[j], tag, addSelf: true, resultado);
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.peticionDesvestidura, parteEstimulada, ParteQuePuedeEstimularHelper.puedenComunicar[j], tag, addSelf: true, resultado);
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.peticionEjecucionDePose, parteEstimulada, ParteQuePuedeEstimularHelper.puedenComunicar[j], tag, addSelf: true, resultado);
				}
				OverrideInvertedRecibidaGeneric(TipoDeEstimulo.tactil, parteEstimulada, parteEstimulante, tag, addSelf: true, resultado);
				for (int k = 0; k < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; k++)
				{
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.tactil, parteEstimulada, ParteQuePuedeEstimularHelper.puedenQueHacenHumping[k], tag, addSelf: true, resultado);
				}
				OverrideInvertedRecibidaGeneric(TipoDeEstimulo.visual, parteEstimulada, ParteQuePuedeEstimular.ojos, tag, addSelf: true, resultado);
				break;
			}
			case TipoDeEstimulo.desvestidura:
			{
				OverrideInvertedDesvestiduraForzadaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				for (int n = 0; n < ParteQuePuedeEstimularHelper.puedenComunicar.Count; n++)
				{
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.peticionDesvestidura, parteEstimulada, ParteQuePuedeEstimularHelper.puedenComunicar[n], tag, addSelf: true, resultado);
				}
				OverrideInvertedRecibidaGeneric(TipoDeEstimulo.visual, parteEstimulada, ParteQuePuedeEstimular.ojos, tag, addSelf: true, resultado);
				break;
			}
			case TipoDeEstimulo.ejecucionDePose:
			{
				for (int l = 0; l < ParteQuePuedeEstimularHelper.puedenComunicar.Count; l++)
				{
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.peticionEjecucionDePose, parteEstimulada, ParteQuePuedeEstimularHelper.puedenComunicar[l], tag, addSelf: true, resultado);
				}
				OverrideInvertedRecibidaGeneric(TipoDeEstimulo.visual, parteEstimulada, ParteQuePuedeEstimular.ojos, tag, addSelf: true, resultado);
				break;
			}
			case TipoDeEstimulo.manipulandoBone:
			{
				for (int num = 0; num < ParteQuePuedeEstimularHelper.puedenManipular.Count; num++)
				{
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.tactil, parteEstimulada, ParteQuePuedeEstimularHelper.puedenManipular[num], tag, addSelf: true, resultado);
				}
				for (int num2 = 0; num2 < ParteQuePuedeEstimularHelper.puedenComunicar.Count; num2++)
				{
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.guiandoBone, parteEstimulada, ParteQuePuedeEstimularHelper.puedenComunicar[num2], tag, addSelf: true, resultado);
				}
				OverrideInvertedRecibidaGeneric(TipoDeEstimulo.visual, parteEstimulada, ParteQuePuedeEstimular.ojos, tag, addSelf: true, resultado);
				break;
			}
			case TipoDeEstimulo.peticionDesvestidura:
			{
				OverrideInvertedDesvestiduraPedidaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				for (int m = 0; m < ParteQuePuedeEstimularHelper.puedenComunicar.Count; m++)
				{
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.peticionEjecucionDePose, parteEstimulada, ParteQuePuedeEstimularHelper.puedenComunicar[m], tag, addSelf: true, resultado);
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.guiandoBone, parteEstimulada, ParteQuePuedeEstimularHelper.puedenComunicar[m], tag, addSelf: true, resultado);
				}
				OverrideInvertedRecibidaGeneric(TipoDeEstimulo.visual, parteEstimulada, ParteQuePuedeEstimular.ojos, tag, addSelf: true, resultado);
				break;
			}
			case TipoDeEstimulo.peticionEjecucionDePose:
				OverrideInvertedRecibidaGeneric(TipoDeEstimulo.visual, parteEstimulada, ParteQuePuedeEstimular.ojos, tag, addSelf: true, resultado);
				break;
			case TipoDeEstimulo.guiandoBone:
				OverrideInvertedRecibidaGeneric(TipoDeEstimulo.visual, parteEstimulada, ParteQuePuedeEstimular.ojos, tag, addSelf: true, resultado);
				break;
			case TipoDeEstimulo.visual:
				OverrideInvertedVisualRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case TipoDeEstimulo.tactil:
				OverrideInvertedTactilRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				if (ParteQuePuedeEstimularHelper.puedenPenetrarSet.Contains((int)parteEstimulante))
				{
					OverrideInvertedRecibidaGeneric(TipoDeEstimulo.tactil, parteEstimulada, ParteQuePuedeEstimular.manos, tag, addSelf: true, resultado);
				}
				OverrideInvertedRecibidaGeneric(TipoDeEstimulo.visual, parteEstimulada, ParteQuePuedeEstimular.ojos, tag, addSelf: true, resultado);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		private static void OverrideInvertedDesvestiduraForzadaRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			if (ParteDelCuerpoHumanoHelper.partesDeInteraccionAnalSet.Contains((int)parteEstimulada) || ParteDelCuerpoHumanoHelper.partesDeInteraccionVaginalSet.Contains((int)parteEstimulada))
			{
				for (int i = 0; i < ParteDelCuerpoHumanoHelper.partesDeTrasero.Count; i++)
				{
					ParteDelCuerpoHumano parteEstimulada2 = ParteDelCuerpoHumanoHelper.partesDeTrasero[i];
					for (int j = 0; j < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; j++)
					{
						ParteQuePuedeEstimular parteEstimulante2 = ParteQuePuedeEstimularHelper.puedenDesvestir[j];
						Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante2, null, resultado);
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante2, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante2, null, resultado);
						Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante2, null, resultado);
						Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante2, null, resultado);
						Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante2, null, resultado);
					}
					for (int k = 0; k < ParteQuePuedeEstimularHelper.puedenVer.Count; k++)
					{
						ParteQuePuedeEstimular parteEstimulante3 = ParteQuePuedeEstimularHelper.puedenVer[k];
						Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante3, null, resultado);
					}
				}
				for (int l = 0; l < ParteDelCuerpoHumanoHelper.partesDeEntrepierna.Count; l++)
				{
					ParteDelCuerpoHumano parteEstimulada3 = ParteDelCuerpoHumanoHelper.partesDeEntrepierna[l];
					for (int m = 0; m < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; m++)
					{
						ParteQuePuedeEstimular parteEstimulante4 = ParteQuePuedeEstimularHelper.puedenDesvestir[m];
						Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante4, null, resultado);
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante4, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante4, null, resultado);
						Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante4, null, resultado);
						Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante4, null, resultado);
						Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante4, null, resultado);
					}
					for (int n = 0; n < ParteQuePuedeEstimularHelper.puedenVer.Count; n++)
					{
						ParteQuePuedeEstimular parteEstimulante5 = ParteQuePuedeEstimularHelper.puedenVer[n];
						Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante5, null, resultado);
					}
				}
			}
			else if ((ParteDelCuerpoHumanoHelper.partesDeTraseroSet.Contains((int)parteEstimulada) || ParteDelCuerpoHumanoHelper.partesDeEntrepiernaSet.Contains((int)parteEstimulada)) && !parteEstimulada.EsMuyPrivadaSocialmenteVisual())
			{
				for (int num = 0; num < ParteDelCuerpoHumanoHelper.partesDeTrasero.Count; num++)
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano = ParteDelCuerpoHumanoHelper.partesDeTrasero[num];
					if (!parteDelCuerpoHumano.EsMuyPrivadaSocialmenteVisual())
					{
						for (int num2 = 0; num2 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num2++)
						{
							ParteQuePuedeEstimular parteEstimulante6 = ParteQuePuedeEstimularHelper.puedenDesvestir[num2];
							Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante6, null, resultado);
							Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante6, null, resultado);
							Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante6, null, resultado);
							Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante6, null, resultado);
							Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante6, null, resultado);
							Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante6, null, resultado);
						}
						for (int num3 = 0; num3 < ParteQuePuedeEstimularHelper.puedenVer.Count; num3++)
						{
							ParteQuePuedeEstimular parteEstimulante7 = ParteQuePuedeEstimularHelper.puedenVer[num3];
							Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante7, null, resultado);
						}
					}
				}
				for (int num4 = 0; num4 < ParteDelCuerpoHumanoHelper.partesDeEntrepierna.Count; num4++)
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano2 = ParteDelCuerpoHumanoHelper.partesDeEntrepierna[num4];
					if (!parteDelCuerpoHumano2.EsMuyPrivadaSocialmenteVisual())
					{
						for (int num5 = 0; num5 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num5++)
						{
							ParteQuePuedeEstimular parteEstimulante8 = ParteQuePuedeEstimularHelper.puedenDesvestir[num5];
							Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante8, null, resultado);
							Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante8, null, resultado);
							Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante8, null, resultado);
							Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante8, null, resultado);
							Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante8, null, resultado);
							Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante8, null, resultado);
						}
						for (int num6 = 0; num6 < ParteQuePuedeEstimularHelper.puedenVer.Count; num6++)
						{
							ParteQuePuedeEstimular parteEstimulante9 = ParteQuePuedeEstimularHelper.puedenVer[num6];
							Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante9, null, resultado);
						}
					}
				}
			}
			else if (ParteDelCuerpoHumanoHelper.partesDeInteraccionSenosSet.Contains((int)parteEstimulada) && parteEstimulada.EsMuyPrivadaSocialmenteVisual())
			{
				for (int num7 = 0; num7 < ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos.Count; num7++)
				{
					ParteDelCuerpoHumano parteEstimulada4 = ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos[num7];
					for (int num8 = 0; num8 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num8++)
					{
						ParteQuePuedeEstimular parteEstimulante10 = ParteQuePuedeEstimularHelper.puedenDesvestir[num8];
						Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante10, null, resultado);
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante10, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante10, null, resultado);
						Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante10, null, resultado);
						Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante10, null, resultado);
						Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante10, null, resultado);
					}
					for (int num9 = 0; num9 < ParteQuePuedeEstimularHelper.puedenVer.Count; num9++)
					{
						ParteQuePuedeEstimular parteEstimulante11 = ParteQuePuedeEstimularHelper.puedenVer[num9];
						Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante11, null, resultado);
					}
				}
			}
			else if (ParteDelCuerpoHumanoHelper.partesDeInteraccionSenosSet.Contains((int)parteEstimulada) && !parteEstimulada.EsMuyPrivadaSocialmenteVisual())
			{
				for (int num10 = 0; num10 < ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos.Count; num10++)
				{
					ParteDelCuerpoHumano parteEstimulada5 = ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos[num10];
					if (!parteEstimulada.EsMuyPrivadaSocialmenteVisual())
					{
						for (int num11 = 0; num11 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num11++)
						{
							ParteQuePuedeEstimular parteEstimulante12 = ParteQuePuedeEstimularHelper.puedenDesvestir[num11];
							Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante12, null, resultado);
							Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante12, null, resultado);
							Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante12, null, resultado);
							Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante12, null, resultado);
							Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante12, null, resultado);
							Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante12, null, resultado);
						}
						for (int num12 = 0; num12 < ParteQuePuedeEstimularHelper.puedenVer.Count; num12++)
						{
							ParteQuePuedeEstimular parteEstimulante13 = ParteQuePuedeEstimularHelper.puedenVer[num12];
							Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante13, null, resultado);
						}
					}
				}
			}
			else
			{
				if (!ParteDelCuerpoHumanoHelper.partesDeFacialSet.Contains((int)parteEstimulada))
				{
					return;
				}
				for (int num13 = 0; num13 < ParteDelCuerpoHumanoHelper.partesDeFacial.Count; num13++)
				{
					ParteDelCuerpoHumano parteEstimulada6 = ParteDelCuerpoHumanoHelper.partesDeFacial[num13];
					for (int num14 = 0; num14 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num14++)
					{
						ParteQuePuedeEstimular parteEstimulante14 = ParteQuePuedeEstimularHelper.puedenDesvestir[num14];
						Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante14, null, resultado);
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante14, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante14, null, resultado);
						Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante14, null, resultado);
						Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante14, null, resultado);
						Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante14, null, resultado);
					}
					for (int num15 = 0; num15 < ParteQuePuedeEstimularHelper.puedenVer.Count; num15++)
					{
						ParteQuePuedeEstimular parteEstimulante15 = ParteQuePuedeEstimularHelper.puedenVer[num15];
						Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante15, null, resultado);
					}
				}
			}
		}

		private static void OverrideInvertedDesvestiduraPedidaRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			if (parteEstimulante != ParteQuePuedeEstimular.boca)
			{
				Debug.LogError("OverrideInvertedDesvestiduraPedidaRecibida aun no es compatible con parte: " + parteEstimulante);
			}
			else
			{
				OverrideInvertedDesvestiduraForzadaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
			}
		}

		private static void OverrideInvertedCoitalRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			switch (parteEstimulada)
			{
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			{
				bool flag = parteEstimulada == ParteDelCuerpoHumano.ano;
				bool flag2 = parteEstimulada == ParteDelCuerpoHumano.vag;
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, parteEstimulada, parteEstimulante, null, resultado);
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, ParteDelCuerpoHumano.ojos, ParteQuePuedeEstimular.pene, null, resultado);
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, ParteDelCuerpoHumano.ojos, ParteQuePuedeEstimular.semen, null, resultado);
				for (int num17 = 0; num17 < ParteDelCuerpoHumanoHelper.partesDeEntrepierna.Count; num17++)
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano2 = ParteDelCuerpoHumanoHelper.partesDeEntrepierna[num17];
					bool flag3 = ParteDelCuerpoHumanoHelper.partesDeInteraccionVaginalSet.Contains((int)parteDelCuerpoHumano2);
					bool flag4 = parteDelCuerpoHumano2.PuedeSerPenetrada();
					for (int num18 = 0; num18 < ParteQuePuedeEstimularHelper.puedenVer.Count; num18++)
					{
						ParteQuePuedeEstimular parteEstimulante16 = ParteQuePuedeEstimularHelper.puedenVer[num18];
						Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante16, null, resultado);
					}
					for (int num19 = 0; num19 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num19++)
					{
						ParteQuePuedeEstimular parteEstimulante17 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num19];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante17, null, resultado);
					}
					if (!(!flag2 && flag3))
					{
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante, null, resultado);
						for (int num20 = 0; num20 < ParteQuePuedeEstimularHelper.puedenManipular.Count; num20++)
						{
							ParteQuePuedeEstimular parteEstimulante18 = ParteQuePuedeEstimularHelper.puedenManipular[num20];
							Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante18, null, resultado);
						}
					}
					if (!flag4)
					{
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, ParteQuePuedeEstimular.semen, null, resultado);
					}
					else if (flag2)
					{
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, ParteQuePuedeEstimular.semen, null, resultado);
					}
					for (int num21 = 0; num21 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num21++)
					{
						ParteQuePuedeEstimular parteEstimulante19 = ParteQuePuedeEstimularHelper.puedenDesvestir[num21];
						Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante19, null, resultado);
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante19, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante19, null, resultado);
						Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante19, null, resultado);
						Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante19, null, resultado);
						Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano2, parteEstimulante19, null, resultado);
					}
				}
				for (int num22 = 0; num22 < ParteDelCuerpoHumanoHelper.partesDeTrasero.Count; num22++)
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano3 = ParteDelCuerpoHumanoHelper.partesDeTrasero[num22];
					bool flag5 = ParteDelCuerpoHumanoHelper.partesDeInteraccionAnalSet.Contains((int)parteDelCuerpoHumano3);
					bool flag6 = parteDelCuerpoHumano3.PuedeSerPenetrada();
					for (int num23 = 0; num23 < ParteQuePuedeEstimularHelper.puedenVer.Count; num23++)
					{
						ParteQuePuedeEstimular parteEstimulante20 = ParteQuePuedeEstimularHelper.puedenVer[num23];
						Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante20, null, resultado);
					}
					for (int num24 = 0; num24 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num24++)
					{
						ParteQuePuedeEstimular parteEstimulante21 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num24];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante21, null, resultado);
					}
					if (!(!flag && flag5))
					{
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante, null, resultado);
						for (int num25 = 0; num25 < ParteQuePuedeEstimularHelper.puedenManipular.Count; num25++)
						{
							ParteQuePuedeEstimular parteEstimulante22 = ParteQuePuedeEstimularHelper.puedenManipular[num25];
							Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante22, null, resultado);
						}
					}
					if (!flag6)
					{
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, ParteQuePuedeEstimular.semen, null, resultado);
					}
					else if (flag)
					{
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, ParteQuePuedeEstimular.semen, null, resultado);
					}
					for (int num26 = 0; num26 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num26++)
					{
						ParteQuePuedeEstimular parteEstimulante23 = ParteQuePuedeEstimularHelper.puedenDesvestir[num26];
						Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante23, null, resultado);
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante23, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante23, null, resultado);
						Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante23, null, resultado);
						Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante23, null, resultado);
						Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano3, parteEstimulante23, null, resultado);
					}
				}
				for (int num27 = 0; num27 < ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.Count; num27++)
				{
					Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero[num27], ParteQuePuedeEstimular.semen, null, resultado);
				}
				for (int num28 = 0; num28 < ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero.Count; num28++)
				{
					Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero[num28], ParteQuePuedeEstimular.semen, null, resultado);
				}
				for (int num29 = 0; num29 < ParteDelCuerpoHumanoHelper.partesDeBrazos.Count; num29++)
				{
					ParteDelCuerpoHumano parteEstimulada7 = ParteDelCuerpoHumanoHelper.partesDeBrazos[num29];
					for (int num30 = 0; num30 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num30++)
					{
						ParteQuePuedeEstimular parteEstimulante24 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num30];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada7, parteEstimulante24, null, resultado);
					}
					Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada7, parteEstimulante, null, resultado);
					for (int num31 = 0; num31 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num31++)
					{
						ParteQuePuedeEstimular parteEstimulante25 = ParteQuePuedeEstimularHelper.puedenDesvestir[num31];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada7, parteEstimulante25, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada7, parteEstimulante25, null, resultado);
					}
				}
				for (int num32 = 0; num32 < ParteDelCuerpoHumanoHelper.partesDePiernas.Count; num32++)
				{
					ParteDelCuerpoHumano parteEstimulada8 = ParteDelCuerpoHumanoHelper.partesDePiernas[num32];
					for (int num33 = 0; num33 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num33++)
					{
						ParteQuePuedeEstimular parteEstimulante26 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num33];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada8, parteEstimulante26, null, resultado);
					}
					for (int num34 = 0; num34 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num34++)
					{
						ParteQuePuedeEstimular parteEstimulante27 = ParteQuePuedeEstimularHelper.puedenDesvestir[num34];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada8, parteEstimulante27, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada8, parteEstimulante27, null, resultado);
					}
				}
				for (int num35 = 0; num35 < ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.Count; num35++)
				{
					ParteDelCuerpoHumano parteEstimulada9 = ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero[num35];
					for (int num36 = 0; num36 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num36++)
					{
						ParteQuePuedeEstimular parteEstimulante28 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num36];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada9, parteEstimulante28, null, resultado);
					}
					for (int num37 = 0; num37 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num37++)
					{
						ParteQuePuedeEstimular parteEstimulante29 = ParteQuePuedeEstimularHelper.puedenDesvestir[num37];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada9, parteEstimulante29, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada9, parteEstimulante29, null, resultado);
					}
				}
				for (int num38 = 0; num38 < ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero.Count; num38++)
				{
					ParteDelCuerpoHumano parteEstimulada10 = ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero[num38];
					for (int num39 = 0; num39 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num39++)
					{
						ParteQuePuedeEstimular parteEstimulante30 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num39];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada10, parteEstimulante30, null, resultado);
					}
					for (int num40 = 0; num40 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num40++)
					{
						ParteQuePuedeEstimular parteEstimulante31 = ParteQuePuedeEstimularHelper.puedenDesvestir[num40];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada10, parteEstimulante31, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada10, parteEstimulante31, null, resultado);
					}
				}
				for (int num41 = 0; num41 < ParteDelCuerpoHumanoHelper.partesDeFacial.Count; num41++)
				{
					ParteDelCuerpoHumano parteEstimulada11 = ParteDelCuerpoHumanoHelper.partesDeFacial[num41];
					for (int num42 = 0; num42 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num42++)
					{
						ParteQuePuedeEstimular parteEstimulante32 = ParteQuePuedeEstimularHelper.puedenDesvestir[num42];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada11, parteEstimulante32, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada11, parteEstimulante32, null, resultado);
					}
				}
				for (int num43 = 0; num43 < ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos.Count; num43++)
				{
					ParteDelCuerpoHumano parteEstimulada12 = ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos[num43];
					for (int num44 = 0; num44 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num44++)
					{
						ParteQuePuedeEstimular parteEstimulante33 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num44];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada12, parteEstimulante33, null, resultado);
					}
					for (int num45 = 0; num45 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num45++)
					{
						ParteQuePuedeEstimular parteEstimulante34 = ParteQuePuedeEstimularHelper.puedenDesvestir[num45];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada12, parteEstimulante34, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada12, parteEstimulante34, null, resultado);
					}
				}
				break;
			}
			case ParteDelCuerpoHumano.bocaInterno:
			{
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, parteEstimulada, parteEstimulante, null, resultado);
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, ParteDelCuerpoHumano.ojos, ParteQuePuedeEstimular.pene, null, resultado);
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, ParteDelCuerpoHumano.ojos, ParteQuePuedeEstimular.semen, null, resultado);
				for (int i = 0; i < ParteDelCuerpoHumanoHelper.partesDeFacial.Count; i++)
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano = ParteDelCuerpoHumanoHelper.partesDeFacial[i];
					for (int j = 0; j < ParteQuePuedeEstimularHelper.puedenVer.Count; j++)
					{
						ParteQuePuedeEstimular parteEstimulante2 = ParteQuePuedeEstimularHelper.puedenVer[j];
						Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante2, null, resultado);
					}
					if (parteDelCuerpoHumano != ParteDelCuerpoHumano.globosOculares)
					{
						for (int k = 0; k < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; k++)
						{
							ParteQuePuedeEstimular parteEstimulante3 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[k];
							Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante3, null, resultado);
						}
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante, null, resultado);
						for (int l = 0; l < ParteQuePuedeEstimularHelper.puedenManipular.Count; l++)
						{
							ParteQuePuedeEstimular parteEstimulante4 = ParteQuePuedeEstimularHelper.puedenManipular[l];
							Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante4, null, resultado);
						}
					}
					Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, ParteQuePuedeEstimular.semen, null, resultado);
					for (int m = 0; m < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; m++)
					{
						ParteQuePuedeEstimular parteEstimulante5 = ParteQuePuedeEstimularHelper.puedenDesvestir[m];
						Add(TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante5, null, resultado);
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante5, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante5, null, resultado);
						Add(TipoDeEstimulo.desvestidura, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante5, null, resultado);
						Add(TipoDeEstimulo.ejecucionDePose, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante5, null, resultado);
						Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, parteEstimulante5, null, resultado);
					}
				}
				for (int n = 0; n < ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.Count; n++)
				{
					Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero[n], ParteQuePuedeEstimular.semen, null, resultado);
				}
				for (int num = 0; num < ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero.Count; num++)
				{
					Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero[num], ParteQuePuedeEstimular.semen, null, resultado);
				}
				for (int num2 = 0; num2 < ParteDelCuerpoHumanoHelper.partesDeBrazos.Count; num2++)
				{
					ParteDelCuerpoHumano parteEstimulada2 = ParteDelCuerpoHumanoHelper.partesDeBrazos[num2];
					for (int num3 = 0; num3 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num3++)
					{
						ParteQuePuedeEstimular parteEstimulante6 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num3];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante6, null, resultado);
					}
					Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante, null, resultado);
					for (int num4 = 0; num4 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num4++)
					{
						ParteQuePuedeEstimular parteEstimulante7 = ParteQuePuedeEstimularHelper.puedenDesvestir[num4];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante7, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada2, parteEstimulante7, null, resultado);
					}
				}
				for (int num5 = 0; num5 < ParteDelCuerpoHumanoHelper.partesDePiernas.Count; num5++)
				{
					ParteDelCuerpoHumano parteEstimulada3 = ParteDelCuerpoHumanoHelper.partesDePiernas[num5];
					for (int num6 = 0; num6 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num6++)
					{
						ParteQuePuedeEstimular parteEstimulante8 = ParteQuePuedeEstimularHelper.puedenDesvestir[num6];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante8, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante8, null, resultado);
					}
					for (int num7 = 0; num7 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num7++)
					{
						ParteQuePuedeEstimular parteEstimulante9 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num7];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada3, parteEstimulante9, null, resultado);
					}
				}
				for (int num8 = 0; num8 < ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero.Count; num8++)
				{
					ParteDelCuerpoHumano parteEstimulada4 = ParteDelCuerpoHumanoHelper.partesDeTrozoDelantero[num8];
					for (int num9 = 0; num9 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num9++)
					{
						ParteQuePuedeEstimular parteEstimulante10 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num9];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante10, null, resultado);
					}
					for (int num10 = 0; num10 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num10++)
					{
						ParteQuePuedeEstimular parteEstimulante11 = ParteQuePuedeEstimularHelper.puedenDesvestir[num10];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante11, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada4, parteEstimulante11, null, resultado);
					}
				}
				for (int num11 = 0; num11 < ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero.Count; num11++)
				{
					ParteDelCuerpoHumano parteEstimulada5 = ParteDelCuerpoHumanoHelper.partesDeTrozoTrasero[num11];
					for (int num12 = 0; num12 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num12++)
					{
						ParteQuePuedeEstimular parteEstimulante12 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num12];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante12, null, resultado);
					}
					for (int num13 = 0; num13 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num13++)
					{
						ParteQuePuedeEstimular parteEstimulante13 = ParteQuePuedeEstimularHelper.puedenDesvestir[num13];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante13, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada5, parteEstimulante13, null, resultado);
					}
				}
				for (int num14 = 0; num14 < ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos.Count; num14++)
				{
					ParteDelCuerpoHumano parteEstimulada6 = ParteDelCuerpoHumanoHelper.partesDeInteraccionSenos[num14];
					for (int num15 = 0; num15 < ParteQuePuedeEstimularHelper.puedenQueHacenHumping.Count; num15++)
					{
						ParteQuePuedeEstimular parteEstimulante14 = ParteQuePuedeEstimularHelper.puedenQueHacenHumping[num15];
						Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante14, null, resultado);
					}
					for (int num16 = 0; num16 < ParteQuePuedeEstimularHelper.puedenDesvestir.Count; num16++)
					{
						ParteQuePuedeEstimular parteEstimulante15 = ParteQuePuedeEstimularHelper.puedenDesvestir[num16];
						Add(TipoDeEstimulo.peticionEjecucionDePose, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante15, null, resultado);
						Add(TipoDeEstimulo.guiandoBone, DireccionDeEstimulo.recibida, parteEstimulada6, parteEstimulante15, null, resultado);
					}
				}
				break;
			}
			default:
				Debug.LogError("OverrideInvertedCoitalRecibida aun no es compatible con parte: " + parteEstimulada);
				break;
			}
		}

		private static void OverrideInvertedVisualRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			if (!ParteQuePuedeEstimularHelper.puedenVerSet.Contains((int)parteEstimulante))
			{
				Debug.LogException(new NotSupportedException(parteEstimulante.ToString()));
				return;
			}
			switch (parteEstimulante)
			{
			case ParteQuePuedeEstimular.propSexToy:
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteEstimulada, ParteQuePuedeEstimular.ojos, tag, resultado);
				break;
			default:
				throw new ArgumentOutOfRangeException(parteEstimulante.ToString());
			case ParteQuePuedeEstimular.ojos:
				break;
			}
		}

		private static void OverrideInvertedTactilRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			switch (parteEstimulante)
			{
			case ParteQuePuedeEstimular.propSexToy:
			case ParteQuePuedeEstimular.dedo:
				Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada, ParteQuePuedeEstimular.manos, tag, resultado);
				break;
			case ParteQuePuedeEstimular.semen:
				Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada, ParteQuePuedeEstimular.pene, tag, resultado);
				break;
			}
		}

		private static void OverrideDadasGenericVisual(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, bool addSelf, ICollection<Data> resultado)
		{
			if (addSelf)
			{
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, parteEstimulante, null, resultado);
			}
			switch (parteEstimulante)
			{
			case ParteQuePuedeEstimular.propSexToy:
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.pene, null, resultado);
				break;
			case ParteQuePuedeEstimular.ojos:
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.pene, null, resultado);
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.semen, null, resultado);
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.dedo, null, resultado);
				break;
			case ParteQuePuedeEstimular.semen:
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.pene, null, resultado);
				break;
			case ParteQuePuedeEstimular.dedo:
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.pene, null, resultado);
				break;
			default:
				throw new ArgumentOutOfRangeException(parteEstimulante.ToString());
			case ParteQuePuedeEstimular.pene:
				break;
			}
		}

		private static void OverrideInvertedDadasGenericVisual(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, bool addSelf, ICollection<Data> resultado)
		{
			if (addSelf)
			{
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, parteEstimulante, null, resultado);
			}
			switch (parteEstimulante)
			{
			case ParteQuePuedeEstimular.pene:
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.ojos, null, resultado);
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.semen, null, resultado);
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.dedo, null, resultado);
				break;
			case ParteQuePuedeEstimular.semen:
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.ojos, null, resultado);
				break;
			case ParteQuePuedeEstimular.dedo:
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.dada, parteEstimulada, ParteQuePuedeEstimular.ojos, null, resultado);
				break;
			}
		}

		private static void OverrideRecibidaGeneric(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, bool addSelf, ICollection<Data> resultado)
		{
			if (addSelf)
			{
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, parteEstimulada, parteEstimulante, null, resultado);
			}
			if (!parteEstimulada.EsHole())
			{
				if (ParteDelCuerpoHumanoHelper.partesDeFacialSet.Contains((int)parteEstimulada))
				{
					Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, parteEstimulante, null, resultado);
				}
				if (ParteDelCuerpoHumanoHelper.partesDeTraseroSet.Contains((int)parteEstimulada))
				{
					Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, parteEstimulante, null, resultado);
					Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, parteEstimulante, null, resultado);
				}
				if (ParteDelCuerpoHumanoHelper.partesDeEntrepiernaSet.Contains((int)parteEstimulada))
				{
					Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, parteEstimulante, null, resultado);
					Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, parteEstimulante, null, resultado);
				}
			}
			switch (parteEstimulada)
			{
			case ParteDelCuerpoHumano.senos:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.pezones, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.vientreBajo:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.clitoris, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.labiosVaginales, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.perineo, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.labiosVaginales:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.clitoris, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.perineo:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.labiosVaginales, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.piernas:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.perineo, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vientreBajo, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.nalgas:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.perineo, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.caderas:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vientreBajo, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.coxis:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.cintura:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.pecho:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.senos, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.axilas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.cuello, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.espalda:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.senos, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.cuello, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.labios:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.lengua, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.bocaInterno:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.lengua, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.nariz:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.labios, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.mejillas:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.labios, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.mandibula:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.labios, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.cuello, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.anteBrazos:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.manos, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.brazos, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.canillas:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.pies, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.piernas, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.rodillas:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.piernas, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.hombros:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.axilas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.cuello, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.brazos:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.axilas, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.cabeza:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.cuello, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.vientre:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vientreBajo, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.abdomen:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.hombligo, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
				break;
			}
		}

		private static void OverrideInvertedRecibidaGeneric(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, bool addSelf, ICollection<Data> resultado)
		{
			if (addSelf)
			{
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, parteEstimulada, parteEstimulante, null, resultado);
			}
			switch (parteEstimulada)
			{
			case ParteDelCuerpoHumano.bocaInterno:
			{
				for (int k = 0; k < ParteDelCuerpoHumanoHelper.partesDeFacial.Count; k++)
				{
					Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumanoHelper.partesDeFacial[k], parteEstimulante, null, resultado);
				}
				break;
			}
			case ParteDelCuerpoHumano.pezones:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.senos, parteEstimulante, null, resultado);
				goto case ParteDelCuerpoHumano.senos;
			case ParteDelCuerpoHumano.ano:
			{
				for (int j = 0; j < ParteDelCuerpoHumanoHelper.partesDeTrasero.Count; j++)
				{
					Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumanoHelper.partesDeTrasero[j], parteEstimulante, null, resultado);
				}
				break;
			}
			case ParteDelCuerpoHumano.vag:
			{
				for (int i = 0; i < ParteDelCuerpoHumanoHelper.partesDeEntrepierna.Count; i++)
				{
					Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumanoHelper.partesDeEntrepierna[i], parteEstimulante, null, resultado);
				}
				break;
			}
			case ParteDelCuerpoHumano.clitoris:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vientreBajo, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.labiosVaginales, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.labiosVaginales:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vientreBajo, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.perineo, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.perineo:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.piernas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nalgas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vientreBajo, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.nalgas:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.caderas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.piernas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.coxis, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.cintura, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.senos:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.pecho, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.espalda, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.lengua:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.labios, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.labios:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.nariz, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.mejillas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.mandibula, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.manos:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.anteBrazos, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.pies:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.canillas, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.brazos:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.anteBrazos, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.piernas:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.canillas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.rodillas, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.axilas:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.hombros, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.brazos, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.pecho, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.cuello:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.espalda, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.hombros, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.cabeza, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.pecho, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.mandibula, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.vientreBajo:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.caderas, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vientre, parteEstimulante, null, resultado);
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.piernas, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.hombligo:
				Add(tipoDeEstimulo, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.abdomen, parteEstimulante, null, resultado);
				break;
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
				break;
			}
		}

		public static IReadOnlyList<Data> Overrides(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag)
		{
			Data data = new Data
			{
				tipoDeEstimulo = tipoDeEstimulo,
				direccion = direccion,
				parteEstimulada = parteEstimulada,
				parteEstimulante = parteEstimulante,
				tag = tag
			};
			(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string) key = data.ToKey();
			if (!m_overridesMem.TryGetValue(key, out var value))
			{
				value = OverridesSet(tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, tag).ToList();
				value.Sort((Data x, Data y) => y.Getpriorida().CompareTo(x.Getpriorida()));
				m_overridesMem.Add(key, value);
			}
			return value;
		}

		public static IReadOnlyCollection<Data> OverridesSet(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag)
		{
			Data data = new Data
			{
				tipoDeEstimulo = tipoDeEstimulo,
				direccion = direccion,
				parteEstimulada = parteEstimulada,
				parteEstimulante = parteEstimulante,
				tag = tag
			};
			(TipoDeEstimulo, DireccionDeEstimulo, ParteDelCuerpoHumano, ParteQuePuedeEstimular, string) key = data.ToKey();
			if (!m_overridesSetMem.TryGetValue(key, out var value))
			{
				value = new HashSet<Data>();
				m_overridesSetMem.Add(key, value);
				Overrides(tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, tag, value);
			}
			return value;
		}

		public static void Overrides(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			switch (direccion)
			{
			case DireccionDeEstimulo.recibida:
				OverridesRecibidas(tipoDeEstimulo, parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case DireccionDeEstimulo.dada:
				OverridesDadas(tipoDeEstimulo, parteEstimulada, parteEstimulante, tag, resultado);
				break;
			default:
				throw new ArgumentOutOfRangeException(direccion.ToString());
			}
		}

		private static void OverridesDadas(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.None:
				Debug.LogWarning("tipo de TipoDeEstimulo es None");
				break;
			case TipoDeEstimulo.visual:
				OverrideVisualDada(parteEstimulada, parteEstimulante, tag, resultado);
				OverrideDadasGenericVisual(parteEstimulada, parteEstimulante, tag, addSelf: false, resultado);
				break;
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.coital:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		private static void OverrideVisualDada(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			if (parteEstimulante.EsPenetrador())
			{
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, parteEstimulante, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, parteEstimulante, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, parteEstimulante, tag, resultado);
			}
		}

		private static void OverridesRecibidas(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			OverrideRecibidaGeneric(tipoDeEstimulo, parteEstimulada, parteEstimulante, tag, addSelf: false, resultado);
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.None:
				Debug.LogWarning("tipo de TipoDeEstimulo es None");
				break;
			case TipoDeEstimulo.visual:
				OverrideVisualRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case TipoDeEstimulo.tactil:
				OverrideTactilRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case TipoDeEstimulo.coital:
				OverrideCoitalRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case TipoDeEstimulo.desvestidura:
				OverrideDesvestiduraForzadaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case TipoDeEstimulo.peticionDesvestidura:
				OverrideDesvestiduraPedidaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case TipoDeEstimulo.ejecucionDePose:
				OverridePoseForzadaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case TipoDeEstimulo.peticionEjecucionDePose:
				OverridePosePedidaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case TipoDeEstimulo.guiandoBone:
				OverrideBonePedidaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			case TipoDeEstimulo.manipulandoBone:
				OverrideBoneForzadaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		private static void OverrideVisualRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			TipoDeEstimuloVisual tipoDeEstimuloVisual = parteEstimulante.ObtenerTipoDeEstimuloVisual();
			switch (tipoDeEstimuloVisual)
			{
			case TipoDeEstimuloVisual.None:
				Debug.LogWarning("tipo de TipoDeEstimuloVisual es None");
				goto case TipoDeEstimuloVisual.normal;
			case TipoDeEstimuloVisual.normal:
			{
				for (int i = 0; i < ParteQuePuedeEstimularHelper.puedenTocar.Count; i++)
				{
					ParteQuePuedeEstimular parteEstimulante2 = ParteQuePuedeEstimularHelper.puedenTocar[i];
					OverrideTactilRecibida(parteEstimulada, parteEstimulante2, tag, resultado);
					Add(TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, parteEstimulada, parteEstimulante2, tag, resultado);
				}
				Add(TipoDeEstimulo.visual, DireccionDeEstimulo.recibida, parteEstimulada, ParteQuePuedeEstimular.propSexToy, tag, resultado);
				break;
			}
			case TipoDeEstimuloVisual.fotografiada:
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimuloVisual.ToString());
			}
		}

		private static void OverrideTactilRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			if (tag == "golpe")
			{
				Debug.LogWarning("por ahora los golpes NO son consentidos");
				return;
			}
			if (parteEstimulante.EsPenetrador())
			{
				if (parteEstimulada.PuedeSerPenetrada())
				{
					OverrideCoitalRecibida(parteEstimulada, parteEstimulante, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, parteEstimulada, parteEstimulante, tag, resultado);
				}
				if (parteEstimulada.EsTrasero())
				{
					OverrideCoitalRecibida(ParteDelCuerpoHumano.ano, parteEstimulante, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, parteEstimulante, tag, resultado);
				}
				if (parteEstimulada.EsEntrepierna())
				{
					OverrideCoitalRecibida(ParteDelCuerpoHumano.vag, parteEstimulante, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, parteEstimulante, tag, resultado);
				}
				if (parteEstimulada.EsAproximadoOral())
				{
					OverrideCoitalRecibida(ParteDelCuerpoHumano.bocaInterno, parteEstimulante, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, parteEstimulante, tag, resultado);
				}
			}
			if (parteEstimulante.EsHumpingParte())
			{
				if (parteEstimulada.EsTrasero() || parteEstimulada.EsEntrepierna())
				{
					OverrideCoitalRecibida(ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, tag, resultado);
					OverrideCoitalRecibida(ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, tag, resultado);
				}
				if (parteEstimulada.EsAproximadoOral())
				{
					OverrideCoitalRecibida(ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, tag, resultado);
				}
			}
			if (parteEstimulante.EsManipuladorParte())
			{
				OverrideBoneForzadaRecibida(parteEstimulada, parteEstimulante, tag, resultado);
				Add(TipoDeEstimulo.manipulandoBone, DireccionDeEstimulo.recibida, parteEstimulada, parteEstimulante, tag, resultado);
				if (parteEstimulada.EsTrasero())
				{
					OverrideCoitalRecibida(ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.dedo, tag, resultado);
					OverrideCoitalRecibida(ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.propSexToy, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.dedo, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.propSexToy, tag, resultado);
				}
				if (parteEstimulada.EsEntrepierna())
				{
					OverrideCoitalRecibida(ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.dedo, tag, resultado);
					OverrideCoitalRecibida(ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.propSexToy, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.dedo, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.propSexToy, tag, resultado);
				}
				if (parteEstimulada.EsAproximadoOral())
				{
					OverrideCoitalRecibida(ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.dedo, tag, resultado);
					OverrideCoitalRecibida(ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.propSexToy, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.dedo, tag, resultado);
					Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.propSexToy, tag, resultado);
				}
			}
			if (parteEstimulante == ParteQuePuedeEstimular.semen && (parteEstimulada.EsTrozoDelantero() || parteEstimulada.EsTrozoTrasero()))
			{
				OverrideCoitalRecibida(ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, tag, resultado);
				OverrideCoitalRecibida(ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, tag, resultado);
			}
		}

		private static void OverrideCoitalRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
		}

		private static void OverrideDesvestiduraForzadaRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			if (parteEstimulada.EsTrasero())
			{
				OverrideCoitalRecibida(ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, tag, resultado);
			}
			if (parteEstimulada.EsEntrepierna())
			{
				OverrideCoitalRecibida(ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, tag, resultado);
			}
			if (parteEstimulada.EsAproximadoOral())
			{
				OverrideCoitalRecibida(ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, tag, resultado);
			}
		}

		private static void OverrideDesvestiduraPedidaRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
		}

		private static void OverridePoseForzadaRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			if (parteEstimulada.EsTrasero())
			{
				OverrideCoitalRecibida(ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.ano, ParteQuePuedeEstimular.pene, tag, resultado);
			}
			if (parteEstimulada.EsEntrepierna())
			{
				OverrideCoitalRecibida(ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.vag, ParteQuePuedeEstimular.pene, tag, resultado);
			}
			if (parteEstimulada.EsAproximadoOral())
			{
				OverrideCoitalRecibida(ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, tag, resultado);
				Add(TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, ParteDelCuerpoHumano.bocaInterno, ParteQuePuedeEstimular.pene, tag, resultado);
			}
		}

		private static void OverridePosePedidaRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
		}

		private static void OverrideBoneForzadaRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
		}

		private static void OverrideBonePedidaRecibida(ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
		}

		private static bool InteraccionEsValida(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag)
		{
			switch (direccion)
			{
			case DireccionDeEstimulo.recibida:
				switch (tipoDeEstimulo)
				{
				case TipoDeEstimulo.tactil:
					return parteEstimulante.PuedeTocar();
				case TipoDeEstimulo.visual:
					return parteEstimulante.PuedeVer();
				case TipoDeEstimulo.coital:
					if (parteEstimulante.EsPenetrador())
					{
						return parteEstimulada.EsHole();
					}
					return false;
				case TipoDeEstimulo.desvestidura:
				case TipoDeEstimulo.peticionDesvestidura:
				case TipoDeEstimulo.ejecucionDePose:
				case TipoDeEstimulo.peticionEjecucionDePose:
					if (!parteEstimulante.EsManipuladorParte())
					{
						return parteEstimulante.EsConmunicadorParte();
					}
					return true;
				case TipoDeEstimulo.guiandoBone:
				case TipoDeEstimulo.manipulandoBone:
					if (parteEstimulante.EsManipuladorParte() || parteEstimulante.EsConmunicadorParte())
					{
						return parteEstimulada.EsSkeleto();
					}
					return false;
				default:
					throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
				}
			case DireccionDeEstimulo.dada:
				if (tipoDeEstimulo == TipoDeEstimulo.visual)
				{
					if (parteEstimulada == ParteDelCuerpoHumano.ojos)
					{
						return true;
					}
					return false;
				}
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			default:
				throw new ArgumentOutOfRangeException(direccion.ToString());
			}
		}

		private static void Add(TipoDeEstimulo tipoDeEstimulo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano parteEstimulada, ParteQuePuedeEstimular parteEstimulante, string tag, ICollection<Data> resultado)
		{
			if (InteraccionEsValida(tipoDeEstimulo, direccion, parteEstimulada, parteEstimulante, tag))
			{
				resultado.Add(new Data
				{
					tipoDeEstimulo = tipoDeEstimulo,
					direccion = direccion,
					parteEstimulada = parteEstimulada,
					parteEstimulante = parteEstimulante,
					tag = tag
				});
			}
		}
	}
}
