using System;

namespace Assets._ReusableScripts.Genetica
{
	public interface ISujetoCalificable
	{
		string name { get; }

		[Obsolete("", true)]
		bool calificado { get; set; }

		bool rated { get; set; }

		bool interviewed { get; set; }
	}
}
