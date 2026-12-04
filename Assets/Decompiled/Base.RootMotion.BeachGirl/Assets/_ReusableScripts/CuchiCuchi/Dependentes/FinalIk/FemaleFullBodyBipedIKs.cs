using System;
using System.Collections.Generic;
using Assets.Base.RootMotion.BeachGirl.Runtime;
using RootMotion;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class FemaleFullBodyBipedIKs : AplicableBehaviour, IFemaleFullBodyBipedIKs
	{
		[SerializeField]
		private int m_cantidadDePAsadasParaLayer0 = 2;

		[SerializeField]
		private int m_cantidadDePAsadasParaLayer1 = 2;

		[SerializeField]
		private int m_cantidadDePAsadasParaOtrosLayers = 2;

		private IIKUpdater m_updater;

		[SerializeField]
		private FullBodyBipedIK m_primarioA;

		[SerializeField]
		private FullBodyBipedIK m_primarioB;

		[SerializeField]
		private FullBodyBipedIK m_segundarioA;

		[SerializeField]
		private FullBodyBipedIK m_segundarioB;

		[SerializeField]
		private FullBodyBipedIK m_terciario;

		[SerializeField]
		private FullBodyBipedIK m_user;

		[ReadOnlyUI]
		[SerializeField]
		private FullBodyBipedIK m_0;

		[ReadOnlyUI]
		[SerializeField]
		private FullBodyBipedIK m_1;

		[ReadOnlyUI]
		[SerializeField]
		private FullBodyBipedIK m_2;

		[ReadOnlyUI]
		[SerializeField]
		private FullBodyBipedIK m_3;

		[ReadOnlyUI]
		[SerializeField]
		private FullBodyBipedIK m_4;

		[Obsolete("", true)]
		private FullBodyBipedIK m_primario;

		[Obsolete("", true)]
		private FullBodyBipedIK m_segundario;

		[Obsolete("", true)]
		private FullBodyBipedIK m_cuaternario;

		[SerializeField]
		[ReadOnlyUI]
		private List<FullBodyBipedIK> m_iks = new List<FullBodyBipedIK>();

		[SerializeField]
		[ReadOnlyUI]
		private List<FullBodyBipedIK> m_primarios = new List<FullBodyBipedIK>();

		[SerializeField]
		[ReadOnlyUI]
		private List<FullBodyBipedIK> m_segundarios = new List<FullBodyBipedIK>();

		[SerializeField]
		[ReadOnlyUI]
		private List<FullBodyBipedIK> m_terciarios = new List<FullBodyBipedIK>();

		public int cantidadDeIKs => 6;

		public int cantidadDeLayers => 4;

		[Obsolete("", true)]
		public List<FullBodyBipedIK> fullBodyBipedIKs
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		[Obsolete("", true)]
		public FullBodyBipedIK currentPrimario => m_primario;

		[Obsolete("", true)]
		public FullBodyBipedIK currentSegundario => m_segundario;

		[Obsolete("", true)]
		public FullBodyBipedIK terciario => m_terciario;

		[Obsolete("", true)]
		public FullBodyBipedIK cuaternario => m_cuaternario;

		public FullBodyBipedIK user => m_user;

		public IReadOnlyList<FullBodyBipedIK> allFullBodyBipedIKs
		{
			get
			{
				InitFullBodyBipedIKsList();
				return m_iks;
			}
		}

		public IReadOnlyList<FullBodyBipedIK> primarios
		{
			get
			{
				InitFullBodyBipedIKsList();
				return m_primarios;
			}
		}

		public IReadOnlyList<FullBodyBipedIK> segundarios
		{
			get
			{
				InitFullBodyBipedIKsList();
				return m_segundarios;
			}
		}

		public IReadOnlyList<FullBodyBipedIK> terciarios
		{
			get
			{
				InitFullBodyBipedIKsList();
				return m_terciarios;
			}
		}

		private void InitFullBodyBipedIKsList()
		{
			if (!base.isAwaken)
			{
				CheckFullBodyBipedIKs();
			}
			if (m_iks == null)
			{
				m_iks = new List<FullBodyBipedIK>();
			}
			if (m_iks.Count == 0)
			{
				m_iks.Add(m_0);
				m_iks.Add(m_1);
				m_iks.Add(m_2);
				m_iks.Add(m_3);
				m_iks.Add(m_4);
				m_iks.Add(m_user);
			}
			if (m_primarios == null)
			{
				m_primarios = new List<FullBodyBipedIK>();
			}
			if (m_primarios.Count == 0)
			{
				m_primarios.Add(m_0);
				m_primarios.Add(m_1);
			}
			if (m_segundarios == null)
			{
				m_segundarios = new List<FullBodyBipedIK>();
			}
			if (m_segundarios.Count == 0)
			{
				m_segundarios.Add(m_2);
				m_segundarios.Add(m_3);
			}
			if (m_terciarios == null)
			{
				m_terciarios = new List<FullBodyBipedIK>();
			}
			if (m_terciarios.Count == 0)
			{
				m_terciarios.Add(m_4);
			}
		}

		private void CheckFullBodyBipedIKs()
		{
			if (m_primarioA == null)
			{
				throw new ArgumentNullException("m_primarioA", "m_primarioA null reference.");
			}
			if (m_primarioB == null)
			{
				throw new ArgumentNullException("m_primarioB", "m_primarioB null reference.");
			}
			if (m_segundarioA == null)
			{
				throw new ArgumentNullException("m_segundarioA", "m_segundarioA null reference.");
			}
			if (m_segundarioB == null)
			{
				throw new ArgumentNullException("m_segundarioB", "m_segundarioB null reference.");
			}
			if (m_terciario == null)
			{
				throw new ArgumentNullException("m_terciario", "m_terciario null reference.");
			}
			if (m_user == null)
			{
				throw new ArgumentNullException("m_user", "m_user null reference.");
			}
			if (m_0 == null)
			{
				m_0 = m_primarioA;
			}
			if (m_1 == null)
			{
				m_1 = m_primarioB;
			}
			if (m_2 == null)
			{
				m_2 = m_segundarioA;
			}
			if (m_3 == null)
			{
				m_3 = m_segundarioB;
			}
			if (m_4 == null)
			{
				m_4 = m_terciario;
			}
			if (m_0 == m_1)
			{
				m_0 = m_primarioA;
				m_1 = m_primarioB;
			}
			if (m_2 == m_3)
			{
				m_2 = m_segundarioA;
				m_3 = m_segundarioB;
			}
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ICharacter componentInParent = GetComponentInParent<ICharacter>();
			CheckFullBodyBipedIKs();
			InitFullBodyBipedIKsList();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			foreach (FullBodyBipedIK ik in m_iks)
			{
				ik.SetAnimator(componentInParent.bodyAnimator);
			}
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
		}

		public int CantidadDePasadasDeIK(FullBodyBipedIK IK)
		{
			return GetLayerDeIK(IK) switch
			{
				0 => m_cantidadDePAsadasParaLayer0, 
				1 => m_cantidadDePAsadasParaLayer1, 
				_ => m_cantidadDePAsadasParaOtrosLayers, 
			};
		}

		public void SwitchPrimarios()
		{
			CheckFullBodyBipedIKs();
			FullBodyBipedIK previous = m_0;
			m_0 = m_1;
			m_1 = previous;
			m_iks.Clear();
			m_primarios.Clear();
			InitFullBodyBipedIKsList();
		}

		public void SwitchSegundarios()
		{
			CheckFullBodyBipedIKs();
			FullBodyBipedIK previous = m_2;
			m_2 = m_3;
			m_3 = previous;
			m_iks.Clear();
			m_segundarios.Clear();
			InitFullBodyBipedIKsList();
		}

		public void SwitchTerciarios()
		{
			CheckFullBodyBipedIKs();
			m_iks.Clear();
			m_terciarios.Clear();
			InitFullBodyBipedIKsList();
		}

		[Obsolete("", true)]
		public FullBodyBipedIK ObtenerFullBodyBipedIKDePasada(int index)
		{
			try
			{
				return allFullBodyBipedIKs[index];
			}
			catch (Exception innerException)
			{
				throw new InvalidOperationException("index " + index + ", no existe en iks de " + base.name, innerException);
			}
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Update IKs Referencias",
				playTimeVisible = false
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			UpdateIKsReferencias();
		}

		public void UpdateIKsReferencias()
		{
			if (Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			Animator componentEnRoot = this.GetComponentEnRoot<Animator>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			BipedReferences references = null;
			BipedReferences.AutoDetectReferences(ref references, componentEnRoot.transform, new BipedReferences.AutoDetectParams(legsParentInSpine: true, includeEyes: false));
			foreach (FullBodyBipedIK allFullBodyBipedIK in allFullBodyBipedIKs)
			{
				allFullBodyBipedIK.solver.rootNode = IKSolverFullBodyBiped.DetectRootNodeBone(references);
				allFullBodyBipedIK.SetReferences(references, allFullBodyBipedIK.solver.rootNode);
			}
		}

		public FullBodyBipedIK ObtenerCurrentFullBodyBipedIKDeLayer(int layer)
		{
			return layer switch
			{
				0 => m_0, 
				1 => m_2, 
				2 => m_4, 
				_ => throw new ArgumentOutOfRangeException(layer.ToString()), 
			};
		}

		public FullBodyBipedIK ObtenerCurrentFullBodyBipedIKDeID(int id)
		{
			return id switch
			{
				0 => m_primarioA, 
				1 => m_primarioB, 
				2 => m_segundarioA, 
				3 => m_segundarioB, 
				4 => m_terciario, 
				99 => m_user, 
				_ => throw new ArgumentOutOfRangeException(id.ToString()), 
			};
		}

		public IReadOnlyList<FullBodyBipedIK> ObtenerFullBodyBipedIKsDeLayer(int layer)
		{
			return layer switch
			{
				0 => primarios, 
				1 => segundarios, 
				2 => terciarios, 
				_ => throw new ArgumentOutOfRangeException(layer.ToString()), 
			};
		}

		public int GetId(FullBodyBipedIK IK)
		{
			if (IK == m_primarioA)
			{
				return 0;
			}
			if (IK == m_primarioB)
			{
				return 1;
			}
			if (IK == m_segundarioA)
			{
				return 2;
			}
			if (IK == m_segundarioB)
			{
				return 3;
			}
			if (IK == m_terciario)
			{
				return 4;
			}
			if (IK == m_user)
			{
				return 99;
			}
			return -1;
		}

		public int GetLayerDeIK(FullBodyBipedIK IK)
		{
			if (IK == m_primarioA)
			{
				return 0;
			}
			if (IK == m_primarioB)
			{
				return 0;
			}
			if (IK == m_segundarioA)
			{
				return 1;
			}
			if (IK == m_segundarioB)
			{
				return 1;
			}
			if (IK == m_terciario)
			{
				return 2;
			}
			if (IK == m_user)
			{
				return 3;
			}
			return -1;
		}

		public int GetIndexInLayerDeIK(FullBodyBipedIK IK, out bool ultimoDeLayer)
		{
			if (IK == m_0)
			{
				ultimoDeLayer = false;
				return 0;
			}
			if (IK == m_1)
			{
				ultimoDeLayer = true;
				return 1;
			}
			if (IK == m_2)
			{
				ultimoDeLayer = false;
				return 0;
			}
			if (IK == m_3)
			{
				ultimoDeLayer = true;
				return 1;
			}
			if (IK == m_4)
			{
				ultimoDeLayer = true;
				return 0;
			}
			if (IK == m_user)
			{
				ultimoDeLayer = true;
				return 0;
			}
			ultimoDeLayer = true;
			return -1;
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Switch Primarios",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			SwitchPrimarios();
		}
	}
}
