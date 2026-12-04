using System;

[Serializable]
public struct SMAGenericTranslationKey : IEquatable<SMAGenericTranslationKey>
{
	public byte SubTipo;

	public byte EsAutoInter;

	public short Emocion;

	public byte EmocionPositiva;

	public int Estimulante;

	public sbyte Estimulada;

	public sbyte Direccion;

	public sbyte Intensidad;

	public sbyte Personalidad;

	public sbyte RestriccionDeEdad;

	public sbyte Sexo;

	public SMAGenericTranslationKey(int SubTipo, int EsAutoInter, int Emocion, int EmocionPositiva, int estimulante, int estimulada, int direccion, int intensidad, int personalidad, int RestriccionDeEdad, int Sexo)
	{
		this.SubTipo = (byte)SubTipo;
		this.EsAutoInter = (byte)EsAutoInter;
		this.Emocion = (short)Emocion;
		this.EmocionPositiva = (byte)EmocionPositiva;
		Estimulante = estimulante;
		Estimulada = (sbyte)estimulada;
		Direccion = (sbyte)direccion;
		Intensidad = (sbyte)intensidad;
		Personalidad = (sbyte)personalidad;
		this.RestriccionDeEdad = (sbyte)RestriccionDeEdad;
		this.Sexo = (sbyte)Sexo;
	}

	public bool Equals(SMAGenericTranslationKey other)
	{
		if (SubTipo == other.SubTipo && EsAutoInter == other.EsAutoInter && Emocion == other.Emocion && EmocionPositiva == other.EmocionPositiva && Estimulante == other.Estimulante && Estimulada == other.Estimulada && Direccion == other.Direccion && Intensidad == other.Intensidad && Personalidad == other.Personalidad && RestriccionDeEdad == other.RestriccionDeEdad)
		{
			return Sexo == other.Sexo;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is SMAGenericTranslationKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (SubTipo, EsAutoInter, Emocion, EmocionPositiva, Estimulante, Estimulada, Direccion, Intensidad, Personalidad, RestriccionDeEdad, Sexo).GetHashCode();
	}

	public static bool operator ==(SMAGenericTranslationKey left, SMAGenericTranslationKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(SMAGenericTranslationKey left, SMAGenericTranslationKey right)
	{
		return !left.Equals(right);
	}
}
