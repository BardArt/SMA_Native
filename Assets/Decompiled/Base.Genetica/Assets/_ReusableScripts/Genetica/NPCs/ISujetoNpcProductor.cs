using Assets.Base.Plugins.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.NPCs
{
	public interface ISujetoNpcProductor<TSujetoNpc> where TSujetoNpc : ISujetoNpc
	{
		void Init();

		TSujetoNpc ProducirSujetoNpc(bool dummy);

		TSujetoNpc ProducirSujetoNpc(TipoDeRandomizadoParaSujeto tipoDeRandomizadoApariencia, TipoDeRandomizadoParaSujeto tipoDeRandomizadoPersonalidad, bool dummy);

		void DestriurSujetoNpc(Object posibleSujeto);

		TSujetoNpc DeepInstantiate(TSujetoNpc original);
	}
}
