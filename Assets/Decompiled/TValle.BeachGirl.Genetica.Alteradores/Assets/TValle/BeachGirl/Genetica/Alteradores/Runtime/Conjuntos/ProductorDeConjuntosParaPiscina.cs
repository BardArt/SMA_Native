using System.Collections.Generic;
using Assets.Base.Genetica.Runtime.NPCs.Abstracts.Interfaces;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos
{
	public class ProductorDeConjuntosParaPiscina : AplicableCustomMonobehaviour, IProductorDeConjuntos
	{
		public IReadOnlyDictionary<string, IReadOnlyCollection<object>> conjuntosParaApariencia
		{
			get
			{
				if (!ConjuntosDeAparienciaFisica.integridadChecked)
				{
					ConjuntosDeAparienciaFisica.CheckIntegridad();
				}
				return ConjuntosDeAparienciaFisica.conjuntos;
			}
		}

		public IReadOnlyDictionary<string, IReadOnlyCollection<object>> conjuntosParaPersonalidad
		{
			get
			{
				if (!ConjuntosDePersonalidad.integridadChecked)
				{
					ConjuntosDePersonalidad.CheckIntegridad();
				}
				return ConjuntosDePersonalidad.conjuntos;
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Check Integridad"
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			ConjuntosDeAparienciaFisica.CheckIntegridad();
			ConjuntosDePersonalidad.CheckIntegridad();
		}
	}
}
