using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.Abstracts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public sealed class LabiosChain : LinearBoneChain<LabioPoint, LabioPoint.Configuracion>
	{
		[SerializeField]
		private bool m_usarLabioToLabio = true;

		[SerializeField]
		private ModificadorDeDriversDeJoint m_suavizadorDeLabioToLabio;

		private List<LabioToLabioJoint> m_labioToLabios = new List<LabioToLabioJoint>();

		public LabioToLabioJoint.Configuraciones labioToLabioJointConfig = new LabioToLabioJoint.Configuraciones();

		public LabioPointCollider.Configuracion colliderConfig;

		private Transform m_boneRoot;

		private List<Collider> m_colliders;

		private BocaHole m_BocaHole;

		private float m_worldScale = 1f;

		public bool usandoLabioToLabio => m_usarLabioToLabio;

		[Obsolete("", true)]
		public IReadOnlyDictionary<string, LabioToLabioJoint> labioToLabiosPorNombre
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		public IReadOnlyList<LabioToLabioJoint> labioToLabios => m_labioToLabios;

		public ModificadorDeDriversDeJoint suavizadorDeLabioToLabio => m_suavizadorDeLabioToLabio;

		public override int cantidadDePuntos => 8;

		public override Transform boneRoot => m_boneRoot;

		public IReadOnlyList<Collider> allColliders => m_colliders;

		protected override void AwakeUnityEvent()
		{
			m_worldScale = base.transform.lossyScale.Escala();
			colliderConfig.material = Singleton<ColecionDePhysicsMaterials>.instance.labios;
			base.AwakeUnityEvent();
			string labiosRoot = MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabiosRoot;
			m_boneRoot = base.transform.FindDeepChild(labiosRoot);
			m_BocaHole = GetComponentInChildren<BocaHole>();
			if (m_BocaHole == null)
			{
				throw new ArgumentNullException("m_BocaHole", "m_BocaHole null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			m_suavizadorDeLabioToLabio = new ModificadorDeDriversDeJoint("LabioToLabioMod_General");
			base.StartUnityEvent();
			CorrectChainTransform(correctScale: true);
			for (int i = 0; i < cantidadDePuntos; i++)
			{
				Transform charBoneTargetTransformOfPoint = GetCharBoneTargetTransformOfPoint(i);
				charBoneTargetTransformOfPoint.localScale = Vector3.one;
				charBoneTargetTransformOfPoint.Copy(GetInnerNameProxys(i));
			}
			LoadPuntos();
			StartPoints();
			LoadRootScaleChager();
			FixPoints();
			m_colliders = currentChildColliders;
			m_EstadoDePuntos.posicionesLocalesIniciales.Actializar();
		}

		private string GetOutterName(int index)
		{
			return index switch
			{
				0 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutUp, 
				1 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutUp_L, 
				2 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutSide_L, 
				3 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutDown_L, 
				4 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutDown, 
				5 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutDown_R, 
				6 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutSide_R, 
				7 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioOutUp_R, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		private string GetInnerName(int index)
		{
			return index switch
			{
				0 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInUp, 
				1 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInUp_L, 
				2 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInSide_L, 
				3 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInDown_L, 
				4 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInDown, 
				5 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInDown_R, 
				6 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInSide_R, 
				7 => MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInUp_R, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		private string GetInnerNameProxys(int index)
		{
			return index switch
			{
				0 => "PHYSCIS_" + MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInUp, 
				1 => "PHYSCIS_" + MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInUp_L, 
				2 => "PHYSCIS_" + MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInSide_L, 
				3 => "PHYSCIS_" + MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInDown_L, 
				4 => "PHYSCIS_" + MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInDown, 
				5 => "PHYSCIS_" + MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInDown_R, 
				6 => "PHYSCIS_" + MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInSide_R, 
				7 => "PHYSCIS_" + MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabioInUp_R, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		protected override void OnRootScaleChanged(object target)
		{
			base.OnRootScaleChanged(target);
			FixPoints();
		}

		public sealed override void OnUpdateEvent2()
		{
		}

		public sealed override void OnUpdateEvent6()
		{
			m_worldScale = base.transform.lossyScale.Escala();
			float penetrationAnchuraW = ((!m_BocaHole.isPenetrated) ? 0f : Mathf.InverseLerp(0.001f, 0.006f, GetMaxAnchuraLimpiaLocal()));
			colliderConfig.UpdateRadiusMod(penetrationAnchuraW, smooth: true);
		}

		public float GetMaxAnchuraLimpiaLocal()
		{
			return m_BocaHole.estadoDePuntos.actualLocal.maxLimpiaLocalHole * m_BocaHole.worldHoleScale / m_worldScale;
		}

		protected override Transform GetCharBoneTargetTransformOfPoint(int index)
		{
			return m_boneRoot.FindDeepChild(GetInnerName(index));
		}

		protected override Transform GetJointTransformOfPoint(int index)
		{
			return m_boneRoot.FindDeepChild(GetOutterName(index));
		}

		protected override Transform GetTargetBodyTransformOfPoint(int index)
		{
			return m_boneRoot.FindDeepChild(GetInnerNameProxys(index));
		}

		protected override void CustomizarPunto(LabioPoint punto, int index)
		{
			base.CustomizarPunto(punto, index);
			punto.colliderConfig = colliderConfig;
			float toleranceMod = index switch
			{
				0 => 0.33f, 
				1 => 0.16f, 
				2 => 0.1f, 
				3 => 0.1f, 
				4 => 0.33f, 
				5 => 0.1f, 
				6 => 0.1f, 
				7 => 0.16f, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
			punto.configuracion = (LabioPoint.Configuracion)punto.configuracion.Clone();
			punto.configuracion.limitacionDeMotionConfig = punto.configuracion.limitacionDeMotionConfig.Copia();
			for (int i = 0; i < punto.configuracion.limitacionDeMotionConfig.limitaciones.Count; i++)
			{
				LimitarPolaridadDeAxis.Configuracion configuracion = punto.configuracion.limitacionDeMotionConfig.limitaciones[i];
				if (configuracion.axisPolarizado == AxisPolarizado.yNegative || configuracion.axisPolarizado == AxisPolarizado.yPositive)
				{
					configuracion.toleranceMod = toleranceMod;
				}
			}
		}

		protected override void AfterStartPoint(LabioPoint point)
		{
			base.AfterStartPoint(point);
			int num = base.indexDePuntoNombre[point.jointTransform.name];
			string guiaNameForward;
			string guiaNameEdge;
			switch (num)
			{
			case 0:
				guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioUp;
				guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioUp_Edge;
				break;
			case 1:
				guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioUp_L;
				guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioUp_L_Edge;
				break;
			case 2:
				guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labionSide_L;
				guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labionSide_L_Edge;
				break;
			case 3:
				guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioDown_L;
				guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioDown_L_Edge;
				break;
			case 4:
				guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioDown;
				guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioDown_Edge;
				break;
			case 5:
				guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioDown_R;
				guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioDown_R_Edge;
				break;
			case 6:
				guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labionSide_R;
				guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labionSide_R_Edge;
				break;
			case 7:
				guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioUp_R;
				guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.labioUp_R_Edge;
				break;
			default:
				throw new ArgumentOutOfRangeException(num.ToString());
			}
			point.InitCollider(GetInnerName(num), guiaNameForward, guiaNameEdge);
		}

		protected override void OnPuntosLoaded()
		{
			base.OnPuntosLoaded();
			if (m_usarLabioToLabio)
			{
				AddLabioToLabio(base.puntos[2], base.puntos[1]);
				AddLabioToLabio(base.puntos[2], base.puntos[3]);
				AddLabioToLabio(base.puntos[6], base.puntos[7]);
				AddLabioToLabio(base.puntos[6], base.puntos[5]);
				AddLabioToLabio(base.puntos[1], base.puntos[0]);
				AddLabioToLabio(base.puntos[3], base.puntos[4]);
				AddLabioToLabio(base.puntos[7], base.puntos[0]);
				AddLabioToLabio(base.puntos[5], base.puntos[4]);
			}
		}

		private void AddLabioToLabio(LabioPoint punto, LabioPoint targetPunto)
		{
			LabioToLabioJoint labioToLabioJoint = punto.targetBodyTransform.gameObject.AddComponent<LabioToLabioJoint>();
			labioToLabioJoint.configuraciones = labioToLabioJointConfig;
			labioToLabioJoint.SetConnectedBody(targetPunto, punto, base.indexDePuntoNombre[punto.jointTransform.name], m_suavizadorDeLabioToLabio);
			m_labioToLabios.Add(labioToLabioJoint);
		}

		protected override void OnPuntosStarted()
		{
			base.OnPuntosStarted();
			if (m_usarLabioToLabio)
			{
				for (int i = 0; i < m_labioToLabios.Count; i++)
				{
					m_labioToLabios[i].ManualStart();
				}
			}
		}

		protected override void OnJointsFixed()
		{
			base.OnJointsFixed();
			if (m_usarLabioToLabio)
			{
				for (int i = 0; i < m_labioToLabios.Count; i++)
				{
					m_labioToLabios[i].FixAdmins();
				}
			}
		}
	}
}
