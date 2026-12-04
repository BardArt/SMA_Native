using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Genetica.NPCs;

namespace Assets._ReusableScripts.Genetica
{
	public interface IPiscinaManagerDeSujetosBase<TSujeto> : IPiscinaManagerBase where TSujeto : ISujetoNpc
	{
		void ObtenerTodosLosSujetos(IList<TSujeto> sujetosResultado);

		TSujeto ObtenerSujeto(Guid sujetoID);
	}
}
