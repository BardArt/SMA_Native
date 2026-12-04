using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica.NPCs
{
	public interface ISujetosNpcMemoria<TSujetoNpc> where TSujetoNpc : ISujetoNpc
	{
		void Init();

		bool Contiene(string npcID);

		bool EsValido(string npcID);

		string LeerData(string npcID, string key);

		TSujetoNpc LeerSujetoNpcEnMemoria(string npcID);

		bool EscribirSujetoEnMemoria(string npcID, TSujetoNpc sujeto);

		void BorrarSujetoDeLaMemoria(string npcID, bool forzar);

		bool Escribir_DATA_DeNpcAMemoria(string npcID, TSujetoNpc sujeto);

		void ObtenerTODOS_NPCs_IDs(List<string> idsResultado);
	}
}
