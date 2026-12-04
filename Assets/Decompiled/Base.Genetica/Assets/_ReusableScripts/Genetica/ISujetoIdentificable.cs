using System;

namespace Assets._ReusableScripts.Genetica
{
	public interface ISujetoIdentificable : ISujeto
	{
		Guid sujetoID { get; set; }
	}
}
