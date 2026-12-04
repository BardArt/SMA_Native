using System;
using UnityEngine;

public class EnumIDAttribute : PropertyAttribute
{
	public Type enumType;

	public Type enumTypeSegnudario;

	public static long Componer(int a, int b)
	{
		return ((long)a << 32) + b;
	}

	public static void Descomponer(long compuesto, out int a, out int b)
	{
		b = (int)compuesto;
		a = (int)(compuesto - b >> 32);
	}

	public static bool EsConpuestoDeA(long compuesto, int a)
	{
		int num = (int)compuesto;
		int num2 = (int)(compuesto - num >> 32);
		return a == num2;
	}

	public static bool EsConpuestoDeB(long compuesto, int b)
	{
		int num = (int)compuesto;
		return b == num;
	}

	public EnumIDAttribute(Type EnumType)
	{
		enumType = EnumType;
		if (EnumType == null)
		{
			throw new ArgumentNullException("EnumType", "EnumType null reference.");
		}
	}

	public EnumIDAttribute(Type EnumType, Type EnumTypeSegnudario)
		: this(EnumType)
	{
		enumTypeSegnudario = EnumTypeSegnudario;
		if (EnumTypeSegnudario == null)
		{
			throw new ArgumentNullException("EnumTypeSegnudario", "EnumTypeSegnudario null reference.");
		}
	}
}
