using Assets._ReusableScripts.CuchiCuchi.Holes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chains.Controllers
{
	public abstract class Linear7BoneChainController : AplicableBehaviour
	{
		[SerializeField]
		private PorcentageModificable m_desgasteVisual;

		private PorcentageModificable m_lastDesgaste;

		private bool m_firstFix = true;

		public abstract Linear7BoneChainBase chain { get; }

		public abstract ChainPointsDataCollector collector { get; }

		protected virtual GlobalUpdater.UpdateType updateEvent => GlobalUpdater.UpdateType.update2;

		public sealed override int updateEvent1Index => (int)updateEvent;

		public abstract HolePointsDataCollector holeCollector { get; }

		protected abstract MapaDeDesgasteDeLinear7Chain mapaDeDesgasteSmall { get; }

		protected abstract MapaDeDesgasteDeLinear7Chain mapaDeDesgasteBig { get; }

		protected abstract float anchuraNormalMinima { get; }

		protected abstract float anchuraNormalMaxima { get; }

		public PorcentageModificable desgasteVisual
		{
			get
			{
				return m_desgasteVisual;
			}
			set
			{
				m_desgasteVisual = value;
			}
		}

		protected virtual float defaultApertureMod => 1f;

		protected virtual float intervaloDeAplicacionDeApertureMod => 1f;

		protected virtual float maxApertureMod => 0.01f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public override void OnUpdateEvent1()
		{
			if (m_firstFix)
			{
				if (chain != null)
				{
					foreach (ChainPointStretcherJoint item in chain.puntosBase)
					{
						JointDistancesAdmin.Configuracion configuracion = item.jointDistancesAdmin.configuracion;
						configuracion.finalDistanceLimitMod = (configuracion.finalTagetPoistionMod = defaultApertureMod);
						item.jointDistancesAdmin.UpdateDistaceAndTargetMods();
					}
				}
				chain.estadoDePuntos.posicionesLocalesIniciales.Actializar();
				m_firstFix = false;
			}
			else
			{
				UpdateDesgaste();
			}
		}

		public virtual void ResetDesgaste()
		{
			desgasteVisual = (m_lastDesgaste = default(PorcentageModificable));
		}

		public virtual void UpdateDesgaste(bool force = false)
		{
			if (force || !ExtendedMonoBehaviour.AlmostEqual(desgasteVisual.total, m_lastDesgaste.total, 0.01f))
			{
				updateDesgaste();
			}
		}

		protected virtual void updateDesgaste()
		{
			if (chain == null)
			{
				return;
			}
			try
			{
				float num = Mathf.Lerp(defaultApertureMod, maxApertureMod, desgasteVisual.mod);
				float t = 0f;
				bool flag = num < intervaloDeAplicacionDeApertureMod && mapaDeDesgasteBig != null && mapaDeDesgasteSmall != null && holeCollector != null;
				if (flag)
				{
					t = Mathf.InverseLerp(anchuraNormalMinima, anchuraNormalMaxima, holeCollector.anchuraPromedioAumentante);
				}
				for (int i = 0; i < chain.puntosBase.Count; i++)
				{
					JointDistancesAdmin jointDistancesAdmin = chain.puntosBase[i].jointDistancesAdmin;
					JointDistancesAdmin.Configuracion configuracion = jointDistancesAdmin.configuracion;
					configuracion.finalTagetPoistionMod = num;
					if (flag)
					{
						configuracion.finalTagetPoistionMod = Mathf.Lerp(t: Mathf.Lerp(b: mapaDeDesgasteBig.modificadores.mods[i], a: mapaDeDesgasteSmall.modificadores.mods[i], t: t), a: intervaloDeAplicacionDeApertureMod, b: configuracion.finalTagetPoistionMod);
					}
					jointDistancesAdmin.UpdateDistaceAndTargetMods();
				}
				chain.estadoDePuntos.posicionesLocalesIniciales.Actializar();
			}
			finally
			{
				m_lastDesgaste = desgasteVisual;
			}
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			UpdateDesgaste();
		}
	}
}
