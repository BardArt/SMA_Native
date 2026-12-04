using System;
using System.Collections.Generic;
using Assets.Base.Controllers;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public class ControlladorDeShapeDeInternalOrgans : ControllerGenericoDeShapesKey
	{
		private SkinnedMeshRenderer m_internalOrgnas;

		private IFemaleSkins m_femSkins;

		public const string senoQuiste1 = "BODY_BreastQuisteA";

		public const string senoQuiste2 = "BODY_BreastQuisteB";

		public const string senoQuiste3 = "BODY_BreastQuisteC";

		public const string senoQuiste4 = "BODY_BreastQuisteD";

		public const string constripacion1 = "BODY_ConstipationA";

		public const string constripacion2 = "BODY_ConstipationB";

		public const string constripacion3 = "BODY_ConstipationC";

		public const string colonIrritable1 = "BODY_ColonIrritadoA";

		public const string colonIrritable2 = "BODY_ColonIrritadoB";

		public const string colonIrritable3 = "BODY_ColonIrritadoC";

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_femSkins = this.GetComponentEnRoot<IFemaleSkins>();
			if (m_femSkins == null)
			{
				throw new ArgumentNullException("femSkins", "femSkins null reference.");
			}
			m_femSkins.skinAdded += FemSkins_skinAdded;
			m_femSkins.skinRemoved += FemSkins_skinRemoved;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_femSkins != null)
			{
				m_femSkins.skinAdded -= FemSkins_skinAdded;
				m_femSkins.skinRemoved -= FemSkins_skinRemoved;
			}
		}

		private void FemSkins_skinAdded(ArmatureSkins arg1, Skin arg2)
		{
			if (arg2 is InternalOrgansSkin)
			{
				m_internalOrgnas = arg2.skinnedMeshRenderer;
			}
		}

		private void FemSkins_skinRemoved(ArmatureSkins arg1, Skin arg2)
		{
			if (arg2 is InternalOrgansSkin)
			{
				m_internalOrgnas = null;
			}
		}

		protected override bool CanUpdate()
		{
			return m_internalOrgnas != null;
		}

		protected override SkinnedMeshRenderer GetRenderer()
		{
			return m_internalOrgnas;
		}

		protected override void InstantiateShapeKeys(List<IShapeKey> resultado)
		{
			resultado.Add(new ShapeKey("BODY_BreastQuisteA"));
			resultado.Add(new ShapeKey("BODY_BreastQuisteB"));
			resultado.Add(new ShapeKey("BODY_BreastQuisteC"));
			resultado.Add(new ShapeKey("BODY_BreastQuisteD"));
			resultado.Add(new ShapeKey("BODY_ConstipationA"));
			resultado.Add(new ShapeKey("BODY_ConstipationB"));
			resultado.Add(new ShapeKey("BODY_ConstipationC"));
			resultado.Add(new ShapeKey("BODY_ColonIrritadoA"));
			resultado.Add(new ShapeKey("BODY_ColonIrritadoB"));
			resultado.Add(new ShapeKey("BODY_ColonIrritadoC"));
		}

		protected override void ProducirGrupos()
		{
			base.ProducirGrupos();
			AgruparNormalizandoExagerado(1.1f, "BODY_BreastQuisteA", "BODY_BreastQuisteB", "BODY_BreastQuisteC", "BODY_BreastQuisteD");
			AgruparNormalizandoExagerado(1.5f, "BODY_ConstipationA", "BODY_ConstipationB", "BODY_ConstipationC");
			AgruparNormalizandoExagerado(1.5f, "BODY_ColonIrritadoA", "BODY_ColonIrritadoB", "BODY_ColonIrritadoC");
		}
	}
}
