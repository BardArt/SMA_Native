using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.Masculinos
{
	public class AlteracionesDependientesDeMaleDeMeshGeneral : HolderDeAlteradores<AlteradorGenericoConInicial>
	{
		private ControlladorDeMaleHeight m_ControlladorDeMaleHeight;

		private AlteradorGenericoConInicial m_alteradorDeEscala;

		private IMaleCharAtributos m_IMaleCharAtributos;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate3;

		public float alteradorDeEscalaValor
		{
			get
			{
				return m_alteradorDeEscala.valor;
			}
			set
			{
				m_alteradorDeEscala.valor = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControlladorDeMaleHeight = this.GetComponentEnRoot<ControlladorDeMaleHeight>();
			if (m_ControlladorDeMaleHeight == null)
			{
				throw new ArgumentNullException("m_ControlladorDeMaleHeight", "m_ControlladorDeMaleHeight null reference.");
			}
			m_IMaleCharAtributos = this.GetComponentEnRoot<IMaleCharAtributos>();
			if (m_IMaleCharAtributos == null)
			{
				throw new ArgumentNullException("m_IMaleCharAtributos", "m_IMaleCharAtributos null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoConInicial> resultado)
		{
			MapaDeMaleBlendShapes instance = MapaSingleton<MapaDeMaleBlendShapes>.instance;
			m_alteradorDeEscala = new AlteradorGenericoConInicial(instance.altura, this, delegate(float v)
			{
				m_ControlladorDeMaleHeight.alturaModding.ForceNewValue(v, normalizar: false);
			}, () => 1f, m_IMaleCharAtributos.minAlturaMod, m_IMaleCharAtributos.maxAlturaMod);
			resultado.Add(m_alteradorDeEscala);
		}
	}
}
