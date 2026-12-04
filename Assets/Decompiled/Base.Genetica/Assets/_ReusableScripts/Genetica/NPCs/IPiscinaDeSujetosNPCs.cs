using System.Collections.Generic;

namespace Assets._ReusableScripts.Genetica.NPCs
{
	public interface IPiscinaDeSujetosNPCs<TSujetoNpc, TSujeto> : IPiscinaManager, IPiscinaManagerBase, IPiscinaManagerNivelable, IPiscinaManagerDeSujetosBase<TSujetoNpc> where TSujetoNpc : ISujetoNpc where TSujeto : ISujeto
	{
		IPiscinaManagerDeSujetos<TSujeto> aparienciaFisica { get; }

		IPiscinaManagerDeSujetos<TSujeto> personalidad { get; }

		ISujetoNpcProductor<TSujetoNpc> productor { get; }

		ISujetosNpcMemoria<TSujetoNpc> memoriaDeSujetos { get; }

		ISujetosNpcMemoriaDePiscina<TSujetoNpc> memoriaDePiscina { get; }

		TSujetoNpc ObtenerSujetoNoCalificado();

		void FlagSujetoComoCalificado(TSujetoNpc sujeto);

		ISujetoIdentificableNpc ObtenerSujetoAleatorioAgrupado();

		ISujetoIdentificableNpc ObtenerSujetoAleatorioAgrupadoNoCalificado();

		void LoadSujetosPrincipalesDeGruposPorApariencia(IList<ISujetoIdentificableNpc> resultado);

		void LoadSujetosPrincipalesDeGruposPorAparienciaNoCalificados(IList<ISujetoIdentificableNpc> resultado);
	}
}
