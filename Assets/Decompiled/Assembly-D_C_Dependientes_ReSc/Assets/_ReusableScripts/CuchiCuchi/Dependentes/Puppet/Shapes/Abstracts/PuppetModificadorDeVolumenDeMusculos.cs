using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Volumenes;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Shapes.Abstracts
{
	public abstract class PuppetModificadorDeVolumenDeMusculos : ModificadorDeVolumenPorShapes
	{
		public abstract class ModificacionDeParteInfo : ModificacionInfo
		{
			public class BoxMods
			{
				public ModificadorDeFloat sizeX;

				public ModificadorDeFloat sizeY;

				public ModificadorDeFloat sizeZ;

				public void Remover()
				{
					sizeX?.TryRemoverDeOwner();
					sizeY?.TryRemoverDeOwner();
					sizeZ?.TryRemoverDeOwner();
				}
			}

			public class SphereMods
			{
				public ModificadorDeFloat radius;

				public void Remover()
				{
					radius?.TryRemoverDeOwner();
				}
			}

			public class CapsuleMods
			{
				public ModificadorDeFloat radius;

				public ModificadorDeFloat height;

				public void Remover()
				{
					radius?.TryRemoverDeOwner();
					height?.TryRemoverDeOwner();
				}
			}

			public PuppetParte para;

			protected RootBone m_rootBone;

			private IModificableDeVolumenDeMusculo m_modificable;

			protected BoxMods m_BoxMods;

			protected SphereMods m_SphereMods;

			protected CapsuleMods m_CapsuleMods;

			public override bool isValid
			{
				get
				{
					if (base.isValid && m_modificable != null)
					{
						return m_rootBone != null;
					}
					return false;
				}
			}

			public void Init(Animator anim, IModificableDeVolumenDeMusculo modificable, PuppetModificadorDeVolumenDeMusculos holder)
			{
				m_rootBone = modificable?.muscle?.target?.GetComponentInParent<RootBone>();
				if (m_rootBone == null)
				{
					throw new ArgumentNullException("m_rootBone", "m_rootBone null reference.");
				}
				if (modificable == null)
				{
					throw new ArgumentNullException("modificable", "modificable null reference.");
				}
				m_modificable = modificable;
				Init(anim, holder);
				if (m_modificable.boxModificable != null)
				{
					m_BoxMods = new BoxMods();
					m_BoxMods.sizeX = m_modificable.boxModificable.sizeX.modificable.ObtenerModificadorNotNull(m_holder.name + normbreDeShape);
					m_BoxMods.sizeY = m_modificable.boxModificable.sizeY.modificable.ObtenerModificadorNotNull(m_holder.name + normbreDeShape);
					m_BoxMods.sizeZ = m_modificable.boxModificable.sizeZ.modificable.ObtenerModificadorNotNull(m_holder.name + normbreDeShape);
				}
				if (m_modificable.sphereModificable != null)
				{
					m_SphereMods = new SphereMods();
					m_SphereMods.radius = m_modificable.sphereModificable.radius.modificable.ObtenerModificadorNotNull(m_holder.name + normbreDeShape);
				}
				if (m_modificable.capsuleModificable != null)
				{
					m_CapsuleMods = new CapsuleMods();
					m_CapsuleMods.radius = m_modificable.capsuleModificable.radius.modificable.ObtenerModificadorNotNull(m_holder.name + normbreDeShape);
					m_CapsuleMods.height = m_modificable.capsuleModificable.height.modificable.ObtenerModificadorNotNull(m_holder.name + normbreDeShape);
				}
			}

			protected override void Updated(float mod)
			{
				if (m_BoxMods != null)
				{
					if (modificarAltura)
					{
						m_BoxMods.sizeX.valor.valor = mod;
						m_BoxMods.sizeY.valor.valor = mod;
						m_BoxMods.sizeZ.valor.valor = mod;
					}
					else if (m_rootBone != null)
					{
						if (m_rootBone.forwardAxis != RootBone.ForwardAxis.x)
						{
							m_BoxMods.sizeX.valor.valor = mod;
						}
						if (m_rootBone.forwardAxis != RootBone.ForwardAxis.y)
						{
							m_BoxMods.sizeY.valor.valor = mod;
						}
						if (m_rootBone.forwardAxis != RootBone.ForwardAxis.z)
						{
							m_BoxMods.sizeZ.valor.valor = mod;
						}
					}
				}
				if (m_CapsuleMods != null)
				{
					m_CapsuleMods.radius.valor.valor = mod;
					if (modificarAltura)
					{
						m_CapsuleMods.height.valor.valor = mod;
					}
				}
				if (m_SphereMods != null)
				{
					m_SphereMods.radius.valor.valor = mod;
				}
			}

			protected override void Destroyed()
			{
				m_BoxMods?.Remover();
				m_SphereMods?.Remover();
				m_CapsuleMods?.Remover();
			}
		}

		[Serializable]
		public class Modificales
		{
			[SerializeField]
			private List<UnityEngine.Object> m_listDebug = new List<UnityEngine.Object>();

			private List<IModificableDeVolumenDeMusculo> m_list = new List<IModificableDeVolumenDeMusculo>();

			public IModificableDeVolumenDeMusculo cadera;

			public IModificableDeVolumenDeMusculo spine1;

			public IModificableDeVolumenDeMusculo spine2;

			public IModificableDeVolumenDeMusculo head;

			public IModificableDeVolumenDeMusculo brazoL;

			public IModificableDeVolumenDeMusculo brazoR;

			public IModificableDeVolumenDeMusculo anteBrazoL;

			public IModificableDeVolumenDeMusculo anteBrazoR;

			public IModificableDeVolumenDeMusculo manoL;

			public IModificableDeVolumenDeMusculo manoR;

			public IModificableDeVolumenDeMusculo piernaL;

			public IModificableDeVolumenDeMusculo piernaR;

			public IModificableDeVolumenDeMusculo canillaL;

			public IModificableDeVolumenDeMusculo canillaR;

			public IModificableDeVolumenDeMusculo pieL;

			public IModificableDeVolumenDeMusculo pieR;

			public IModificableDeVolumenDeMusculo neck;

			public IModificableDeVolumenDeMusculo hombroL;

			public IModificableDeVolumenDeMusculo hombroR;

			public IReadOnlyList<IModificableDeVolumenDeMusculo> list => m_list;

			public void Add(IModificableDeVolumenDeMusculo item)
			{
				m_list.Add(item);
			}
		}

		[SerializeField]
		private Modificales m_Modificales = new Modificales();

		private PuppetMaster m_PuppetMaster;

		private PuppetPartes m_PuppetPartes;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_PuppetMaster = this.GetComponentEnRoot<PuppetMaster>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
			m_PuppetPartes = this.GetComponentEnRoot<PuppetPartes>();
			if (m_PuppetPartes == null)
			{
				throw new ArgumentNullException("m_PuppetPartes", "m_PuppetPartes null reference.");
			}
			if (!m_PuppetMaster.initiated || !m_PuppetPartes.isStared)
			{
				throw new NotSupportedException();
			}
			m_Modificales.cadera = m_PuppetPartes.partes.cadera.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.cadera);
			m_Modificales.spine1 = m_PuppetPartes.partes.spine1.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.spine1);
			m_Modificales.spine2 = m_PuppetPartes.partes.spine2.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.spine2);
			m_Modificales.head = m_PuppetPartes.partes.head.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.head);
			m_Modificales.brazoL = m_PuppetPartes.partes.brazoL.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.brazoL);
			m_Modificales.brazoR = m_PuppetPartes.partes.brazoR.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.brazoR);
			m_Modificales.anteBrazoL = m_PuppetPartes.partes.anteBrazoL.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.anteBrazoL);
			m_Modificales.anteBrazoR = m_PuppetPartes.partes.anteBrazoR.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.anteBrazoR);
			m_Modificales.manoL = m_PuppetPartes.partes.manoL.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.manoL);
			m_Modificales.manoR = m_PuppetPartes.partes.manoR.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.manoR);
			m_Modificales.piernaL = m_PuppetPartes.partes.piernaL.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.piernaL);
			m_Modificales.piernaR = m_PuppetPartes.partes.piernaR.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.piernaR);
			m_Modificales.canillaL = m_PuppetPartes.partes.canillaL.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.canillaL);
			m_Modificales.canillaR = m_PuppetPartes.partes.canillaR.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.canillaR);
			m_Modificales.pieL = m_PuppetPartes.partes.pieL.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.pieL);
			m_Modificales.pieR = m_PuppetPartes.partes.pieR.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			m_Modificales.Add(m_Modificales.pieR);
			m_Modificales.neck = m_PuppetPartes.partes.neck?.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			if (m_Modificales.neck != null)
			{
				m_Modificales.Add(m_Modificales.neck);
			}
			m_Modificales.hombroL = m_PuppetPartes.partes.hombroL?.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			if (m_Modificales.hombroL != null)
			{
				m_Modificales.Add(m_Modificales.hombroL);
			}
			m_Modificales.hombroR = m_PuppetPartes.partes.hombroR?.GetComponentInChildren<IModificableDeVolumenDeMusculo>();
			if (m_Modificales.hombroR != null)
			{
				m_Modificales.Add(m_Modificales.hombroR);
			}
			foreach (ModificacionDeParteInfo info in infos)
			{
				IModificableDeVolumenDeMusculo modificable = ModificableDeParte(info.para);
				info.Init(m_PuppetMaster.targetAnimator, modificable, this);
				if (!info.isValid)
				{
					Debug.LogError("ModificacionDeParteInfo no es valida.");
				}
			}
		}

		protected IModificableDeVolumenDeMusculo ModificableDeParte(PuppetParte parteEnum)
		{
			return parteEnum switch
			{
				PuppetParte.cadera => m_Modificales.cadera, 
				PuppetParte.spine1 => m_Modificales.spine1, 
				PuppetParte.spine2 => m_Modificales.spine2, 
				PuppetParte.head => m_Modificales.head, 
				PuppetParte.brazoL => m_Modificales.brazoL, 
				PuppetParte.brazoR => m_Modificales.brazoR, 
				PuppetParte.anteBrazoL => m_Modificales.anteBrazoL, 
				PuppetParte.anteBrazoR => m_Modificales.anteBrazoR, 
				PuppetParte.manoL => m_Modificales.manoL, 
				PuppetParte.manoR => m_Modificales.manoR, 
				PuppetParte.piernaL => m_Modificales.piernaL, 
				PuppetParte.piernaR => m_Modificales.piernaR, 
				PuppetParte.canillaL => m_Modificales.canillaL, 
				PuppetParte.canillaR => m_Modificales.canillaR, 
				PuppetParte.pieL => m_Modificales.pieL, 
				PuppetParte.pieR => m_Modificales.pieR, 
				PuppetParte.neck => m_Modificales.neck, 
				PuppetParte.hombroL => m_Modificales.hombroL, 
				PuppetParte.hombroR => m_Modificales.hombroR, 
				_ => throw new ArgumentOutOfRangeException(parteEnum.ToString()), 
			};
		}
	}
}
