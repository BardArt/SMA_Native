using System;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Modelos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing.CurriculumVitae.Paneles
{
	[RequireComponent(typeof(GenericUserPanelBase))]
	public class CurriculumVitaePanel : PanelBaseSingleModel<CurriculumVitaeModelo>
	{
		public delegate void LoadHandler(ref CurriculumVitaeModelo modelo, CurriculumVitaePanel sender);

		public delegate void AccionHandler(int actionIndex, CurriculumVitaeModelo modelo, CurriculumVitaePanel sender);

		[SerializeField]
		[ReadOnlyUI]
		private IAnimatorCharacter m_target;

		[SerializeField]
		[ReadOnlyUI]
		private TrasnformCopier m_follower;

		public CurriculumVitaeModelo curriculumModel => m_model;

		public IAnimatorCharacter target => m_target;

		public event LoadHandler loading;

		public event LoadHandler load;

		public event AccionHandler onAction;

		public event LoadHandler clearing;

		public void SetTarget(IAnimatorCharacter Target)
		{
			if (Target == null)
			{
				throw new ArgumentNullException("Target", "Target null reference.");
			}
			m_target = Target;
		}

		protected override void OnBinding()
		{
			base.OnBinding();
			DatosDeHumanBone head = m_target.bones.head;
			base.transform.SetPositionAndRotation(head.posicionFinal, head.rotacionFinal * head.offSetToForward);
			m_follower = base.gameObject.AddComponent<TrasnformCopier>();
			m_follower.Init(copyScale: false, base.transform, m_target.bones.head.transform, head.offSetToForward.eulerAngles);
			this.loading?.Invoke(ref m_model, this);
			OnLoading();
		}

		protected override void OnBinded()
		{
			base.OnBinded();
			m_model.accion1 += M_model_accion1;
		}

		protected override void OnClearing()
		{
			base.OnClearing();
			m_model.accion1 -= M_model_accion1;
			this.clearing?.Invoke(ref m_model, this);
			m_model = new CurriculumVitaeModelo();
		}

		protected override void OnCleared()
		{
			base.OnCleared();
			m_target = null;
			if (m_follower != null)
			{
				UnityEngine.Object.Destroy(m_follower);
			}
			m_follower = null;
		}

		private void OnLoading()
		{
			this.load?.Invoke(ref m_model, this);
		}

		private void M_model_accion1(CurriculumVitaeModelo obj)
		{
			this.onAction?.Invoke(0, obj, this);
		}

		private void M_model_accion2(CurriculumVitaeModelo obj)
		{
			this.onAction?.Invoke(1, obj, this);
		}

		public void UpdatePortraitPanel()
		{
			IUIPanel panelDeSubModelo = null;
			string text = "portrait";
			if (base.UIPanel.elementoPorModelo.TryGetValue(text, out var value))
			{
				panelDeSubModelo = value as IUIPanel;
			}
			ReDrawSubModelo(m_model.portrait, text, ref panelDeSubModelo, base.UIPanel, base.UIPanel.GetParentPara(0));
		}
	}
}
