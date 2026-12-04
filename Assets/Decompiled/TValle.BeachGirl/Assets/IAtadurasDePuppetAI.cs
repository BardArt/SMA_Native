using System;

namespace Assets
{
	public interface IAtadurasDePuppetAI
	{
		void Forzar(TipoDeAtaduraDePuppet tipo, float weigth);

		void DejarDeForzar(TipoDeAtaduraDePuppet tipo);

		void Ignorar(TipoDeAtaduraDePuppet tipo);

		void DejarDeIgnorar(TipoDeAtaduraDePuppet tipo);

		[Obsolete("hace conflicto con interacciones segundarias", true)]
		void Forzar(TipoDeMuscleAlQueSePuedeAtar from, TipoDeMuscleAlQueSePuedeAtar to);

		[Obsolete("hace conflicto con interacciones segundarias", true)]
		void DejarDeForzar(TipoDeMuscleAlQueSePuedeAtar tipo);
	}
}
