using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica
{
	public interface IPiscinaManagerDeSujetos<TSujeto> : IPiscinaManager, IPiscinaManagerBase where TSujeto : ISujeto
	{
		ISujetoProductor<TSujeto> productor { get; }

		ISujetosMemoria<TSujeto> memoriaDeSujetos { get; }

		ISujetosMemoriaDePiscina<TSujeto> memoriaDePiscina { get; }

		void LoadSujetosPrincipalesDeGrupos(IList<TSujeto> resultado);

		[Obsolete("No es una piscina de sujetos identificables, asi que no debe implementar Guid")]
		TSujeto ObtenerAleatorioIgnorando(HashSet<Guid> ignorando);

		TSujeto ObtenerAleatorio();

		TSujeto Obtener(int index);
	}
}
