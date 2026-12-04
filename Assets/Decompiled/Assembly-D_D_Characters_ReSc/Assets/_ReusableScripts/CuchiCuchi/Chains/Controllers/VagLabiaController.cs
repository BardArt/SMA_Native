using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chains.Controllers
{
	public class VagLabiaController : AplicableBehaviour
	{
		[SerializeField]
		private VagLabiaRSideController m_VagLabiaRSideController;

		[SerializeField]
		private VagLabiaLSideController m_VagLabiaLSideController;

		[SerializeField]
		private PorcentageModificable m_desgasteVisual;

		[SerializeField]
		private PorcentageModificable m_desgasteAI;

		public MapaDeDesgasteDeLinear7Chain mapaDeDesgasteSmall;

		public MapaDeDesgasteDeLinear7Chain mapaDeDesgasteBig;

		private PorcentageModificable m_lastDesgaste;

		private VagLabiaPoint m_backPoint;

		private bool m_firstFix = true;

		public VagLabiaRSideController r => m_VagLabiaRSideController;

		public VagLabiaLSideController l => m_VagLabiaLSideController;

		private float anchuraNormalMinima => 0.045f;

		private float anchuraNormalMaxima => 0.055f;

		public PorcentageModificable desgasteVisual => m_desgasteVisual;

		public PorcentageModificable desgasteAI => m_desgasteAI;

		protected virtual GlobalUpdater.UpdateType updateEvent => GlobalUpdater.UpdateType.update2;

		public sealed override int updateEvent1Index => (int)updateEvent;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_VagLabiaRSideController == null)
			{
				throw new ArgumentNullException("m_VagLabiaRSideController", "m_VagLabiaRSideController null reference.");
			}
			if (m_VagLabiaLSideController == null)
			{
				throw new ArgumentNullException("m_VagLabiaLSideController", "m_VagLabiaLSideController null reference.");
			}
			if (mapaDeDesgasteSmall == null)
			{
				mapaDeDesgasteSmall = Singleton<MapasDeHuesos>.instance.otros.mapaDeDesgasteLabiaSmall;
			}
			if (mapaDeDesgasteBig == null)
			{
				mapaDeDesgasteBig = Singleton<MapasDeHuesos>.instance.otros.mapaDeDesgasteLabiaBig;
			}
			FemaleChar componentInParent = GetComponentInParent<FemaleChar>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("femaleChar ", "femaleChar  null reference.");
			}
			Vagi componentInChildren = componentInParent.GetComponentInChildren<Vagi>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("m_Vagi ", "m_Vagi  null reference.");
			}
			componentInChildren.stared += M_Vagi_stared;
		}

		private void M_Vagi_stared(object obj)
		{
			m_backPoint = ((Vagi)obj).labia.backPoint;
			if (m_backPoint == null)
			{
				throw new ArgumentNullException("m_backPoint", "m_backPoint null reference.");
			}
		}

		public void ChangeDesgasteWeigth(float visual, float AI)
		{
			m_desgasteVisual = new PorcentageModificable(visual * 100f);
			m_desgasteAI = new PorcentageModificable(AI * 100f);
		}

		protected override void EditorAdded()
		{
			base.EditorAdded();
			AddSide(ref m_VagLabiaRSideController);
			AddSide(ref m_VagLabiaLSideController);
		}

		public override void OnUpdateEvent1()
		{
			UpdateDesgaste();
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			UpdateDesgaste(force: true);
		}

		public void UpdateDesgaste(bool force = false)
		{
			try
			{
				VagLabiaLSideController vagLabiaLSideController = m_VagLabiaLSideController;
				PorcentageModificable porcentageModificable = (m_VagLabiaRSideController.desgasteVisual = m_desgasteVisual);
				vagLabiaLSideController.desgasteVisual = porcentageModificable;
				m_VagLabiaLSideController.UpdateDesgaste(force);
				m_VagLabiaRSideController.UpdateDesgaste(force);
				if (m_backPoint == null)
				{
					return;
				}
				if (m_firstFix)
				{
					VagLabiaPoint backPoint = m_backPoint;
					JointDistancesAdmin.Configuracion configuracion = backPoint.jointDistancesAdmin.configuracion;
					configuracion.finalDistanceLimitMod = (configuracion.finalTagetPoistionMod = 1.3f);
					backPoint.jointDistancesAdmin.UpdateDistaceAndTargetMods();
					m_firstFix = false;
				}
				else if (force || !ExtendedMonoBehaviour.AlmostEqual(m_desgasteVisual.total, m_lastDesgaste.total, 0.01f))
				{
					float num = Mathf.Lerp(1.3f, 0.05f, m_desgasteVisual.mod);
					bool num2 = num < 1f && mapaDeDesgasteSmall != null && mapaDeDesgasteBig != null && m_VagLabiaRSideController?.holeCollector != null;
					float t = 0f;
					if (num2)
					{
						t = Mathf.InverseLerp(anchuraNormalMinima, anchuraNormalMaxima, m_VagLabiaRSideController.holeCollector.anchuraPromedioAumentante);
					}
					JointDistancesAdmin jointDistancesAdmin = m_backPoint.jointDistancesAdmin;
					JointDistancesAdmin.Configuracion configuracion2 = jointDistancesAdmin.configuracion;
					configuracion2.finalTagetPoistionMod = num;
					if (num2)
					{
						float back = mapaDeDesgasteBig.modificadores._Back;
						float back2 = mapaDeDesgasteSmall.modificadores._Back;
						configuracion2.finalTagetPoistionMod = Mathf.Lerp(1f, configuracion2.finalTagetPoistionMod, Mathf.Lerp(back2, back, t));
					}
					jointDistancesAdmin.UpdateDistaceAndTargetMods();
				}
			}
			finally
			{
				m_lastDesgaste = m_desgasteVisual;
			}
		}

		private void AddSide<T>(ref T referencia) where T : MonoBehaviour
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
