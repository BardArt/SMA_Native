using System;
using Assets.Base.Genetica.Runtime.NPCs;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.NPCs.Handlers
{
	public class ProductorDeSujetosNpcFemeninaIndependiente : CustomMonobehaviour, ISujetoNpcProductor<ISujetoIdentificableNpc>
	{
		public SujetoIdentificableNpcAlteradoresFemeninos defaultNPC;

		private ISujetoNpcProductorDefaultOverrider m_DefaultOverrider;

		private System.Random m_randomGen;

		private IPiscinaManagerDeSujetosBase<ISujetoIdentificableNpc> m_piscina;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_randomGen = new System.Random(Guid.NewGuid().GetHashCode());
		}

		public void Init()
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			m_piscina = GetComponent<IPiscinaManagerDeSujetosBase<ISujetoIdentificableNpc>>();
			if (m_piscina == null)
			{
				throw new ArgumentNullException("m_piscina", "m_piscina null reference.");
			}
			if (defaultNPC == null)
			{
				throw new ArgumentNullException("@defaultNPC", "@defaultNPC null reference.");
			}
			m_DefaultOverrider = GetComponent<ISujetoNpcProductorDefaultOverrider>();
		}

		public ISujetoIdentificableNpc ProducirSujetoNpc(bool dummy)
		{
			return ProductorDeSujetosNpcFemenina.ProducirSujetoNpcConOverride(defaultNPC, m_DefaultOverrider, m_randomGen, m_piscina.ID, dummy, this);
		}

		public ISujetoIdentificableNpc ProducirSujetoNpc(TipoDeRandomizadoParaSujeto tipoDeRandomizadoApariencia, TipoDeRandomizadoParaSujeto tipoDeRandomizadoPersonalidad, bool dummy)
		{
			return ProductorDeSujetosNpcFemenina.ProducirSujetoNpcConOverride(tipoDeRandomizadoApariencia, tipoDeRandomizadoPersonalidad, defaultNPC, m_DefaultOverrider, m_randomGen, m_piscina.ID, dummy, this);
		}

		[Obsolete("", true)]
		public ISujetoIdentificable ProducirSujetoApariencia(bool dummy)
		{
			throw new NotImplementedException();
		}

		[Obsolete("", true)]
		public ISujetoIdentificable ProducirSujetoPersonalidad(bool dummy)
		{
			throw new NotImplementedException();
		}

		ISujetoIdentificableNpc ISujetoNpcProductor<ISujetoIdentificableNpc>.DeepInstantiate(ISujetoIdentificableNpc original)
		{
			return ProductorDeSujetosNpcFemenina.DeepInstantiate(original);
		}

		public void DestriurSujetoNpc(UnityEngine.Object posibleSujeto)
		{
			if (!(posibleSujeto == null) && !TValleEditorTools.IsPersistent(posibleSujeto) && posibleSujeto is ISujetoIdentificableNpc sujetoIdentificableNpc)
			{
				sujetoIdentificableNpc.Destruir();
			}
		}
	}
}
