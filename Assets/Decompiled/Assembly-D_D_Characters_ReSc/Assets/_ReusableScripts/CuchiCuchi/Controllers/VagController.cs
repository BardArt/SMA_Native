using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Chains;
using Assets._ReusableScripts.CuchiCuchi.Chains.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	public sealed class VagController : OrganHoleController, IVagDesgastable, IHoleDesgastable
	{
		[Range(0f, 2f)]
		public float modificadorDeGeneracionDeDesgaste = 1f;

		[SerializeField]
		private VagLabiaController m_labiaController;

		[SerializeField]
		private VagHoleController m_holeController;

		private GlobalUpdater.UpdateType updateEvent => GlobalUpdater.UpdateType.update2;

		public sealed override int updateEvent1Index => (int)updateEvent;

		public VagLabiaController labiaController => m_labiaController;

		public override HoleController holeController => vagHoleController;

		public VagHoleController vagHoleController => m_holeController;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			base.holeDesgasteCalcule.generalMod = 3.75f;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_labiaController == null)
			{
				throw new ArgumentNullException("m_labiaController", "m_labiaController null reference.");
			}
			if (m_holeController == null)
			{
				throw new ArgumentNullException("m_holeController", "m_holeController null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			ChainPointsDataCollector collector = m_labiaController.r.collector;
			ChainPointsDataCollector collector2 = m_labiaController.l.collector;
			float num = 0f;
			if (collector != null)
			{
				num += base.holeDesgasteCalcule.localCenterMovement * collector.stepData.localCenterMovement;
			}
			if (collector2 != null)
			{
				num += base.holeDesgasteCalcule.localCenterMovement * collector2.stepData.localCenterMovement;
			}
			m_OwnModificadores.motion.sumable.valor.valor += base.holeDesgasteCalcule.CalcularAumentoDeDesgaste(num) * modificadorDeGeneracionDeDesgaste;
			m_OwnModificadores.motion.sumable.valor.valor = Mathf.Clamp01(m_OwnModificadores.motion.sumable.valor.valor);
			m_OwnModificadores.profundidad.sumable.valor.valor += base.holeProfundidadDesgasteCalcule.CalcularAumentoDeDesgaste(0f) * modificadorDeGeneracionDeDesgaste;
			m_OwnModificadores.profundidad.sumable.valor.valor = Mathf.Clamp01(m_OwnModificadores.profundidad.sumable.valor.valor);
			m_OwnModificadores.anchura.sumable.valor.valor += base.holeAnchuraDesgasteCalcule.CalcularAumentoDeDesgaste(0f) * modificadorDeGeneracionDeDesgaste;
			m_OwnModificadores.anchura.sumable.valor.valor = Mathf.Clamp01(m_OwnModificadores.anchura.sumable.valor.valor);
			UpdateDesgaste();
		}

		protected override void OnDesgasteMotionChanged(bool force, Desgaste desgaste)
		{
			m_holeController.ChangeMotionDesgasteWeigth(desgaste.current, desgaste.currentAI);
			m_holeController.UpdateMotionDesgaste(force);
		}

		protected override void OnDesgasteProfundidadChanged(bool force, Desgaste desgaste)
		{
			m_holeController.ChangeProfundidadDesgasteWeigth(desgaste.current, desgaste.currentAI);
			m_holeController.UpdateProfundidadDesgaste(force);
		}

		protected override void OnDesgasteAnchuraChanged(bool force, Desgaste desgaste)
		{
			m_labiaController.ChangeDesgasteWeigth(desgaste.current, desgaste.currentAI);
			m_holeController.ChangeAnchuraDesgasteWeigth(desgaste.current, desgaste.currentAI);
			m_labiaController.UpdateDesgaste(force);
			m_holeController.UpdateAnchuraDesgaste(force);
		}

		[Obsolete("", true)]
		protected override void OnDesgasteChanged(bool force = false)
		{
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			UpdateDesgaste(force: true);
		}

		protected override void EditorAdded()
		{
			base.EditorAdded();
			Add(ref m_labiaController);
			Add(ref m_holeController);
		}

		private void Add<T>(ref T referencia) where T : MonoBehaviour
		{
			Transform transform = base.transform.CreateChild(typeof(T).Name);
			referencia = GetComponentInChildren<T>();
			if (referencia == null)
			{
				referencia = transform.gameObject.AddComponent<T>();
			}
		}
	}
}
