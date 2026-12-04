using System;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica
{
	public interface ISujetoProductor<TSujeto> where TSujeto : ISujeto
	{
		void Init();

		TSujeto ProducirSujeto(bool dummy);

		TSujeto ProducirSujeto(TipoDeRandomizadoParaSujeto tipoDeRandomizado, bool dummy);

		[Obsolete("", true)]
		void ProducirGenes(Dictionary<object, GeneItem> resultado);

		void DestriurSujeto(UnityEngine.Object posibleSujeto);

		TSujeto DeepInstantiate(TSujeto original);
	}
}
