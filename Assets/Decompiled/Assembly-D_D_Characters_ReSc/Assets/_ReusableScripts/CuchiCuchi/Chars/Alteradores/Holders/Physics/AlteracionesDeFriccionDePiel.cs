using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders.Physics
{
	[LabelLocalizado("<i>Physics:</i> Skin Friction", "US")]
	public sealed class AlteracionesDeFriccionDePiel : HolderDeAlteradores<AlteradorGenericoConInicial>
	{
		private ControlladorDeFriccionDePiel m_controller;

		private ModificadorDeFloat m_piel;

		private ModificadorDeFloat m_senos;

		private ModificadorDeFloat m_pezones;

		private ModificadorDeFloat m_nalgas;

		private ModificadorDeFloat m_vag;

		private ModificadorDeFloat m_labia;

		private ModificadorDeFloat m_anus;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_controller = this.GetComponentEnRoot<ControlladorDeFriccionDePiel>();
			if (m_controller == null)
			{
				throw new ArgumentNullException("m_controller", "m_controller null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_piel = m_controller.pielModificable.ObtenerModificadorNotNull(this);
			m_senos = m_controller.senosModificable.ObtenerModificadorNotNull(this);
			m_pezones = m_controller.pezonesModificable.ObtenerModificadorNotNull(this);
			m_nalgas = m_controller.nalgasModificable.ObtenerModificadorNotNull(this);
			m_vag = m_controller.vagModificable.ObtenerModificadorNotNull(this);
			m_labia = m_controller.labiaModificable.ObtenerModificadorNotNull(this);
			m_anus = m_controller.anusModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_piel?.TryRemoverDeOwner();
			m_senos?.TryRemoverDeOwner();
			m_pezones?.TryRemoverDeOwner();
			m_nalgas?.TryRemoverDeOwner();
			m_vag?.TryRemoverDeOwner();
			m_labia?.TryRemoverDeOwner();
			m_anus?.TryRemoverDeOwner();
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoConInicial> resultado)
		{
			AlteradorGenericoConInicial item = new AlteradorGenericoConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.PhysicsTextureador_PielFriccion, this, delegate(float v)
			{
				m_piel.valor.valor = (m_senos.valor.valor = (m_pezones.valor.valor = (m_nalgas.valor.valor = v)));
			}, () => 1f, 0.5f, 2f);
			AlteradorGenericoConInicial item2 = new AlteradorGenericoConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.PhysicsTextureador_VagFriccion, this, delegate(float v)
			{
				m_vag.valor.valor = (m_labia.valor.valor = v);
			}, () => 1f, 0.5f, 2f);
			AlteradorGenericoConInicial item3 = new AlteradorGenericoConInicial(DiccionarioDeNombresDeAlteradoresFemeninos.PhysicsTextureador_AnusFriccion, this, delegate(float v)
			{
				m_anus.valor.valor = v;
			}, () => 1f, 0.5f, 2f);
			resultado.Add(item);
			resultado.Add(item2);
			resultado.Add(item3);
		}
	}
}
