using System;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos.LipSync
{
	[Serializable]
	public struct CasillaDeCharacters
	{
		[ReadOnlyUI]
		public TipoDeCharacter tipo;

		[ReadOnlyUI]
		public char @char;

		[ReadOnlyUI]
		public int largo;

		[NonSerialized]
		public char? upper;

		[NonSerialized]
		public char? lower;

		public bool esLetra => upper.HasValue;

		public CasillaDeCharacters(TipoDeCharacter tipo, char @char)
		{
			this.@char = @char;
			this.tipo = tipo;
			if ((uint)(tipo - 5) <= 1u)
			{
				upper = char.ToUpperInvariant(@char);
				lower = char.ToLowerInvariant(@char);
			}
			else
			{
				upper = null;
				lower = null;
			}
			largo = 1;
		}

		public override string ToString()
		{
			return @char.ToString();
		}
	}
}
