using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje
{
	[RequireComponent(typeof(GenericFlotanteUserPanel))]
	public class PanelDeEditarMakeover : PanelBaseSingleModel<MakeoverToEdit>
	{
		[SerializeField]
		[ReadOnlyUI]
		private FemaleChar m_target;

		[SerializeField]
		[ReadOnlyUI]
		private AlteradoresDeAparienciaFemenina m_AlteradoresDeAparienciaFemenina;

		[SerializeField]
		[ReadOnlyUI]
		private TrasnformCopier m_follower;

		private static List<float> m_deZeroAUnoModsTemps = new List<float>();

		public void SetTarget(FemaleChar Target)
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
			m_AlteradoresDeAparienciaFemenina = m_target.GetComponentEnRoot<AlteradoresDeAparienciaFemenina>();
			if (m_AlteradoresDeAparienciaFemenina == null)
			{
				throw new ArgumentNullException("m_AlteradoresDeAparienciaFemenina", "m_AlteradoresDeAparienciaFemenina null reference.");
			}
			DatosDeHumanBone head = m_target.bones.head;
			base.transform.SetPositionAndRotation(head.posicionFinal, head.rotacionFinal * head.offSetToForward);
			m_follower = base.gameObject.AddComponent<TrasnformCopier>();
			m_follower.Init(copyScale: false, base.transform, m_target.bones.head.transform, head.offSetToForward.eulerAngles);
			m_model.onModelChanged += M_model_onModelChanged;
			m_model.accion1 += M_model_accion1;
		}

		private void M_model_onModelChanged(IUIElementoConValor obj, IUIPanel panel)
		{
			if (!(obj is IUIElementoConValorModificable iUIElementoConValorModificable) || !TryGetAlteradorDataFromModel(obj, panel, out var alteradorName, out var alteradorValueIndex))
			{
				return;
			}
			Alterador alterador = m_AlteradoresDeAparienciaFemenina.Obtener(alteradorName);
			if (alterador == null)
			{
				return;
			}
			try
			{
				alterador.ExportarModificadores(m_deZeroAUnoModsTemps);
				m_deZeroAUnoModsTemps[alteradorValueIndex] = iUIElementoConValorModificable.GetValorAsModZeroToOne();
				alterador.Modificar(m_deZeroAUnoModsTemps);
			}
			finally
			{
				m_deZeroAUnoModsTemps.Clear();
			}
		}

		private void M_model_accion1()
		{
			Clear();
		}

		protected override void OnCleared()
		{
			base.OnCleared();
			m_model.onModelChanged -= M_model_onModelChanged;
			m_model.accion1 -= M_model_accion1;
			m_target = null;
			m_AlteradoresDeAparienciaFemenina = null;
			if (m_follower != null)
			{
				UnityEngine.Object.Destroy(m_follower);
			}
			m_follower = null;
		}

		protected override void OnBinded()
		{
			base.OnBinded();
			LoadElementoConSecondaryModel(base.UIPanel, null);
			ActualizarValoresDeModelo();
		}

		public static void SetValoresToAlteradores(MakeoverToEdit model, AlteradoresDeAparienciaFemenina alteradores)
		{
			SecondaryModelAttribute.SecondaryModelEstructura secondaryModelEstructura = SecondaryModelAttribute.GetSecondaryModelEstructura(model);
			setValoresToAlteradores(alteradores, secondaryModelEstructura, null);
		}

		private static void setValoresToAlteradores(AlteradoresDeAparienciaFemenina alteradores, SecondaryModelAttribute.SecondaryModelEstructura selfSecondaryModelEstructura, SecondaryModelAttribute.SecondaryModelEstructura parentSecondaryModelEstructura)
		{
			setValoresToAlteradore(alteradores, selfSecondaryModelEstructura, parentSecondaryModelEstructura);
			for (int i = 0; i < selfSecondaryModelEstructura.children.Count; i++)
			{
				SecondaryModelAttribute.SecondaryModelEstructura selfSecondaryModelEstructura2 = selfSecondaryModelEstructura.children[i];
				setValoresToAlteradores(alteradores, selfSecondaryModelEstructura2, selfSecondaryModelEstructura);
			}
		}

		private static void setValoresToAlteradore(AlteradoresDeAparienciaFemenina alteradores, SecondaryModelAttribute.SecondaryModelEstructura selfSecondaryModelEstructura, SecondaryModelAttribute.SecondaryModelEstructura parentSecondaryModelEstructura)
		{
			if (!TryGetAlteradorDataFromModel(selfSecondaryModelEstructura, parentSecondaryModelEstructura, out var alteradorName, out var alteradorValueIndex))
			{
				return;
			}
			Alterador alterador = alteradores.Obtener(alteradorName);
			if (alterador == null)
			{
				return;
			}
			try
			{
				alterador.ExportarModificadores(m_deZeroAUnoModsTemps);
				float num = Convert.ToSingle(selfSecondaryModelEstructura.modelEstructura.GetValue());
				num = ((alterador.indexMaxCount <= 0) ? (num / 100f) : (num / (float)alterador.indexMaxCount));
				m_deZeroAUnoModsTemps[alteradorValueIndex] = num;
				alterador.Modificar(m_deZeroAUnoModsTemps);
			}
			finally
			{
				m_deZeroAUnoModsTemps.Clear();
			}
		}

		public static void SetValoresAModel(MakeoverToEdit model, AlteradoresDeAparienciaFemenina alteradores)
		{
			SecondaryModelAttribute.SecondaryModelEstructura secondaryModelEstructura = SecondaryModelAttribute.GetSecondaryModelEstructura(model);
			setValoresAModel(alteradores, secondaryModelEstructura, null);
		}

		private static void setValoresAModel(AlteradoresDeAparienciaFemenina alteradores, SecondaryModelAttribute.SecondaryModelEstructura selfSecondaryModelEstructura, SecondaryModelAttribute.SecondaryModelEstructura parentSecondaryModelEstructura)
		{
			setValoresAModelSingle(alteradores, selfSecondaryModelEstructura, parentSecondaryModelEstructura);
			for (int i = 0; i < selfSecondaryModelEstructura.children.Count; i++)
			{
				SecondaryModelAttribute.SecondaryModelEstructura selfSecondaryModelEstructura2 = selfSecondaryModelEstructura.children[i];
				setValoresAModel(alteradores, selfSecondaryModelEstructura2, selfSecondaryModelEstructura);
			}
		}

		private static void setValoresAModelSingle(AlteradoresDeAparienciaFemenina alteradores, SecondaryModelAttribute.SecondaryModelEstructura selfSecondaryModelEstructura, SecondaryModelAttribute.SecondaryModelEstructura parentSecondaryModelEstructura)
		{
			if (!TryGetAlteradorDataFromModel(selfSecondaryModelEstructura, parentSecondaryModelEstructura, out var alteradorName, out var alteradorValueIndex))
			{
				return;
			}
			Alterador alterador = alteradores.Obtener(alteradorName);
			if (alterador == null)
			{
				return;
			}
			try
			{
				alterador.ExportarModificadores(m_deZeroAUnoModsTemps);
				float num = m_deZeroAUnoModsTemps[alteradorValueIndex];
				if (alterador.indexMaxCount > 0)
				{
					float num2 = num * (float)alterador.indexMaxCount;
					selfSecondaryModelEstructura.modelEstructura.SetValue(num2);
				}
				else
				{
					selfSecondaryModelEstructura.modelEstructura.SetValue(num * 100f);
				}
			}
			finally
			{
				m_deZeroAUnoModsTemps.Clear();
			}
		}

		private void LoadElementoConSecondaryModel(IUIElemento elemento, IUIPanel parent)
		{
			if (elemento is IUIPanel iUIPanel)
			{
				{
					foreach (KeyValuePair<string, IUIElemento> item in iUIPanel.elementoPorModelo)
					{
						LoadElementoConSecondaryModel(item.Value, iUIPanel);
					}
					return;
				}
			}
			IUIElementoConValorModificable iUIElementoConValorModificable = elemento as IUIElementoConValorModificable;
			IUIElementoConValor iUIElementoConValor = elemento as IUIElementoConValor;
			if (iUIElementoConValorModificable == null || iUIElementoConValor == null || !TryGetAlteradorDataFromModel(elemento, parent, out var alteradorName, out var alteradorValueIndex))
			{
				return;
			}
			Alterador alterador = m_AlteradoresDeAparienciaFemenina.Obtener(alteradorName);
			if (alterador == null)
			{
				return;
			}
			try
			{
				alterador.ExportarModificadores(m_deZeroAUnoModsTemps);
				float num = m_deZeroAUnoModsTemps[alteradorValueIndex];
				if (alterador.indexMaxCount > 0)
				{
					float num2 = num * (float)alterador.indexMaxCount;
					iUIElementoConValor.SetValor(num2, silenced: true);
				}
				else
				{
					iUIElementoConValorModificable.SetValorAsModZeroToOne(num, silenced: true);
				}
			}
			finally
			{
				m_deZeroAUnoModsTemps.Clear();
			}
		}

		private static bool TryGetAlteradorDataFromModel(SecondaryModelAttribute.SecondaryModelEstructura selfSecondaryModelEstructura, SecondaryModelAttribute.SecondaryModelEstructura parentSecondaryModelEstructura, out string alteradorName, out int alteradorValueIndex)
		{
			alteradorName = null;
			alteradorValueIndex = -1;
			if (selfSecondaryModelEstructura.ownSecondaryModel == null)
			{
				return false;
			}
			return TryGetAlteradorDataFromModel(selfSecondaryModelEstructura.ownSecondaryModel.index, selfSecondaryModelEstructura.secondaryModelValueGetter, parentSecondaryModelEstructura?.secondaryModelValueGetter, out alteradorName, out alteradorValueIndex);
		}

		private static bool TryGetAlteradorDataFromModel(IUIElemento elemento, IUIPanel parent, out string alteradorName, out int alteradorValueIndex)
		{
			alteradorName = null;
			alteradorValueIndex = -1;
			IUIElementoSecondaryBindable iUIElementoSecondaryBindable = elemento as IUIElementoSecondaryBindable;
			IUIElementoSecondaryBindable iUIElementoSecondaryBindable2 = parent as IUIElementoSecondaryBindable;
			if (iUIElementoSecondaryBindable == null)
			{
				return false;
			}
			return TryGetAlteradorDataFromModel(iUIElementoSecondaryBindable.secondaryModelIndex, iUIElementoSecondaryBindable.secondaryModeloValueGetter, iUIElementoSecondaryBindable2?.secondaryModeloValueGetter, out alteradorName, out alteradorValueIndex);
		}

		private static bool TryGetAlteradorDataFromModel(int selfSecondaryModelIndex, Func<object> selfSecondaryModeloValueGetter, Func<object> parentSecondaryModeloValueGetter, out string alteradorName, out int alteradorValueIndex)
		{
			alteradorName = null;
			alteradorValueIndex = -1;
			alteradorValueIndex = selfSecondaryModelIndex;
			if (alteradorValueIndex < 0)
			{
				return false;
			}
			Func<object> func = ((selfSecondaryModeloValueGetter == null) ? parentSecondaryModeloValueGetter : selfSecondaryModeloValueGetter);
			if (func == null)
			{
				return false;
			}
			alteradorName = func().ToString();
			if (string.IsNullOrWhiteSpace(alteradorName))
			{
				return false;
			}
			return true;
		}
	}
}
