using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets
{
	public static class ParteDelCuerpoHumanoHelper
	{
		public const float minPezonesBrightness = 30f;

		public const float maxPezonesBrightness = 75f;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeSkeleto;

		public static readonly IReadOnlyCollection<int> partesDeSkeletoSet;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> holes;

		public static readonly IReadOnlyCollection<int> holesSet;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeFacial;

		public static readonly IReadOnlyCollection<int> partesDeFacialSet;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeTrasero;

		public static readonly IReadOnlyCollection<int> partesDeTraseroSet;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeEntrepierna;

		public static readonly IReadOnlyCollection<int> partesDeEntrepiernaSet;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeBrazos;

		public static readonly IReadOnlyCollection<int> partesDeBrazosSet;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDePiernas;

		public static readonly IReadOnlyCollection<int> partesDePiernasSet;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeTrozoTrasero;

		public static readonly IReadOnlyCollection<int> partesDeTrozoTraseroSet;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeTrozoDelantero;

		public static readonly IReadOnlyCollection<int> partesDeTrozoDelanteroSet;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccionFemenina;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccionOral;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccionVaginal;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccionAnal;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccionNalgas;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccionSenos;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccionRostro;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccionGlobosOculares;

		public static readonly IReadOnlyList<ParteDelCuerpoHumano> partesDeInteraccionCuerpoFemenino;

		public static readonly IReadOnlyCollection<int> partesDeInteraccionFemeninaSet;

		public static readonly IReadOnlyCollection<int> partesDeInteraccionOralSet;

		public static readonly IReadOnlyCollection<int> partesDeInteraccionVaginalSet;

		public static readonly IReadOnlyCollection<int> partesDeInteraccionAnalSet;

		public static readonly IReadOnlyCollection<int> partesDeInteraccionNalgasSet;

		public static readonly IReadOnlyCollection<int> partesDeInteraccionSenosSet;

		public static readonly IReadOnlyCollection<int> partesDeInteraccionRostroSet;

		public static readonly IReadOnlyCollection<int> partesDeInteraccionGlobosOcularesSet;

		public static readonly IReadOnlyCollection<int> partesDeInteraccionCuerpoFemeninoSet;

		static ParteDelCuerpoHumanoHelper()
		{
			List<ParteDelCuerpoHumano> source = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.bocaInterno,
				ParteDelCuerpoHumano.lengua,
				ParteDelCuerpoHumano.labios
			};
			partesDeInteraccionOral = source;
			partesDeInteraccionOralSet = new HashSet<int>(source.Cast<int>());
			List<ParteDelCuerpoHumano> source2 = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.vag,
				ParteDelCuerpoHumano.labiosVaginales,
				ParteDelCuerpoHumano.clitoris,
				ParteDelCuerpoHumano.vientreBajo
			};
			partesDeInteraccionVaginal = source2;
			partesDeInteraccionVaginalSet = new HashSet<int>(source2.Cast<int>());
			List<ParteDelCuerpoHumano> source3 = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.ano,
				ParteDelCuerpoHumano.perineo
			};
			partesDeInteraccionAnal = source3;
			partesDeInteraccionAnalSet = new HashSet<int>(source3.Cast<int>());
			List<ParteDelCuerpoHumano> source4 = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.nalgas,
				ParteDelCuerpoHumano.coxis
			};
			partesDeInteraccionNalgas = source4;
			partesDeInteraccionNalgasSet = new HashSet<int>(source4.Cast<int>());
			List<ParteDelCuerpoHumano> source5 = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.senos,
				ParteDelCuerpoHumano.pezones
			};
			partesDeInteraccionSenos = source5;
			partesDeInteraccionSenosSet = new HashSet<int>(source5.Cast<int>());
			List<ParteDelCuerpoHumano> source6 = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.mandibula,
				ParteDelCuerpoHumano.nariz,
				ParteDelCuerpoHumano.mejillas,
				ParteDelCuerpoHumano.cejas,
				ParteDelCuerpoHumano.cienes,
				ParteDelCuerpoHumano.frente,
				ParteDelCuerpoHumano.orejas,
				ParteDelCuerpoHumano.ojos
			};
			partesDeInteraccionRostro = source6;
			partesDeInteraccionRostroSet = new HashSet<int>(source6.Cast<int>());
			List<ParteDelCuerpoHumano> source7 = new List<ParteDelCuerpoHumano> { ParteDelCuerpoHumano.globosOculares };
			partesDeInteraccionGlobosOculares = source7;
			partesDeInteraccionGlobosOcularesSet = new HashSet<int>(source7.Cast<int>());
			List<ParteDelCuerpoHumano> source8 = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.cabeza,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.cintura,
				ParteDelCuerpoHumano.cuello,
				ParteDelCuerpoHumano.caderas,
				ParteDelCuerpoHumano.vientre,
				ParteDelCuerpoHumano.abdomen,
				ParteDelCuerpoHumano.hombligo,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.hombros,
				ParteDelCuerpoHumano.axilas,
				ParteDelCuerpoHumano.brazos,
				ParteDelCuerpoHumano.anteBrazos,
				ParteDelCuerpoHumano.manos,
				ParteDelCuerpoHumano.piernas,
				ParteDelCuerpoHumano.rodillas,
				ParteDelCuerpoHumano.canillas,
				ParteDelCuerpoHumano.pies
			};
			partesDeInteraccionCuerpoFemenino = source8;
			partesDeInteraccionCuerpoFemeninoSet = new HashSet<int>(source8.Cast<int>());
			List<ParteDelCuerpoHumano> list = new List<ParteDelCuerpoHumano>();
			foreach (ParteDelCuerpoHumano item in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
			{
				if (item.EsFemenina())
				{
					list.Add(item);
				}
			}
			partesDeInteraccionFemenina = list;
			partesDeInteraccionFemeninaSet = new HashSet<int>(list.Cast<int>());
			if (partesDeInteraccionOral.Count + partesDeInteraccionVaginal.Count + partesDeInteraccionAnal.Count + partesDeInteraccionNalgas.Count + partesDeInteraccionSenos.Count + partesDeInteraccionRostro.Count + partesDeInteraccionGlobosOculares.Count + partesDeInteraccionCuerpoFemenino.Count != partesDeInteraccionFemeninaSet.Count)
			{
				Debug.LogError("Partes de interaccion femeninas no se creo correctamente");
			}
			foreach (ParteDelCuerpoHumano item2 in partesDeInteraccionOral)
			{
				if (!partesDeInteraccionFemeninaSet.Contains((int)item2))
				{
					Debug.LogError("Parte: " + item2.ToString() + " no existe en partes femeninas de interaccion");
				}
			}
			foreach (ParteDelCuerpoHumano item3 in partesDeInteraccionVaginal)
			{
				if (!partesDeInteraccionFemeninaSet.Contains((int)item3))
				{
					Debug.LogError("Parte: " + item3.ToString() + " no existe en partes femeninas de interaccion");
				}
			}
			foreach (ParteDelCuerpoHumano item4 in partesDeInteraccionAnal)
			{
				if (!partesDeInteraccionFemeninaSet.Contains((int)item4))
				{
					Debug.LogError("Parte: " + item4.ToString() + " no existe en partes femeninas de interaccion");
				}
			}
			foreach (ParteDelCuerpoHumano partesDeInteraccionNalga in partesDeInteraccionNalgas)
			{
				if (!partesDeInteraccionFemeninaSet.Contains((int)partesDeInteraccionNalga))
				{
					Debug.LogError("Parte: " + partesDeInteraccionNalga.ToString() + " no existe en partes femeninas de interaccion");
				}
			}
			foreach (ParteDelCuerpoHumano partesDeInteraccionSeno in partesDeInteraccionSenos)
			{
				if (!partesDeInteraccionFemeninaSet.Contains((int)partesDeInteraccionSeno))
				{
					Debug.LogError("Parte: " + partesDeInteraccionSeno.ToString() + " no existe en partes femeninas de interaccion");
				}
			}
			foreach (ParteDelCuerpoHumano item5 in partesDeInteraccionRostro)
			{
				if (!partesDeInteraccionFemeninaSet.Contains((int)item5))
				{
					Debug.LogError("Parte: " + item5.ToString() + " no existe en partes femeninas de interaccion");
				}
			}
			foreach (ParteDelCuerpoHumano partesDeInteraccionGlobosOculare in partesDeInteraccionGlobosOculares)
			{
				if (!partesDeInteraccionFemeninaSet.Contains((int)partesDeInteraccionGlobosOculare))
				{
					Debug.LogError("Parte: " + partesDeInteraccionGlobosOculare.ToString() + " no existe en partes femeninas de interaccion");
				}
			}
			foreach (ParteDelCuerpoHumano item6 in partesDeInteraccionCuerpoFemenino)
			{
				if (!partesDeInteraccionFemeninaSet.Contains((int)item6))
				{
					Debug.LogError("Parte: " + item6.ToString() + " no existe en partes femeninas de interaccion");
				}
			}
			partesDeTraseroSet = new HashSet<int>((partesDeTrasero = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.coxis,
				ParteDelCuerpoHumano.nalgas,
				ParteDelCuerpoHumano.perineo,
				ParteDelCuerpoHumano.ano,
				ParteDelCuerpoHumano.caderas
			}).Cast<int>());
			partesDeEntrepiernaSet = new HashSet<int>((partesDeEntrepierna = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.piernas,
				ParteDelCuerpoHumano.vientreBajo,
				ParteDelCuerpoHumano.perineo,
				ParteDelCuerpoHumano.clitoris,
				ParteDelCuerpoHumano.labiosVaginales,
				ParteDelCuerpoHumano.vag,
				ParteDelCuerpoHumano.caderas
			}).Cast<int>());
			partesDeTrozoTraseroSet = new HashSet<int>((partesDeTrozoTrasero = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.coxis,
				ParteDelCuerpoHumano.espalda,
				ParteDelCuerpoHumano.cintura,
				ParteDelCuerpoHumano.caderas
			}).Cast<int>());
			partesDeTrozoDelanteroSet = new HashSet<int>((partesDeTrozoDelantero = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.vientreBajo,
				ParteDelCuerpoHumano.pecho,
				ParteDelCuerpoHumano.vientre,
				ParteDelCuerpoHumano.abdomen,
				ParteDelCuerpoHumano.hombligo,
				ParteDelCuerpoHumano.cintura,
				ParteDelCuerpoHumano.caderas
			}).Cast<int>());
			partesDeFacialSet = new HashSet<int>((partesDeFacial = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.mandibula,
				ParteDelCuerpoHumano.nariz,
				ParteDelCuerpoHumano.mejillas,
				ParteDelCuerpoHumano.cejas,
				ParteDelCuerpoHumano.cienes,
				ParteDelCuerpoHumano.frente,
				ParteDelCuerpoHumano.orejas,
				ParteDelCuerpoHumano.labios,
				ParteDelCuerpoHumano.bocaInterno,
				ParteDelCuerpoHumano.lengua,
				ParteDelCuerpoHumano.globosOculares,
				ParteDelCuerpoHumano.ojos,
				ParteDelCuerpoHumano.cabeza
			}).Cast<int>());
			partesDeBrazosSet = new HashSet<int>((partesDeBrazos = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.manos,
				ParteDelCuerpoHumano.anteBrazos,
				ParteDelCuerpoHumano.brazos
			}).Cast<int>());
			partesDePiernasSet = new HashSet<int>((partesDePiernas = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.pies,
				ParteDelCuerpoHumano.canillas,
				ParteDelCuerpoHumano.piernas
			}).Cast<int>());
			holesSet = new HashSet<int>((holes = new List<ParteDelCuerpoHumano>
			{
				ParteDelCuerpoHumano.bocaInterno,
				ParteDelCuerpoHumano.vag,
				ParteDelCuerpoHumano.ano
			}).Cast<int>());
			ICollection enumValoresObject = typeof(HumanBodyBones).GetEnumValoresObject();
			List<ParteDelCuerpoHumano> list2 = new List<ParteDelCuerpoHumano>();
			foreach (HumanBodyBones item7 in enumValoresObject)
			{
				if (item7.TryParceToParteDelCuerpoHumano(out var parteDelCuerpo))
				{
					list2.Add(parteDelCuerpo);
				}
			}
			partesDeSkeleto = list2.Distinct().ToList();
			partesDeSkeletoSet = new HashSet<int>(list2.Cast<int>());
		}

		public static bool TryObtenerParteDelCuerpoHumano(this string parte, out ParteDelCuerpoHumano r)
		{
			if (Enum.TryParse<ParteDelCuerpoHumano>(parte, out r))
			{
				return true;
			}
			return false;
		}

		public static bool EsBrazos(this ParteDelCuerpoHumano parte)
		{
			return partesDeBrazosSet.Contains((int)parte);
		}

		public static bool EsOralInteraction(this ParteDelCuerpoHumano parte)
		{
			return partesDeInteraccionOralSet.Contains((int)parte);
		}

		public static bool EsVaginalInteraction(this ParteDelCuerpoHumano parte)
		{
			return partesDeInteraccionVaginalSet.Contains((int)parte);
		}

		public static bool EsAnalInteraction(this ParteDelCuerpoHumano parte)
		{
			return partesDeInteraccionAnalSet.Contains((int)parte);
		}

		public static bool EsRostro(this ParteDelCuerpoHumano parte)
		{
			return partesDeInteraccionRostroSet.Contains((int)parte);
		}

		public static bool PuedeTactilInvertirse(this ParteDelCuerpoHumano parteEstimulada)
		{
			if (parteEstimulada == ParteDelCuerpoHumano.manos)
			{
				return true;
			}
			return false;
		}

		public static bool PuedePenetrarInvertido(this ParteDelCuerpoHumano parteEstimulada)
		{
			switch (parteEstimulada)
			{
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.pene:
				return true;
			default:
				return false;
			}
		}

		public static ParteQuePuedeEstimular SwitchVagAnusComtibilidad(this ParteDelCuerpoHumano parteEstimulada)
		{
			switch (parteEstimulada)
			{
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
				return ParteQuePuedeEstimular.piernas;
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
				return ParteQuePuedeEstimular.manos;
			case ParteDelCuerpoHumano.pene:
				return ParteQuePuedeEstimular.pene;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.hombligo:
				return ParteQuePuedeEstimular.torzo;
			case ParteDelCuerpoHumano.lengua:
				return ParteQuePuedeEstimular.lengua;
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
				return ParteQuePuedeEstimular.boca;
			case ParteDelCuerpoHumano.ojos:
				return ParteQuePuedeEstimular.ojos;
			case ParteDelCuerpoHumano.vag:
				return ParteQuePuedeEstimular.propSexToy;
			case ParteDelCuerpoHumano.ano:
				return ParteQuePuedeEstimular.noEspecificada;
			default:
				return ParteQuePuedeEstimular.None;
			}
		}

		public static ParteQuePuedeEstimular Switch(this ParteDelCuerpoHumano parteEstimulada)
		{
			switch (parteEstimulada)
			{
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
				return ParteQuePuedeEstimular.piernas;
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
				return ParteQuePuedeEstimular.manos;
			case ParteDelCuerpoHumano.pene:
				return ParteQuePuedeEstimular.pene;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.hombligo:
				return ParteQuePuedeEstimular.torzo;
			case ParteDelCuerpoHumano.lengua:
				return ParteQuePuedeEstimular.lengua;
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
				return ParteQuePuedeEstimular.boca;
			case ParteDelCuerpoHumano.ojos:
				return ParteQuePuedeEstimular.ojos;
			default:
				return ParteQuePuedeEstimular.noEspecificada;
			}
		}

		public static bool EsCoitoOral(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.lengua:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.orejas:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsCoitoVaginal(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.vag:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsCoitoAnal(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsFemenina(this ParteDelCuerpoHumano parte)
		{
			return parte switch
			{
				ParteDelCuerpoHumano.testiculos => false, 
				ParteDelCuerpoHumano.pene => false, 
				_ => true, 
			};
		}

		public static bool EsSkeleto(this ParteDelCuerpoHumano parte)
		{
			return partesDeSkeletoSet.Contains((int)parte);
		}

		public static bool EsHole(this ParteDelCuerpoHumano parte)
		{
			return holesSet.Contains((int)parte);
		}

		public static bool PuedeSerPenetrada(this ParteDelCuerpoHumano parte)
		{
			return holesSet.Contains((int)parte);
		}

		public static bool PuedePenetrarReal(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pene:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
			case ParteDelCuerpoHumano.testiculos:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsAproximadoOral(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.lengua:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.orejas:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsFacial(this ParteDelCuerpoHumano parte)
		{
			return partesDeFacialSet.Contains((int)parte);
		}

		public static bool EsTrasero(this ParteDelCuerpoHumano parte)
		{
			return partesDeTraseroSet.Contains((int)parte);
		}

		public static bool EsEntrepierna(this ParteDelCuerpoHumano parte)
		{
			return partesDeEntrepiernaSet.Contains((int)parte);
		}

		public static bool EsTrozoTrasero(this ParteDelCuerpoHumano parte)
		{
			return partesDeTrozoTraseroSet.Contains((int)parte);
		}

		public static bool EsTrozoDelantero(this ParteDelCuerpoHumano parte)
		{
			return partesDeTrozoDelanteroSet.Contains((int)parte);
		}

		public static bool EsNoNaturalSocialmenteCoital(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.ano:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsSemiPrivadaSocialmenteVisual(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return false;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.pies:
				return true;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsSemiPrivadaSocialmenteTactil(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return false;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.pies:
				return true;
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.orejas:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsSemiPrivadaSocialmenteCoital(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
				return false;
			case ParteDelCuerpoHumano.bocaInterno:
				return true;
			default:
				return parte.EsSemiPrivadaSocialmenteVisual();
			}
		}

		public static bool EsPrivadaSocialmenteCoital(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
				return true;
			case ParteDelCuerpoHumano.bocaInterno:
				return false;
			default:
				return parte.EsPrivadaSocialmenteVisual();
			}
		}

		public static bool EsMuyPrivadaSocialmenteTactil(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsPrivadaSocialmenteTactil(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.orejas:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsPrivadaSocialmenteVisual(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool EsMuyPrivadaSocialmenteVisual(this ParteDelCuerpoHumano parte)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pezones:
			case ParteDelCuerpoHumano.labiosVaginales:
			case ParteDelCuerpoHumano.clitoris:
			case ParteDelCuerpoHumano.ano:
			case ParteDelCuerpoHumano.vag:
			case ParteDelCuerpoHumano.pene:
			case ParteDelCuerpoHumano.testiculos:
				return true;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.cuello:
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.axilas:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.manos:
			case ParteDelCuerpoHumano.senos:
			case ParteDelCuerpoHumano.coxis:
			case ParteDelCuerpoHumano.vientre:
			case ParteDelCuerpoHumano.nalgas:
			case ParteDelCuerpoHumano.vientreBajo:
			case ParteDelCuerpoHumano.perineo:
			case ParteDelCuerpoHumano.hombligo:
			case ParteDelCuerpoHumano.piernas:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.canillas:
			case ParteDelCuerpoHumano.pies:
			case ParteDelCuerpoHumano.lengua:
			case ParteDelCuerpoHumano.orejas:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadVisual(this IReadOnlyList<ParteDelCuerpoHumano> list, IParteDelCuerpoHumanoPrioridades prioridades, PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return prioridades.ObtenerLaDeMayorPrioridadVisual(contexto, list);
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadVisual(this IReadOnlyList<ParteDelCuerpoHumano> list, IParteDelCuerpoHumanoPrioridades prioridades, PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return prioridades.ObtenerLaDeMenorPrioridadVisual(contexto, list);
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadTactil(this IReadOnlyList<ParteDelCuerpoHumano> list, IParteDelCuerpoHumanoPrioridades prioridades, PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return prioridades.ObtenerLaDeMayorPrioridadTactil(contexto, list);
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadTactil(this IReadOnlyList<ParteDelCuerpoHumano> list, IParteDelCuerpoHumanoPrioridades prioridades, PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return prioridades.ObtenerLaDeMenorPrioridadTactil(contexto, list);
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadCoital(this IReadOnlyList<ParteDelCuerpoHumano> list, IParteDelCuerpoHumanoPrioridades prioridades, PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return prioridades.ObtenerLaDeMayorPrioridadCoital(contexto, list);
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadCoital(this IReadOnlyList<ParteDelCuerpoHumano> list, IParteDelCuerpoHumanoPrioridades prioridades, PrioridadDeParteDelCuerpoHumanoContexto contexto)
		{
			return prioridades.ObtenerLaDeMenorPrioridadCoital(contexto, list);
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadVisualFixed(this IReadOnlyList<ParteDelCuerpoHumano> list, Sexo sexo)
		{
			if (list.Count == 0)
			{
				throw new InvalidOperationException();
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			int num = parteDelCuerpoHumano.PrioridadVisualFixed(sexo);
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				int num2 = parteDelCuerpoHumano2.PrioridadVisualFixed(sexo);
				if (num2 > num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadVisualFixed(this IReadOnlyList<ParteDelCuerpoHumano> list, Sexo sexo)
		{
			if (list.Count == 0)
			{
				throw new InvalidOperationException();
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			int num = parteDelCuerpoHumano.PrioridadVisualFixed(sexo);
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				int num2 = parteDelCuerpoHumano2.PrioridadVisualFixed(sexo);
				if (num2 < num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadTactilFixed(this IReadOnlyList<ParteDelCuerpoHumano> list, Sexo sexo)
		{
			if (list.Count == 0)
			{
				throw new InvalidOperationException();
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			int num = parteDelCuerpoHumano.PrioridadTactilFixed(sexo);
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				int num2 = parteDelCuerpoHumano2.PrioridadTactilFixed(sexo);
				if (num2 > num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadTactilFixed(this IReadOnlyList<ParteDelCuerpoHumano> list, Sexo sexo)
		{
			if (list.Count == 0)
			{
				throw new InvalidOperationException();
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			int num = parteDelCuerpoHumano.PrioridadTactilFixed(sexo);
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				int num2 = parteDelCuerpoHumano2.PrioridadTactilFixed(sexo);
				if (num2 < num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadCoitalFixed(this IReadOnlyList<ParteDelCuerpoHumano> list, Sexo sexo)
		{
			if (list.Count == 0)
			{
				throw new InvalidOperationException();
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			int num = parteDelCuerpoHumano.PrioridadCoitalFixed(sexo);
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				int num2 = parteDelCuerpoHumano2.PrioridadCoitalFixed(sexo);
				if (num2 > num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		public static ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadCoitalFixed(this IReadOnlyList<ParteDelCuerpoHumano> list, Sexo sexo)
		{
			if (list.Count == 0)
			{
				throw new InvalidOperationException();
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = list[0];
			int num = parteDelCuerpoHumano.PrioridadCoitalFixed(sexo);
			int count = list.Count;
			for (int i = 1; i < count; i++)
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano2 = list[i];
				int num2 = parteDelCuerpoHumano2.PrioridadCoitalFixed(sexo);
				if (num2 < num)
				{
					num = num2;
					parteDelCuerpoHumano = parteDelCuerpoHumano2;
				}
			}
			return parteDelCuerpoHumano;
		}

		public static int PrioridadCoitalFixed(this ParteDelCuerpoHumano parte, Sexo sexo)
		{
			switch (sexo)
			{
			case Sexo.noDefinido:
			case Sexo.masculino:
				return parte switch
				{
					ParteDelCuerpoHumano.ano => 40, 
					ParteDelCuerpoHumano.bocaInterno => 30, 
					_ => Mathf.Clamp(parte.PrioridadVisualFixed(sexo) / 2, 1, 29), 
				};
			case Sexo.femenino:
				return parte switch
				{
					ParteDelCuerpoHumano.ano => 40, 
					ParteDelCuerpoHumano.vag => 35, 
					ParteDelCuerpoHumano.bocaInterno => 30, 
					_ => Mathf.Clamp(parte.PrioridadVisualFixed(sexo) / 2, 1, 29), 
				};
			default:
				throw new ArgumentOutOfRangeException(sexo.ToString());
			}
		}

		public static int PrioridadTactilFixed(this ParteDelCuerpoHumano parte, Sexo sexo)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.globosOculares:
				return 40;
			case ParteDelCuerpoHumano.ano:
				return 39;
			case ParteDelCuerpoHumano.clitoris:
				if (sexo != Sexo.femenino)
				{
					return 0;
				}
				return 38;
			case ParteDelCuerpoHumano.vag:
				if (sexo != Sexo.femenino)
				{
					return 0;
				}
				return 37;
			case ParteDelCuerpoHumano.labiosVaginales:
				if (sexo != Sexo.femenino)
				{
					return 0;
				}
				return 36;
			case ParteDelCuerpoHumano.ojos:
				return 35;
			case ParteDelCuerpoHumano.perineo:
				return 34;
			case ParteDelCuerpoHumano.vientreBajo:
				return 33;
			case ParteDelCuerpoHumano.testiculos:
				if (sexo != Sexo.masculino)
				{
					return 0;
				}
				return 32;
			case ParteDelCuerpoHumano.pene:
				if (sexo != Sexo.masculino)
				{
					return 0;
				}
				return 31;
			case ParteDelCuerpoHumano.lengua:
				return 30;
			case ParteDelCuerpoHumano.bocaInterno:
				return 29;
			case ParteDelCuerpoHumano.pezones:
				return 28;
			case ParteDelCuerpoHumano.senos:
				return 27;
			case ParteDelCuerpoHumano.nalgas:
				return 26;
			case ParteDelCuerpoHumano.vientre:
				return 25;
			case ParteDelCuerpoHumano.labios:
				return 24;
			case ParteDelCuerpoHumano.coxis:
				return 23;
			case ParteDelCuerpoHumano.cuello:
				return 22;
			case ParteDelCuerpoHumano.axilas:
				return 21;
			case ParteDelCuerpoHumano.hombligo:
				return 20;
			case ParteDelCuerpoHumano.piernas:
				return 19;
			case ParteDelCuerpoHumano.pies:
				return 18;
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
				return 15;
			case ParteDelCuerpoHumano.manos:
				return 14;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.canillas:
				return 10;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.orejas:
				return 5;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static int PrioridadVisualFixed(this ParteDelCuerpoHumano parte, Sexo sexo)
		{
			switch (parte)
			{
			case ParteDelCuerpoHumano.pene:
				if (sexo != Sexo.masculino)
				{
					return 0;
				}
				return 40;
			case ParteDelCuerpoHumano.vag:
				if (sexo != Sexo.femenino)
				{
					return 0;
				}
				return 39;
			case ParteDelCuerpoHumano.labiosVaginales:
				if (sexo != Sexo.femenino)
				{
					return 0;
				}
				return 38;
			case ParteDelCuerpoHumano.clitoris:
				if (sexo != Sexo.femenino)
				{
					return 0;
				}
				return 37;
			case ParteDelCuerpoHumano.testiculos:
				if (sexo != Sexo.masculino)
				{
					return 0;
				}
				return 36;
			case ParteDelCuerpoHumano.pezones:
				return 35;
			case ParteDelCuerpoHumano.vientreBajo:
				return 34;
			case ParteDelCuerpoHumano.ano:
				return 33;
			case ParteDelCuerpoHumano.perineo:
				return 32;
			case ParteDelCuerpoHumano.senos:
				return 31;
			case ParteDelCuerpoHumano.nalgas:
				return 30;
			case ParteDelCuerpoHumano.vientre:
				return 29;
			case ParteDelCuerpoHumano.coxis:
				return 28;
			case ParteDelCuerpoHumano.cuello:
				return 27;
			case ParteDelCuerpoHumano.axilas:
				return 26;
			case ParteDelCuerpoHumano.hombligo:
				return 25;
			case ParteDelCuerpoHumano.piernas:
				return 24;
			case ParteDelCuerpoHumano.manos:
				return 23;
			case ParteDelCuerpoHumano.pies:
				return 22;
			case ParteDelCuerpoHumano.abdomen:
			case ParteDelCuerpoHumano.caderas:
			case ParteDelCuerpoHumano.canillas:
				return 15;
			case ParteDelCuerpoHumano.pecho:
			case ParteDelCuerpoHumano.espalda:
			case ParteDelCuerpoHumano.cintura:
			case ParteDelCuerpoHumano.cabeza:
			case ParteDelCuerpoHumano.hombros:
			case ParteDelCuerpoHumano.brazos:
			case ParteDelCuerpoHumano.anteBrazos:
			case ParteDelCuerpoHumano.rodillas:
			case ParteDelCuerpoHumano.orejas:
				return 10;
			case ParteDelCuerpoHumano.nariz:
			case ParteDelCuerpoHumano.cienes:
			case ParteDelCuerpoHumano.frente:
				return 5;
			case ParteDelCuerpoHumano.mandibula:
			case ParteDelCuerpoHumano.labios:
			case ParteDelCuerpoHumano.bocaInterno:
			case ParteDelCuerpoHumano.mejillas:
			case ParteDelCuerpoHumano.ojos:
			case ParteDelCuerpoHumano.globosOculares:
			case ParteDelCuerpoHumano.cejas:
			case ParteDelCuerpoHumano.lengua:
				return 1;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool TryParceToParteDelCuerpoHumano(this HumanBodyBones humanBodyBones, out ParteDelCuerpoHumano parteDelCuerpo)
		{
			ParteDelCuerpoHumano? parteDelCuerpoHumano = null;
			switch (humanBodyBones)
			{
			case HumanBodyBones.Hips:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.caderas;
				break;
			case HumanBodyBones.LeftUpperLeg:
			case HumanBodyBones.RightUpperLeg:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.piernas;
				break;
			case HumanBodyBones.LeftLowerLeg:
			case HumanBodyBones.RightLowerLeg:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.canillas;
				break;
			case HumanBodyBones.LeftFoot:
			case HumanBodyBones.RightFoot:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.pies;
				break;
			case HumanBodyBones.Spine:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.cintura;
				break;
			case HumanBodyBones.Chest:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.pecho;
				break;
			case HumanBodyBones.Neck:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.cuello;
				break;
			case HumanBodyBones.Head:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.cabeza;
				break;
			case HumanBodyBones.LeftShoulder:
			case HumanBodyBones.RightShoulder:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.hombros;
				break;
			case HumanBodyBones.LeftUpperArm:
			case HumanBodyBones.RightUpperArm:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.brazos;
				break;
			case HumanBodyBones.LeftLowerArm:
			case HumanBodyBones.RightLowerArm:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.anteBrazos;
				break;
			case HumanBodyBones.LeftHand:
			case HumanBodyBones.RightHand:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.manos;
				break;
			case HumanBodyBones.LeftToes:
			case HumanBodyBones.RightToes:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.pies;
				break;
			case HumanBodyBones.LeftEye:
			case HumanBodyBones.RightEye:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.globosOculares;
				break;
			case HumanBodyBones.Jaw:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.mandibula;
				break;
			case HumanBodyBones.LeftThumbProximal:
			case HumanBodyBones.LeftThumbIntermediate:
			case HumanBodyBones.LeftThumbDistal:
			case HumanBodyBones.LeftIndexProximal:
			case HumanBodyBones.LeftIndexIntermediate:
			case HumanBodyBones.LeftIndexDistal:
			case HumanBodyBones.LeftMiddleProximal:
			case HumanBodyBones.LeftMiddleIntermediate:
			case HumanBodyBones.LeftMiddleDistal:
			case HumanBodyBones.LeftRingProximal:
			case HumanBodyBones.LeftRingIntermediate:
			case HumanBodyBones.LeftRingDistal:
			case HumanBodyBones.LeftLittleProximal:
			case HumanBodyBones.LeftLittleIntermediate:
			case HumanBodyBones.LeftLittleDistal:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.manos;
				break;
			case HumanBodyBones.RightThumbProximal:
			case HumanBodyBones.RightThumbIntermediate:
			case HumanBodyBones.RightThumbDistal:
			case HumanBodyBones.RightIndexProximal:
			case HumanBodyBones.RightIndexIntermediate:
			case HumanBodyBones.RightIndexDistal:
			case HumanBodyBones.RightMiddleProximal:
			case HumanBodyBones.RightMiddleIntermediate:
			case HumanBodyBones.RightMiddleDistal:
			case HumanBodyBones.RightRingProximal:
			case HumanBodyBones.RightRingIntermediate:
			case HumanBodyBones.RightRingDistal:
			case HumanBodyBones.RightLittleProximal:
			case HumanBodyBones.RightLittleIntermediate:
			case HumanBodyBones.RightLittleDistal:
				parteDelCuerpoHumano = ParteDelCuerpoHumano.manos;
				break;
			default:
				throw new ArgumentOutOfRangeException(humanBodyBones.ToString());
			case HumanBodyBones.UpperChest:
			case HumanBodyBones.LastBone:
				break;
			}
			if (parteDelCuerpoHumano.HasValue)
			{
				parteDelCuerpo = parteDelCuerpoHumano.Value;
				return true;
			}
			parteDelCuerpo = ParteDelCuerpoHumano.pecho;
			return false;
		}

		public static HumanBodyBones ParceToHumanBodyBones(this ParteDelCuerpoHumano parte, Side side)
		{
			if ((uint)(side - 1) > 1u)
			{
				throw new NotSupportedException(side.ToString());
			}
			switch (parte)
			{
			case ParteDelCuerpoHumano.pecho:
				return HumanBodyBones.Chest;
			case ParteDelCuerpoHumano.espalda:
				return HumanBodyBones.Chest;
			case ParteDelCuerpoHumano.abdomen:
				return HumanBodyBones.Spine;
			case ParteDelCuerpoHumano.cintura:
				return HumanBodyBones.Spine;
			case ParteDelCuerpoHumano.caderas:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.cabeza:
				return HumanBodyBones.Head;
			case ParteDelCuerpoHumano.cuello:
				return HumanBodyBones.Neck;
			case ParteDelCuerpoHumano.mandibula:
				return HumanBodyBones.Jaw;
			case ParteDelCuerpoHumano.labios:
				return HumanBodyBones.Jaw;
			case ParteDelCuerpoHumano.bocaInterno:
				return HumanBodyBones.Jaw;
			case ParteDelCuerpoHumano.nariz:
				return HumanBodyBones.Head;
			case ParteDelCuerpoHumano.mejillas:
				return HumanBodyBones.Head;
			case ParteDelCuerpoHumano.ojos:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftEye;
				}
				return HumanBodyBones.RightEye;
			case ParteDelCuerpoHumano.globosOculares:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftEye;
				}
				return HumanBodyBones.RightEye;
			case ParteDelCuerpoHumano.cejas:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftEye;
				}
				return HumanBodyBones.RightEye;
			case ParteDelCuerpoHumano.cienes:
				return HumanBodyBones.Head;
			case ParteDelCuerpoHumano.frente:
				return HumanBodyBones.Head;
			case ParteDelCuerpoHumano.hombros:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftShoulder;
				}
				return HumanBodyBones.RightShoulder;
			case ParteDelCuerpoHumano.axilas:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftShoulder;
				}
				return HumanBodyBones.RightShoulder;
			case ParteDelCuerpoHumano.brazos:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftUpperArm;
				}
				return HumanBodyBones.RightUpperArm;
			case ParteDelCuerpoHumano.anteBrazos:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftLowerArm;
				}
				return HumanBodyBones.RightLowerArm;
			case ParteDelCuerpoHumano.manos:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftHand;
				}
				return HumanBodyBones.RightHand;
			case ParteDelCuerpoHumano.senos:
				return HumanBodyBones.Chest;
			case ParteDelCuerpoHumano.pezones:
				return HumanBodyBones.Chest;
			case ParteDelCuerpoHumano.coxis:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.vientre:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.nalgas:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.vientreBajo:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.labiosVaginales:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.clitoris:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.perineo:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.ano:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.vag:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.hombligo:
				return HumanBodyBones.Spine;
			case ParteDelCuerpoHumano.piernas:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftUpperLeg;
				}
				return HumanBodyBones.RightUpperLeg;
			case ParteDelCuerpoHumano.rodillas:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftLowerLeg;
				}
				return HumanBodyBones.RightLowerLeg;
			case ParteDelCuerpoHumano.canillas:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftLowerLeg;
				}
				return HumanBodyBones.RightLowerLeg;
			case ParteDelCuerpoHumano.pies:
				if (side != Side.R)
				{
					return HumanBodyBones.LeftFoot;
				}
				return HumanBodyBones.RightFoot;
			case ParteDelCuerpoHumano.lengua:
				return HumanBodyBones.Jaw;
			case ParteDelCuerpoHumano.orejas:
				return HumanBodyBones.Head;
			case ParteDelCuerpoHumano.pene:
				return HumanBodyBones.Hips;
			case ParteDelCuerpoHumano.testiculos:
				return HumanBodyBones.Hips;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		[Obsolete("usar no invertida", true)]
		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadFixedVisual(this IReadOnlyCollection<int> set)
		{
			if (set.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (set.Contains(32))
			{
				return ParteDelCuerpoHumano.vag;
			}
			if (set.Contains(28))
			{
				return ParteDelCuerpoHumano.labiosVaginales;
			}
			if (set.Contains(31))
			{
				return ParteDelCuerpoHumano.ano;
			}
			if (set.Contains(29))
			{
				return ParteDelCuerpoHumano.clitoris;
			}
			if (set.Contains(30))
			{
				return ParteDelCuerpoHumano.perineo;
			}
			if (set.Contains(27))
			{
				return ParteDelCuerpoHumano.vientreBajo;
			}
			if (set.Contains(41))
			{
				return ParteDelCuerpoHumano.testiculos;
			}
			if (set.Contains(40))
			{
				return ParteDelCuerpoHumano.pene;
			}
			if (set.Contains(23))
			{
				return ParteDelCuerpoHumano.pezones;
			}
			if (set.Contains(22))
			{
				return ParteDelCuerpoHumano.senos;
			}
			if (set.Contains(26))
			{
				return ParteDelCuerpoHumano.nalgas;
			}
			if (set.Contains(25))
			{
				return ParteDelCuerpoHumano.vientre;
			}
			if (set.Contains(12))
			{
				return ParteDelCuerpoHumano.ojos;
			}
			if (set.Contains(9))
			{
				return ParteDelCuerpoHumano.bocaInterno;
			}
			if (set.Contains(8))
			{
				return ParteDelCuerpoHumano.labios;
			}
			if (set.Contains(24))
			{
				return ParteDelCuerpoHumano.coxis;
			}
			if (set.Contains(6))
			{
				return ParteDelCuerpoHumano.cuello;
			}
			if (set.Contains(18))
			{
				return ParteDelCuerpoHumano.axilas;
			}
			if (set.Contains(33))
			{
				return ParteDelCuerpoHumano.hombligo;
			}
			if (set.Contains(34))
			{
				return ParteDelCuerpoHumano.piernas;
			}
			return (ParteDelCuerpoHumano)set.First();
		}

		[Obsolete("usar no invertida", true)]
		public static ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadFixedTactil(this IReadOnlyCollection<int> set)
		{
			if (set.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (set.Contains(31))
			{
				return ParteDelCuerpoHumano.ano;
			}
			if (set.Contains(29))
			{
				return ParteDelCuerpoHumano.clitoris;
			}
			if (set.Contains(32))
			{
				return ParteDelCuerpoHumano.vag;
			}
			if (set.Contains(28))
			{
				return ParteDelCuerpoHumano.labiosVaginales;
			}
			if (set.Contains(30))
			{
				return ParteDelCuerpoHumano.perineo;
			}
			if (set.Contains(27))
			{
				return ParteDelCuerpoHumano.vientreBajo;
			}
			if (set.Contains(41))
			{
				return ParteDelCuerpoHumano.testiculos;
			}
			if (set.Contains(40))
			{
				return ParteDelCuerpoHumano.pene;
			}
			if (set.Contains(23))
			{
				return ParteDelCuerpoHumano.pezones;
			}
			if (set.Contains(22))
			{
				return ParteDelCuerpoHumano.senos;
			}
			if (set.Contains(26))
			{
				return ParteDelCuerpoHumano.nalgas;
			}
			if (set.Contains(25))
			{
				return ParteDelCuerpoHumano.vientre;
			}
			if (set.Contains(12))
			{
				return ParteDelCuerpoHumano.ojos;
			}
			if (set.Contains(9))
			{
				return ParteDelCuerpoHumano.bocaInterno;
			}
			if (set.Contains(8))
			{
				return ParteDelCuerpoHumano.labios;
			}
			if (set.Contains(24))
			{
				return ParteDelCuerpoHumano.coxis;
			}
			if (set.Contains(6))
			{
				return ParteDelCuerpoHumano.cuello;
			}
			if (set.Contains(18))
			{
				return ParteDelCuerpoHumano.axilas;
			}
			if (set.Contains(33))
			{
				return ParteDelCuerpoHumano.hombligo;
			}
			if (set.Contains(34))
			{
				return ParteDelCuerpoHumano.piernas;
			}
			return (ParteDelCuerpoHumano)set.First();
		}

		[Obsolete("usar no invertida", true)]
		public static int PrioridadInvertidaCoital(this ParteDelCuerpoHumano parte)
		{
			return parte switch
			{
				ParteDelCuerpoHumano.ano => 0, 
				ParteDelCuerpoHumano.vag => 1, 
				ParteDelCuerpoHumano.bocaInterno => 2, 
				_ => int.MaxValue, 
			};
		}

		[Obsolete("usar no invertida", true)]
		public static int PrioridadInvertidaTactil(this ParteDelCuerpoHumano parte)
		{
			return parte switch
			{
				ParteDelCuerpoHumano.ano => 0, 
				ParteDelCuerpoHumano.clitoris => 1, 
				ParteDelCuerpoHumano.vag => 2, 
				ParteDelCuerpoHumano.labiosVaginales => 3, 
				ParteDelCuerpoHumano.perineo => 4, 
				ParteDelCuerpoHumano.vientreBajo => 5, 
				ParteDelCuerpoHumano.testiculos => 6, 
				ParteDelCuerpoHumano.pene => 7, 
				ParteDelCuerpoHumano.pezones => 8, 
				ParteDelCuerpoHumano.senos => 9, 
				ParteDelCuerpoHumano.nalgas => 10, 
				ParteDelCuerpoHumano.vientre => 11, 
				ParteDelCuerpoHumano.ojos => 12, 
				ParteDelCuerpoHumano.bocaInterno => 13, 
				ParteDelCuerpoHumano.labios => 14, 
				ParteDelCuerpoHumano.coxis => 15, 
				ParteDelCuerpoHumano.cuello => 16, 
				ParteDelCuerpoHumano.axilas => 17, 
				ParteDelCuerpoHumano.hombligo => 18, 
				ParteDelCuerpoHumano.piernas => 19, 
				_ => int.MaxValue, 
			};
		}

		[Obsolete("usar no invertida", true)]
		public static int PrioridadInvertidaVisual(this ParteDelCuerpoHumano parte)
		{
			return parte switch
			{
				ParteDelCuerpoHumano.vag => 0, 
				ParteDelCuerpoHumano.labiosVaginales => 1, 
				ParteDelCuerpoHumano.ano => 2, 
				ParteDelCuerpoHumano.clitoris => 3, 
				ParteDelCuerpoHumano.perineo => 4, 
				ParteDelCuerpoHumano.vientreBajo => 5, 
				ParteDelCuerpoHumano.testiculos => 6, 
				ParteDelCuerpoHumano.pene => 7, 
				ParteDelCuerpoHumano.pezones => 8, 
				ParteDelCuerpoHumano.senos => 9, 
				ParteDelCuerpoHumano.nalgas => 10, 
				ParteDelCuerpoHumano.vientre => 11, 
				ParteDelCuerpoHumano.ojos => 12, 
				ParteDelCuerpoHumano.bocaInterno => 13, 
				ParteDelCuerpoHumano.labios => 14, 
				ParteDelCuerpoHumano.coxis => 15, 
				ParteDelCuerpoHumano.cuello => 16, 
				ParteDelCuerpoHumano.axilas => 17, 
				ParteDelCuerpoHumano.hombligo => 18, 
				ParteDelCuerpoHumano.piernas => 19, 
				_ => int.MaxValue, 
			};
		}
	}
}
