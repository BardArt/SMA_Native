using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes;
using Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	public sealed class BocaSexController : OrganHoleController, IBocaDesgastable, IHoleDesgastable
	{
		[Range(0f, 2f)]
		public float modificadorDeGeneracionDeDesgaste = 1f;

		[SerializeField]
		private BocaHoleController m_holeController;

		private GlobalUpdater.UpdateType updateEvent => GlobalUpdater.UpdateType.update2;

		public sealed override int updateEvent1Index => (int)updateEvent;

		public override HoleController holeController => bocaHoleController;

		public BocaHoleController bocaHoleController => m_holeController;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			base.holeDesgasteCalcule.generalMod = 7.5f;
			base.holeDesgasteCalcule.localCenterMovement = 1f / 160f;
			base.holeDesgasteCalcule.localApertureChange = 0.01f;
			base.holeDesgasteCalcule.localPenisDeepMovementDmgPerSec = 0.015f;
			base.holeAnchuraDesgasteCalcule.generalMod = 2f;
			base.holeProfundidadDesgasteCalcule.generalMod = 2f;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_holeController == null)
			{
				throw new ArgumentNullException("m_holeController", "m_holeController null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			m_OwnModificadores.motion.sumable.valor.valor += base.holeDesgasteCalcule.CalcularAumentoDeDesgaste(0f) * modificadorDeGeneracionDeDesgaste;
			m_OwnModificadores.motion.sumable.valor.valor = Mathf.Clamp01(m_OwnModificadores.motion.sumable.valor.valor);
			m_OwnModificadores.profundidad.sumable.valor.valor += base.holeProfundidadDesgasteCalcule.CalcularAumentoDeDesgaste(0f) * modificadorDeGeneracionDeDesgaste;
			m_OwnModificadores.profundidad.sumable.valor.valor = Mathf.Clamp01(m_OwnModificadores.profundidad.sumable.valor.valor);
			m_OwnModificadores.anchura.sumable.valor.valor += base.holeAnchuraDesgasteCalcule.CalcularAumentoDeDesgaste(0f) * modificadorDeGeneracionDeDesgaste;
			m_OwnModificadores.anchura.sumable.valor.valor = Mathf.Clamp01(m_OwnModificadores.anchura.sumable.valor.valor);
			UpdateDesgaste();
		}

		[Obsolete("", true)]
		protected override void OnDesgasteChanged(bool force = false)
		{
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
			m_holeController.ChangeAnchuraDesgasteWeigth(desgaste.current, desgaste.currentAI);
			m_holeController.UpdateAnchuraDesgaste(force);
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			UpdateDesgaste(force: true);
		}

		protected override void EditorAdded()
		{
			base.EditorAdded();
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
