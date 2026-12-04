using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica
{
	public interface ISujetosMemoriaDePiscina<TSujeto> where TSujeto : ISujeto
	{
		void Init();

		List<TSujeto> LeerSujetosEnMemoria();

		bool EscribirSujetosEnMemoria(IReadOnlyList<TSujeto> sujetos);

		void LeerSujetosIDsEnMemoria(List<string> resultadoSujetosIDs);

		bool EscribirSujetosIDsEnMemoria(IReadOnlyList<TSujeto> sujetos);

		void BorrarSujetosIDsEnMemoria();

		void BorrarSujetosEnMemoria();
	}
}
