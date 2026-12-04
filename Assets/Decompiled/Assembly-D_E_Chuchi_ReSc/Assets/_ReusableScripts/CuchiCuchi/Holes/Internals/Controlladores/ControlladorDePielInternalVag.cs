using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores
{
	public class ControlladorDePielInternalVag : AplicableBehaviour
	{
		private static readonly string[] canal000Shapes = new string[3] { "CanalCama", "BeforePenSurfDefCanal000", "BeforePenSurfDef2Canal000" };

		private static readonly string[] canal001Shapes = new string[2] { "BeforePenSurfDefCanal001", "BeforePenSurfDef2Canal001" };

		private static readonly string[] canal002Shapes = new string[2] { "BeforePenSurfDefCanal002", "BeforePenSurfDef2Canal002" };

		private static readonly string[] canal003Shapes = new string[2] { "BeforePenSurfDefCanal003", "BeforePenSurfDef2Canal003" };

		private static readonly string[] canal004Shapes = new string[2] { "BeforePenSurfDefCanal004", "BeforePenSurfDef2Canal004" };

		private static readonly string[] canal005Shapes = new string[2] { "BeforePenSurfDefCanal005", "BeforePenSurfDef2Canal005" };

		private static readonly string[] capsuleShapes = new string[9] { "CervixCapsulePliegues1", "CervixCapsulePliegues2", "CervixCapsulePliegues3", "CervixCapsulePliegues4", "CervixCapsulePliegues5", "CervixCapsuleVariacion1", "CervixCapsuleVariacion2", "CervixCapsuleVariacion3", "CervixCapsuleApertura" };

		private VagInternals m_vagInternals;

		private ControlladorDeShapeDeVagInternals m_shapes;

		private ModificadorDeFloat[] canal000MaxValues;

		private ModificadorDeFloat[] canal001MaxValues;

		private ModificadorDeFloat[] canal002MaxValues;

		private ModificadorDeFloat[] canal003MaxValues;

		private ModificadorDeFloat[] canal004MaxValues;

		private ModificadorDeFloat[] canal005MaxValues;

		private ModificadorDeFloat[] capsuleMaxValues;

		[SerializeField]
		private Transform canal000Bone;

		[SerializeField]
		private Transform canal001Bone;

		[SerializeField]
		private Transform canal002Bone;

		[SerializeField]
		private Transform canal003Bone;

		[SerializeField]
		private Transform canal004Bone;

		[SerializeField]
		private Transform canal005Bone;

		[SerializeField]
		private Transform capsuleBone;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterFixedUpdates1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_vagInternals = GetComponentInParent<VagInternals>();
			if (m_vagInternals == null)
			{
				throw new ArgumentNullException("m_vagInternals", "m_vagInternals null reference.");
			}
			m_shapes = GetComponent<ControlladorDeShapeDeVagInternals>();
			if (!m_shapes.isAwaken)
			{
				m_shapes.ManualAwake();
			}
			InitMaxValues(canal000Shapes, m_shapes, this, ref canal000MaxValues);
			InitMaxValues(canal001Shapes, m_shapes, this, ref canal001MaxValues);
			InitMaxValues(canal002Shapes, m_shapes, this, ref canal002MaxValues);
			InitMaxValues(canal003Shapes, m_shapes, this, ref canal003MaxValues);
			InitMaxValues(canal004Shapes, m_shapes, this, ref canal004MaxValues);
			InitMaxValues(canal005Shapes, m_shapes, this, ref canal005MaxValues);
			InitMaxValues(capsuleShapes, m_shapes, this, ref capsuleMaxValues);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			canal000MaxValues?.ForEach(delegate(ModificadorDeFloat m)
			{
				m?.TryRemoverDeOwner();
			});
			canal001MaxValues?.ForEach(delegate(ModificadorDeFloat m)
			{
				m?.TryRemoverDeOwner();
			});
			canal002MaxValues?.ForEach(delegate(ModificadorDeFloat m)
			{
				m?.TryRemoverDeOwner();
			});
			canal003MaxValues?.ForEach(delegate(ModificadorDeFloat m)
			{
				m?.TryRemoverDeOwner();
			});
			canal004MaxValues?.ForEach(delegate(ModificadorDeFloat m)
			{
				m?.TryRemoverDeOwner();
			});
			canal005MaxValues?.ForEach(delegate(ModificadorDeFloat m)
			{
				m?.TryRemoverDeOwner();
			});
			capsuleMaxValues?.ForEach(delegate(ModificadorDeFloat m)
			{
				m?.TryRemoverDeOwner();
			});
		}

		private static void InitMaxValues(string[] shapeNames, ControlladorDeShapeDeVagInternals shapesMods, ControlladorDePielInternalVag controller, ref ModificadorDeFloat[] result)
		{
			result = new ModificadorDeFloat[shapeNames.Length];
			for (int i = 0; i < shapeNames.Length; i++)
			{
				string shapeName = shapeNames[i];
				result[i] = shapesMods.GetModificablesDeShape(shapeName).ObtenerMaxValorableNotNull(controller);
			}
		}

		public override void OnUpdateEvent1()
		{
			UpdateBoneMods(canal000Bone, m_vagInternals, canal000MaxValues);
			UpdateBoneMods(canal001Bone, m_vagInternals, canal001MaxValues);
			UpdateBoneMods(canal002Bone, m_vagInternals, canal002MaxValues);
			UpdateBoneMods(canal003Bone, m_vagInternals, canal003MaxValues);
			UpdateBoneMods(canal004Bone, m_vagInternals, canal004MaxValues);
			UpdateBoneMods(canal005Bone, m_vagInternals, canal005MaxValues);
			UpdateBoneMods(capsuleBone, m_vagInternals, capsuleMaxValues);
		}

		private static void UpdateBoneMods(Transform bone, VagInternals internals, ModificadorDeFloat[] maxValues)
		{
			HoleInternal.InternalPoint internalPoint = internals.allPuntosDicc[bone];
			float valor = (1f - internalPoint.penetrationInfluenceW) * 100f;
			for (int i = 0; i < maxValues.Length; i++)
			{
				maxValues[i].valor.valor = valor;
			}
		}
	}
}
