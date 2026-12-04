using System;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos
{
	[Serializable]
	public sealed class ListaDeTipoDePalabraGenerica : SerializableEnumHashSetList<TipoDePalabraGenerica>
	{
		protected override TipoDePalabraGenerica ToEnum(int value)
		{
			return (TipoDePalabraGenerica)value;
		}

		protected override int ToInt(TipoDePalabraGenerica e)
		{
			return (int)e;
		}
	}
}
