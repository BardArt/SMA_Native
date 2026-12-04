using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets
{
	public static class ParteQuePuedeEstimularHelper
	{
		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenComunicar;

		public static readonly IReadOnlyCollection<int> puedenComunicarSet;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenManipular;

		public static readonly IReadOnlyCollection<int> puedenManipularSet;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenQueHacenHumping;

		public static readonly IReadOnlyCollection<int> puedenQueHacenHumpingSet;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> partesQPuedenEstimularPorPrioridadDESC;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> partesQPuedenPenetrarPorPrioridadDESC;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenVer;

		public static readonly IReadOnlyCollection<int> puedenVerSet;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenDesvestir;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenTocar;

		public static readonly IReadOnlyCollection<int> puedenTocarSet;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenTocarSexualmente;

		public static readonly IReadOnlyCollection<int> puedenTocarSexualmenteSet;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenGolpear;

		public static readonly IReadOnlyCollection<int> puedenGolpearSet;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenPenetrar;

		public static readonly IReadOnlyCollection<int> puedenPenetrarSet;

		public static readonly IReadOnlyList<ParteQuePuedeEstimular> puedenPenetrarConfiable;

		public static readonly IReadOnlyCollection<int> puedenPenetrarConfiableSet;

		static ParteQuePuedeEstimularHelper()
		{
			List<ParteQuePuedeEstimular> list = new List<ParteQuePuedeEstimular>(typeof(ParteQuePuedeEstimular).GetEnumValoresObject().Cast<ParteQuePuedeEstimular>());
			list.Sort((ParteQuePuedeEstimular a, ParteQuePuedeEstimular b) => b.Prioridad().CompareTo(a.Prioridad()));
			list.Remove(ParteQuePuedeEstimular.None);
			partesQPuedenEstimularPorPrioridadDESC = list.ToArray();
			partesQPuedenPenetrarPorPrioridadDESC = new List<ParteQuePuedeEstimular>
			{
				ParteQuePuedeEstimular.pene,
				ParteQuePuedeEstimular.propSexToy,
				ParteQuePuedeEstimular.lengua,
				ParteQuePuedeEstimular.dedo
			}.ToArray();
			List<ParteQuePuedeEstimular> source = new List<ParteQuePuedeEstimular>
			{
				ParteQuePuedeEstimular.ojos,
				ParteQuePuedeEstimular.propSexToy
			};
			puedenVer = source;
			puedenVerSet = new HashSet<int>(source.Select((ParteQuePuedeEstimular p) => (int)p));
			List<ParteQuePuedeEstimular> source2 = new List<ParteQuePuedeEstimular>
			{
				ParteQuePuedeEstimular.torzo,
				ParteQuePuedeEstimular.piernas,
				ParteQuePuedeEstimular.manos,
				ParteQuePuedeEstimular.dedo,
				ParteQuePuedeEstimular.propSexToy,
				ParteQuePuedeEstimular.pene
			};
			puedenGolpear = source2;
			puedenGolpearSet = new HashSet<int>(source2.Select((ParteQuePuedeEstimular p) => (int)p));
			List<ParteQuePuedeEstimular> source3 = new List<ParteQuePuedeEstimular>
			{
				ParteQuePuedeEstimular.torzo,
				ParteQuePuedeEstimular.piernas,
				ParteQuePuedeEstimular.manos,
				ParteQuePuedeEstimular.dedo,
				ParteQuePuedeEstimular.boca,
				ParteQuePuedeEstimular.lengua,
				ParteQuePuedeEstimular.propSexToy,
				ParteQuePuedeEstimular.pene,
				ParteQuePuedeEstimular.semen
			};
			puedenTocar = source3;
			puedenTocarSet = new HashSet<int>(source3.Select((ParteQuePuedeEstimular p) => (int)p));
			List<ParteQuePuedeEstimular> source4 = new List<ParteQuePuedeEstimular>
			{
				ParteQuePuedeEstimular.manos,
				ParteQuePuedeEstimular.dedo,
				ParteQuePuedeEstimular.boca,
				ParteQuePuedeEstimular.lengua,
				ParteQuePuedeEstimular.propSexToy,
				ParteQuePuedeEstimular.pene,
				ParteQuePuedeEstimular.semen
			};
			puedenTocarSexualmente = source4;
			puedenTocarSexualmenteSet = new HashSet<int>(source4.Select((ParteQuePuedeEstimular p) => (int)p));
			puedenDesvestir = new List<ParteQuePuedeEstimular>
			{
				ParteQuePuedeEstimular.boca,
				ParteQuePuedeEstimular.manos
			};
			List<ParteQuePuedeEstimular> source5 = new List<ParteQuePuedeEstimular>
			{
				ParteQuePuedeEstimular.dedo,
				ParteQuePuedeEstimular.lengua,
				ParteQuePuedeEstimular.pene,
				ParteQuePuedeEstimular.propSexToy
			};
			puedenPenetrar = source5;
			puedenPenetrarSet = new HashSet<int>(source5.Select((ParteQuePuedeEstimular p) => (int)p));
			List<ParteQuePuedeEstimular> source6 = new List<ParteQuePuedeEstimular> { ParteQuePuedeEstimular.dedo };
			puedenPenetrarConfiable = source6;
			puedenPenetrarConfiableSet = new HashSet<int>(source6.Select((ParteQuePuedeEstimular p) => (int)p));
			List<ParteQuePuedeEstimular> source7 = new List<ParteQuePuedeEstimular>
			{
				ParteQuePuedeEstimular.torzo,
				ParteQuePuedeEstimular.piernas
			};
			puedenQueHacenHumping = source7;
			puedenQueHacenHumpingSet = new HashSet<int>(source7.Select((ParteQuePuedeEstimular p) => (int)p));
			List<ParteQuePuedeEstimular> source8 = new List<ParteQuePuedeEstimular> { ParteQuePuedeEstimular.manos };
			puedenManipular = source8;
			puedenManipularSet = new HashSet<int>(source8.Select((ParteQuePuedeEstimular p) => (int)p));
			List<ParteQuePuedeEstimular> source9 = new List<ParteQuePuedeEstimular> { ParteQuePuedeEstimular.boca };
			puedenComunicar = source9;
			puedenComunicarSet = new HashSet<int>(source9.Select((ParteQuePuedeEstimular p) => (int)p));
		}

		public static ParteDelCuerpoHumano Switch(this ParteQuePuedeEstimular parteEstimulante)
		{
			switch (parteEstimulante)
			{
			case ParteQuePuedeEstimular.noEspecificada:
			case ParteQuePuedeEstimular.torzo:
				return ParteDelCuerpoHumano.pecho;
			case ParteQuePuedeEstimular.piernas:
				return ParteDelCuerpoHumano.piernas;
			case ParteQuePuedeEstimular.manos:
			case ParteQuePuedeEstimular.propSexToy:
			case ParteQuePuedeEstimular.dedo:
				return ParteDelCuerpoHumano.manos;
			case ParteQuePuedeEstimular.pene:
			case ParteQuePuedeEstimular.semen:
				return ParteDelCuerpoHumano.pene;
			case ParteQuePuedeEstimular.lengua:
				return ParteDelCuerpoHumano.lengua;
			case ParteQuePuedeEstimular.boca:
				return ParteDelCuerpoHumano.labios;
			case ParteQuePuedeEstimular.ojos:
				return ParteDelCuerpoHumano.ojos;
			default:
				throw new ArgumentOutOfRangeException(parteEstimulante.ToString());
			}
		}

		public static ParteQuePuedeEstimular ParteQuePuedeEstimularDeTransform(this ICharacter character, Transform obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj", "obj null reference.");
			}
			if (!character.ObjetoMePertenece(obj))
			{
				return ParteQuePuedeEstimular.None;
			}
			if (character.trasnformParaComunicarse != null && obj.IsChildOf(character.trasnformParaComunicarse))
			{
				return ParteQuePuedeEstimular.boca;
			}
			if (character.ObjetoEsMiPene(obj))
			{
				return ParteQuePuedeEstimular.pene;
			}
			if (character.ObjetoEsMiDedo(obj))
			{
				return ParteQuePuedeEstimular.dedo;
			}
			if (character.ObjetoEsMiMano(obj) || character.ObjetoEsMiAnteBrazo(obj))
			{
				return ParteQuePuedeEstimular.manos;
			}
			if (character.ObjetoEsMiTorzo(obj))
			{
				return ParteQuePuedeEstimular.torzo;
			}
			if (character.ObjetoEsMiPierna(obj))
			{
				return ParteQuePuedeEstimular.piernas;
			}
			if (character.ObjetoEsProp(obj))
			{
				return ParteQuePuedeEstimular.propSexToy;
			}
			if (Application.isEditor || Debug.isDebugBuild)
			{
				Debug.LogWarning("Objecto: " + obj.name + ", no es especifico", (Component)character);
			}
			return ParteQuePuedeEstimular.noEspecificada;
		}

		public static bool EsManipuladorParte(this ParteQuePuedeEstimular parte)
		{
			return puedenManipularSet.Contains((int)parte);
		}

		public static bool EsConmunicadorParte(this ParteQuePuedeEstimular parte)
		{
			return puedenComunicarSet.Contains((int)parte);
		}

		public static bool PuedeGolpear(this ParteQuePuedeEstimular parte)
		{
			return puedenGolpearSet.Contains((int)parte);
		}

		public static bool EsHumpingParte(this ParteQuePuedeEstimular parte)
		{
			return puedenQueHacenHumpingSet.Contains((int)parte);
		}

		public static bool EsPenetrador(this ParteQuePuedeEstimular parte)
		{
			return puedenPenetrarSet.Contains((int)parte);
		}

		public static bool PuedePenetrar(this ParteQuePuedeEstimular parte)
		{
			return puedenPenetrarSet.Contains((int)parte);
		}

		public static bool PuedeTocar(this ParteQuePuedeEstimular parte)
		{
			return puedenTocarSet.Contains((int)parte);
		}

		public static bool PuedeVer(this ParteQuePuedeEstimular parte)
		{
			return puedenVerSet.Contains((int)parte);
		}

		public static bool EsPenetradorConfiable(this ParteQuePuedeEstimular parte)
		{
			return puedenPenetrarConfiableSet.Contains((int)parte);
		}

		public static bool EsPrivada(this ParteQuePuedeEstimular parte)
		{
			switch (parte)
			{
			case ParteQuePuedeEstimular.pene:
			case ParteQuePuedeEstimular.propSexToy:
			case ParteQuePuedeEstimular.lengua:
			case ParteQuePuedeEstimular.semen:
				return true;
			case ParteQuePuedeEstimular.None:
			case ParteQuePuedeEstimular.noEspecificada:
			case ParteQuePuedeEstimular.piernas:
			case ParteQuePuedeEstimular.manos:
			case ParteQuePuedeEstimular.torzo:
			case ParteQuePuedeEstimular.boca:
			case ParteQuePuedeEstimular.ojos:
			case ParteQuePuedeEstimular.dedo:
				return false;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static bool PuedeSerPenetradoInvertido(this ParteQuePuedeEstimular p)
		{
			if (p == ParteQuePuedeEstimular.noEspecificada || p == ParteQuePuedeEstimular.propSexToy || p == ParteQuePuedeEstimular.boca)
			{
				return true;
			}
			return false;
		}

		public static double PrioridadManipulativa(this ParteQuePuedeEstimular p)
		{
			return p switch
			{
				ParteQuePuedeEstimular.None => 0.0, 
				ParteQuePuedeEstimular.noEspecificada => 1.0, 
				ParteQuePuedeEstimular.ojos => 2.0, 
				ParteQuePuedeEstimular.boca => 4.0, 
				ParteQuePuedeEstimular.lengua => 8.0, 
				ParteQuePuedeEstimular.torzo => 12.0, 
				ParteQuePuedeEstimular.piernas => 16.0, 
				ParteQuePuedeEstimular.manos => 50.0, 
				ParteQuePuedeEstimular.dedo => 55.0, 
				ParteQuePuedeEstimular.pene => 60.0, 
				ParteQuePuedeEstimular.propSexToy => 65.0, 
				ParteQuePuedeEstimular.semen => 100.0, 
				_ => throw new ArgumentOutOfRangeException(p.ToString()), 
			};
		}

		public static double Prioridad(this ParteQuePuedeEstimular p)
		{
			return p switch
			{
				ParteQuePuedeEstimular.None => 0.0, 
				ParteQuePuedeEstimular.noEspecificada => 1.0, 
				ParteQuePuedeEstimular.ojos => 2.0, 
				ParteQuePuedeEstimular.piernas => 4.0, 
				ParteQuePuedeEstimular.torzo => 8.0, 
				ParteQuePuedeEstimular.manos => 25.0, 
				ParteQuePuedeEstimular.propSexToy => 30.0, 
				ParteQuePuedeEstimular.dedo => 35.0, 
				ParteQuePuedeEstimular.boca => 40.0, 
				ParteQuePuedeEstimular.lengua => 45.0, 
				ParteQuePuedeEstimular.pene => 50.0, 
				ParteQuePuedeEstimular.semen => 100.0, 
				_ => throw new ArgumentOutOfRangeException(p.ToString()), 
			};
		}
	}
}
