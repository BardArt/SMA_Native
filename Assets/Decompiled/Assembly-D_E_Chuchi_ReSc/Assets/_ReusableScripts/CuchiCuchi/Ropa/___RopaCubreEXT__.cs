using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public static class ___RopaCubreEXT__
	{
		private static HashSet<int> m_temp = new HashSet<int>();

		public static ParteDelCuerpoHumano ParceToParteDelCuerpoHumano(this RopaCubre cubre)
		{
			return cubre switch
			{
				RopaCubre.None => throw new NotSupportedException("verificar que RopaCubre no sea none antes de hacer el parce"), 
				RopaCubre.pectorales => ParteDelCuerpoHumano.senos, 
				RopaCubre.pezones => ParteDelCuerpoHumano.pezones, 
				RopaCubre.labiosVaginales => ParteDelCuerpoHumano.labiosVaginales, 
				RopaCubre.vaginaHole => ParteDelCuerpoHumano.vag, 
				RopaCubre.nalgas => ParteDelCuerpoHumano.nalgas, 
				RopaCubre.ano => ParteDelCuerpoHumano.ano, 
				RopaCubre.piernas => ParteDelCuerpoHumano.piernas, 
				RopaCubre.canillas => ParteDelCuerpoHumano.canillas, 
				RopaCubre.brazos => ParteDelCuerpoHumano.brazos, 
				RopaCubre.anteBrazos => ParteDelCuerpoHumano.anteBrazos, 
				RopaCubre.bocaHole => ParteDelCuerpoHumano.bocaInterno, 
				RopaCubre.pene => ParteDelCuerpoHumano.pene, 
				RopaCubre.testiculos => ParteDelCuerpoHumano.testiculos, 
				RopaCubre.pies => ParteDelCuerpoHumano.pies, 
				RopaCubre.manos => ParteDelCuerpoHumano.manos, 
				RopaCubre.vientreBajo => ParteDelCuerpoHumano.vientreBajo, 
				RopaCubre.labios => ParteDelCuerpoHumano.labios, 
				RopaCubre.ojos => ParteDelCuerpoHumano.ojos, 
				RopaCubre.hombros => ParteDelCuerpoHumano.hombros, 
				RopaCubre.belly => ParteDelCuerpoHumano.vientre, 
				RopaCubre.rostro => ParteDelCuerpoHumano.mejillas, 
				RopaCubre.torzo => ParteDelCuerpoHumano.pecho, 
				RopaCubre.cuello => ParteDelCuerpoHumano.cuello, 
				RopaCubre.espalda => ParteDelCuerpoHumano.espalda, 
				RopaCubre.cabeza => ParteDelCuerpoHumano.cabeza, 
				_ => throw new ArgumentOutOfRangeException(cubre.ToString()), 
			};
		}

		public static RopaCubre ListToFlags(this IList<RopaCubre> list)
		{
			RopaCubre ropaCubre = RopaCubre.None;
			for (int i = 0; i < list.Count; i++)
			{
				ropaCubre |= list[i];
			}
			return ropaCubre;
		}

		public static RopaCubre ListToFlagsReadOnly(this IReadOnlyList<RopaCubre> list)
		{
			RopaCubre ropaCubre = RopaCubre.None;
			for (int i = 0; i < list.Count; i++)
			{
				ropaCubre |= list[i];
			}
			return ropaCubre;
		}

		public static RopaCubre ListToFlags(this ICollection<int> list)
		{
			RopaCubre ropaCubre = RopaCubre.None;
			foreach (int item in list)
			{
				ropaCubre = (RopaCubre)((int)ropaCubre | item);
			}
			return ropaCubre;
		}

		public static void FlagsToList(this RopaCubre flags, ICollection<RopaCubre> result)
		{
			foreach (int item in typeof(RopaCubre).GetEnumValoresInt())
			{
				if (((int)flags).HasFlag(item))
				{
					result.Add((RopaCubre)item);
				}
			}
		}

		public static void FlagsToList(this RopaCubre flags, ICollection<ParteDelCuerpoHumano> result)
		{
			foreach (int item in typeof(RopaCubre).GetEnumValoresInt())
			{
				if (((int)flags).HasFlag(item))
				{
					result.Add(((RopaCubre)item).ParceToParteDelCuerpoHumano());
				}
			}
		}

		public static void FlagsToCollectionDeParteDelCuerpoHumano(this RopaCubre flags, ICollection<int> result)
		{
			foreach (int item in typeof(RopaCubre).GetEnumValoresInt())
			{
				if (((int)flags).HasFlag(item))
				{
					result.Add((int)((RopaCubre)item).ParceToParteDelCuerpoHumano());
				}
			}
		}

		public static RopaCubre ObtenerLaDeMenorPrioridad(this RopaCubre flags, Sexo sexo)
		{
			try
			{
				foreach (int item in typeof(RopaCubre).GetEnumValoresInt())
				{
					if (((int)flags).HasFlag(item))
					{
						m_temp.Add(item);
					}
				}
				return m_temp.ObtenerLaDeMenorPrioridad(sexo);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static RopaCubre FiltrarFlags(this RopaCubre flags, Sexo sexo)
		{
			return sexo switch
			{
				Sexo.masculino => flags & ~(RopaCubre.labiosVaginales | RopaCubre.vaginaHole), 
				Sexo.femenino => flags & ~(RopaCubre.pene | RopaCubre.testiculos), 
				_ => throw new ArgumentOutOfRangeException(sexo.ToString()), 
			};
		}

		public static RopaCubre ObtenerLaDeMayorPrioridad(this RopaCubre flags, Sexo sexo)
		{
			try
			{
				foreach (int item in typeof(RopaCubre).GetEnumValoresInt())
				{
					if (((int)flags).HasFlag(item))
					{
						m_temp.Add(item);
					}
				}
				return m_temp.ObtenerLaDeMayorPrioridad(sexo);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public static RopaCubre ObtenerLaDeMayorPrioridad(this ICollection<RopaCubre> list, Sexo sexo)
		{
			if (list.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (sexo == Sexo.femenino)
			{
				if (list.Contains(RopaCubre.vaginaHole))
				{
					return RopaCubre.vaginaHole;
				}
				if (list.Contains(RopaCubre.labiosVaginales))
				{
					return RopaCubre.labiosVaginales;
				}
			}
			if (list.Contains(RopaCubre.ano))
			{
				return RopaCubre.ano;
			}
			if (list.Contains(RopaCubre.vientreBajo))
			{
				return RopaCubre.vientreBajo;
			}
			if (sexo == Sexo.masculino)
			{
				if (list.Contains(RopaCubre.testiculos))
				{
					return RopaCubre.testiculos;
				}
				if (list.Contains(RopaCubre.pene))
				{
					return RopaCubre.pene;
				}
			}
			if (list.Contains(RopaCubre.pezones))
			{
				return RopaCubre.pezones;
			}
			if (list.Contains(RopaCubre.pectorales))
			{
				return RopaCubre.pectorales;
			}
			if (list.Contains(RopaCubre.nalgas))
			{
				return RopaCubre.nalgas;
			}
			if (list.Contains(RopaCubre.vientreBajo))
			{
				return RopaCubre.vientreBajo;
			}
			if (list.Contains(RopaCubre.bocaHole))
			{
				return RopaCubre.bocaHole;
			}
			if (list.Contains(RopaCubre.labios))
			{
				return RopaCubre.labios;
			}
			if (list.Contains(RopaCubre.cuello))
			{
				return RopaCubre.cuello;
			}
			if (list.Contains(RopaCubre.ojos))
			{
				return RopaCubre.ojos;
			}
			if (list.Contains(RopaCubre.rostro))
			{
				return RopaCubre.rostro;
			}
			if (list.Contains(RopaCubre.belly))
			{
				return RopaCubre.belly;
			}
			if (list.Contains(RopaCubre.piernas))
			{
				return RopaCubre.piernas;
			}
			if (list.Contains(RopaCubre.hombros))
			{
				return RopaCubre.hombros;
			}
			return list.First();
		}

		public static RopaCubre ObtenerLaDeMayorPrioridad(this ICollection<int> set, Sexo sexo)
		{
			if (set.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (sexo == Sexo.femenino)
			{
				if (set.Contains(8))
				{
					return RopaCubre.vaginaHole;
				}
				if (set.Contains(4))
				{
					return RopaCubre.labiosVaginales;
				}
			}
			if (set.Contains(32))
			{
				return RopaCubre.ano;
			}
			if (set.Contains(32768))
			{
				return RopaCubre.vientreBajo;
			}
			if (sexo == Sexo.masculino)
			{
				if (set.Contains(4096))
				{
					return RopaCubre.testiculos;
				}
				if (set.Contains(2048))
				{
					return RopaCubre.pene;
				}
			}
			if (set.Contains(2))
			{
				return RopaCubre.pezones;
			}
			if (set.Contains(1))
			{
				return RopaCubre.pectorales;
			}
			if (set.Contains(16))
			{
				return RopaCubre.nalgas;
			}
			if (set.Contains(32768))
			{
				return RopaCubre.vientreBajo;
			}
			if (set.Contains(1024))
			{
				return RopaCubre.bocaHole;
			}
			if (set.Contains(65536))
			{
				return RopaCubre.labios;
			}
			if (set.Contains(4194304))
			{
				return RopaCubre.cuello;
			}
			if (set.Contains(131072))
			{
				return RopaCubre.ojos;
			}
			if (set.Contains(1048576))
			{
				return RopaCubre.rostro;
			}
			if (set.Contains(524288))
			{
				return RopaCubre.belly;
			}
			if (set.Contains(64))
			{
				return RopaCubre.piernas;
			}
			if (set.Contains(262144))
			{
				return RopaCubre.hombros;
			}
			return (RopaCubre)set.First();
		}

		public static RopaCubre ObtenerLaDeMenorPrioridad(this ICollection<int> set, Sexo sexo)
		{
			if (set.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (set.Contains(131072))
			{
				return RopaCubre.ojos;
			}
			if (set.Contains(16777216))
			{
				return RopaCubre.cabeza;
			}
			if (set.Contains(1048576))
			{
				return RopaCubre.rostro;
			}
			if (set.Contains(2097152))
			{
				return RopaCubre.torzo;
			}
			if (set.Contains(8388608))
			{
				return RopaCubre.espalda;
			}
			if (set.Contains(65536))
			{
				return RopaCubre.labios;
			}
			if (set.Contains(1024))
			{
				return RopaCubre.bocaHole;
			}
			if (set.Contains(16384))
			{
				return RopaCubre.manos;
			}
			if (set.Contains(262144))
			{
				return RopaCubre.hombros;
			}
			if (set.Contains(512))
			{
				return RopaCubre.anteBrazos;
			}
			if (set.Contains(128))
			{
				return RopaCubre.canillas;
			}
			if (set.Contains(256))
			{
				return RopaCubre.brazos;
			}
			if (set.Contains(4194304))
			{
				return RopaCubre.cuello;
			}
			if (set.Contains(8192))
			{
				return RopaCubre.pies;
			}
			if (set.Contains(64))
			{
				return RopaCubre.piernas;
			}
			if (set.Contains(524288))
			{
				return RopaCubre.belly;
			}
			if (set.Contains(1))
			{
				return RopaCubre.pectorales;
			}
			if (set.Contains(16))
			{
				return RopaCubre.nalgas;
			}
			if (set.Contains(32768))
			{
				return RopaCubre.vientreBajo;
			}
			if (set.Contains(2))
			{
				return RopaCubre.pezones;
			}
			if (set.Contains(32))
			{
				return RopaCubre.ano;
			}
			if (sexo == Sexo.femenino)
			{
				if (set.Contains(4))
				{
					return RopaCubre.labiosVaginales;
				}
				if (set.Contains(8))
				{
					return RopaCubre.vaginaHole;
				}
			}
			if (sexo == Sexo.masculino)
			{
				if (set.Contains(2048))
				{
					return RopaCubre.pene;
				}
				if (set.Contains(4096))
				{
					return RopaCubre.testiculos;
				}
			}
			return (RopaCubre)set.First();
		}
	}
}
