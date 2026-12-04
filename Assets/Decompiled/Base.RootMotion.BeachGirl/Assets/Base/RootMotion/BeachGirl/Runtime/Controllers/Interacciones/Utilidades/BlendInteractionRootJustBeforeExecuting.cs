using System;
using Assets.Base.Behaviours.Runtime.Bones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using InterfaceFields;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.Utilidades
{
	[RequireComponent(typeof(Interaccion))]
	public class BlendInteractionRootJustBeforeExecuting : CustomMonobehaviour
	{
		private Interaccion m_Interaccion;

		[ConstraintType(typeof(IBlender), true)]
		[SerializeField]
		private UnityEngine.Object m_blender;

		[ConstraintType(typeof(IPoseTarget), true)]
		[SerializeField]
		private UnityEngine.Object m_target;

		private IBlender blender
		{
			get
			{
				return m_blender as IBlender;
			}
			set
			{
				m_blender = value as UnityEngine.Object;
			}
		}

		private IPoseTarget target
		{
			get
			{
				return m_target as IPoseTarget;
			}
			set
			{
				m_target = value as UnityEngine.Object;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interaccion = GetComponent<Interaccion>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (blender == null)
			{
				throw new ArgumentNullException("blender", "blender null reference.");
			}
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Interaccion.justAntesDeEjecutar += M_Interaccion_justAntesDeEjecutar;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Interaccion.justAntesDeEjecutar -= M_Interaccion_justAntesDeEjecutar;
		}

		private void M_Interaccion_justAntesDeEjecutar(Interaccion obj)
		{
			blender.Blend(m_Interaccion.owner.character, target, base.transform);
		}
	}
}
