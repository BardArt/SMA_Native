using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Puntos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Cadenas
{
	public sealed class CadenaLinearDeLargoVariable : LinearChainTipo2<PuntoGenerico, PuntoGenerico.Configuracion>
	{
		[Tooltip("puede generar glitches")]
		public bool correctChainTransformOnScaleChange = true;

		[SerializeField]
		private Transform m_boneRoot;

		[SerializeField]
		[CoolArrayItem]
		private List<Transform> m_ChainTrarsforms = new List<Transform>();

		public override Transform puntoBaseTransform => m_boneRoot;

		public override int cantidadDePuntos => m_ChainTrarsforms.Count;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_boneRoot == null)
			{
				throw new ArgumentNullException("m_boneRoot", "m_boneRoot null reference.");
			}
			if (m_ChainTrarsforms.Count <= 0 || m_ChainTrarsforms.Contains(m_boneRoot))
			{
				throw new InvalidOperationException();
			}
			LoadPuntos();
			StartPoints();
			LoadRootScaleChager();
			StartRootScaleChager();
			FixPointsEnOrdenAsc();
		}

		protected override void OnRootScaleChanged(object target)
		{
			base.OnRootScaleChanged(target);
			CorrectChainTransform(correctScale: false);
			FixPointsEnOrdenAsc();
		}

		protected override Transform GetCharBoneTargetTransformOfPoint(int index)
		{
			return m_ChainTrarsforms[index];
		}

		protected override Transform GetJointTransformOfPoint(int index)
		{
			return m_ChainTrarsforms[index];
		}

		protected override Transform GetTargetBodyTransformOfPoint(int index)
		{
			if (index == 0)
			{
				return m_boneRoot;
			}
			return m_ChainTrarsforms[index - 1];
		}

		protected override Transform GetTargetBodyTransformOfRootPoint()
		{
			return null;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Reset Configuraciones",
				playTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			puntosConfig = new PuntoGenerico.Configuracion();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "ReAplicar Configuracion",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			if (correctChainTransformOnScaleChange)
			{
				CorrectChainTransform(correctScale: false);
			}
			FixPointsEnOrdenAsc();
		}
	}
}
