using System;

[Serializable]
public struct IDCompuesto : IEquatable<IDCompuesto>
{
	public int ID1;

	public int ID2;

	public long ID => Componer(ID1, ID2);

	public IDCompuesto(int id1, int id2)
	{
		ID1 = id1;
		ID2 = id2;
	}

	public override int GetHashCode()
	{
		return ID.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (!(obj is IDCompuesto))
		{
			return false;
		}
		return Equals((IDCompuesto)obj);
	}

	public static long Componer(int a, int b)
	{
		return ((long)a << 32) + b;
	}

	public static void Descomponer(long compuesto, out int a, out int b)
	{
		b = (int)compuesto;
		a = (int)(compuesto - b >> 32);
	}

	public static bool operator ==(IDCompuesto left, IDCompuesto right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(IDCompuesto left, IDCompuesto right)
	{
		return !object.Equals(left, right);
	}

	public bool Equals(IDCompuesto other)
	{
		return other.ID == ID;
	}
}
