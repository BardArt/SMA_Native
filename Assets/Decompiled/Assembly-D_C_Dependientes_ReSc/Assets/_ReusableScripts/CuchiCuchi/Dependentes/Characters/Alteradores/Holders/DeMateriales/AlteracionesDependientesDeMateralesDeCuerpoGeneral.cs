using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime;
using Assets.TValle.BeachGirl.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous.Activables;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.DeMateriales
{
	[LabelLocalizado("<i>Materials:</i> Body 3", "US")]
	public class AlteracionesDependientesDeMateralesDeCuerpoGeneral : HolderDeAlteradores<AlteradorToggle>
	{
		private ControlladorDeFemalePubesApariencia m_pubesController;

		private Skin m_pubes;

		private ModificadorDeBool m_pubesVisible;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.lateUpdate1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_pubesController = this.GetComponentEnCharacter<ControlladorDeFemalePubesApariencia>();
		}

		protected override void InstanciarAlteradores(List<AlteradorToggle> resultado)
		{
			if (m_pubesController != null)
			{
				m_pubes = m_pubesController.pubesRenderer.GetComponent<Skin>();
				if (m_pubes == null)
				{
					throw new ArgumentNullException("m_pubes", "m_pubes null reference.");
				}
				EnabableDe component = m_pubes.GetComponent<EnabableDe>();
				if (component == null)
				{
					throw new ArgumentNullException("enabableDe", "enabableDe null reference.");
				}
				m_pubesVisible = component.ObtenerActivableModNotNull(this);
				AlteradorToggle item = new AlteradorToggle(DiccionarioDeNombresDeAlteradoresFemeninos.Toggleador_Pubes, this, delegate(bool v)
				{
					m_pubesVisible.valor.valor = v;
				}, () => true, 25f);
				resultado.Add(item);
			}
		}
	}
}
