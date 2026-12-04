using System;

namespace Assets._ReusableScripts.Textos
{
	[Serializable]
	public class PalabraConSexo : Palabra
	{
		public Sexo sexo;

		public override T Copy<T>()
		{
			return (T)MemberwiseClone();
		}
	}
}
