using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica.NPCs
{
	public interface ISujetosNpcMemoriaDePiscina<TSujetoNpc> where TSujetoNpc : ISujetoNpc
	{
		int Count { get; }

		void Init();

		bool Contiene(string npcID);

		void LeerSujetoIDsEnMemoria(IList<string> resultado);

		TSujetoNpc LeerSujetoEnMemoria(Guid ID);

		TSujetoNpc LeerSujetoEnMemoria(string ID);

		List<TSujetoNpc> LeerSujetosEnMemoria(int maxCount = int.MaxValue);

		void LeerSujetosEnMemoria(IList<TSujetoNpc> resultado, int maxCount = int.MaxValue);

		bool EscribirAMemoria();

		void BorrarMemoria(bool borrarSujetos);

		void QuitarDeMemoriaDePiscina(string ID);

		void QuitarDeMemoriaDePiscina(IReadOnlyList<TSujetoNpc> sujetos);

		void PonerEnMemoriaDePiscina(TSujetoNpc sujeto);

		void AddNivel(int adding);

		int GetNivel(int defaultValue);
	}
}
