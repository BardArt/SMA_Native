using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.Abstracts
{
	public abstract class LinearBoneChain<Tpoint, Tconfig> : LinearBoneChainBase where Tpoint : RecalculableJoint<Tconfig> where Tconfig : RecalculableJointBase.JointConfiguracion
	{
		public Tconfig puntosConfig;

		private ScaleChangedBroadcaster m_ScaleChangedBroadcaster;

		private List<Tpoint> m_puntos = new List<Tpoint>();

		private Dictionary<string, int> m_indexDePuntoNombre = new Dictionary<string, int>();

		public sealed override IReadOnlyList<RecalculableJointBase> puntosBase => puntos;

		public virtual List<Collider> currentChildColliders
		{
			get
			{
				List<Collider> list = new List<Collider>();
				GetComponentsInChildren(list);
				return list;
			}
		}

		public virtual List<Collider> currentParentColliders
		{
			get
			{
				List<Collider> list = new List<Collider>();
				GetComponentsInParent(includeInactive: false, list);
				return list;
			}
		}

		public Tpoint this[int index]
		{
			get
			{
				if (puntos.ContieneIndexReadOnly(index))
				{
					return puntos[index];
				}
				return null;
			}
		}

		public IReadOnlyList<Tpoint> puntos => m_puntos;

		public IReadOnlyDictionary<string, int> indexDePuntoNombre => m_indexDePuntoNombre;

		public abstract int cantidadDePuntos { get; }

		public abstract Transform boneRoot { get; }

		public event Action<LinearBoneChain<Tpoint, Tconfig>> pointsStared;

		public event Action<LinearBoneChain<Tpoint, Tconfig>> jointsFixing;

		public event Action<LinearBoneChain<Tpoint, Tconfig>> jointsFixed;

		protected abstract Transform GetJointTransformOfPoint(int index);

		protected abstract Transform GetTargetBodyTransformOfPoint(int index);

		protected abstract Transform GetCharBoneTargetTransformOfPoint(int index);

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!quitting && m_ScaleChangedBroadcaster != null)
			{
				m_ScaleChangedBroadcaster.ScaleChanged -= OnRootScaleChanged;
			}
		}

		public Tpoint ObtenerPuntoDeConnectedBody(Rigidbody rb)
		{
			for (int i = 0; i < puntos.Count; i++)
			{
				Tpoint val = puntos[i];
				if (val.joint.connectedBody == rb)
				{
					return val;
				}
			}
			return null;
		}

		public virtual Tpoint FindByNamePoint(string name)
		{
			for (int i = 0; i < puntos.Count; i++)
			{
				Tpoint val = puntos[i];
				if (val.targetBodyTransform.name == name)
				{
					return val;
				}
			}
			return null;
		}

		public void FixPoints()
		{
			this.jointsFixing?.Invoke(this);
			for (int i = 0; i < puntos.Count; i++)
			{
				puntos[i].FixAdmins();
			}
			OnJointsFixed();
			this.jointsFixed?.Invoke(this);
		}

		public void CorrectChainTransform(bool correctScale)
		{
			if (!(base.transform == boneRoot))
			{
				if (base.transform.parent.lossyScale != Vector3.one)
				{
					throw new InvalidOperationException("la escala de la linear chain debe ser vector one.");
				}
				base.transform.position = boneRoot.position;
				base.transform.rotation = boneRoot.rotation;
				if (correctScale)
				{
					base.transform.localScale = boneRoot.lossyScale;
				}
			}
		}

		protected virtual void OnRootScaleChanged(object target)
		{
		}

		public void ObtenerModificadores(string id, List<ModificadorDeDriversDeJoint> resultado)
		{
			for (int i = 0; i < puntos.Count; i++)
			{
				Tpoint val = puntos[i];
				resultado.Add(val.suavizaciones.suavisable.AddModificador(id));
			}
		}

		protected virtual void AfterStartPoint(Tpoint point)
		{
		}

		protected virtual void CustomizarPunto(Tpoint punto, int index)
		{
		}

		public void KillForces()
		{
			for (int i = 0; i < puntos.Count; i++)
			{
				puntos[i].KillForces();
			}
		}

		protected void LoadRootScaleChager()
		{
			m_ScaleChangedBroadcaster = this.GetComponentNotNull<ScaleChangedBroadcaster>();
			m_ScaleChangedBroadcaster.AddTarget(boneRoot);
			m_ScaleChangedBroadcaster.updateEvent = GlobalUpdater.UpdateType.fixedUpdate3;
			m_ScaleChangedBroadcaster.ScaleChanged += OnRootScaleChanged;
		}

		protected virtual Tpoint InstanciarPoint(Transform jointTransform, Transform targetTransform)
		{
			Tpoint val = jointTransform.gameObject.AddComponent<Tpoint>();
			val.configuracion = puntosConfig;
			val.jointTransform = jointTransform;
			val.targetBodyTransform = targetTransform;
			return val;
		}

		protected void LoadPuntos()
		{
			for (int i = 0; i < cantidadDePuntos; i++)
			{
				Tpoint val = LoadPunto(i);
				CustomizarPunto(val, i);
				m_puntos.Add(val);
				m_indexDePuntoNombre.Add(val.jointTransform.name, i);
				val.SetManualStart();
			}
			OnPuntosLoaded();
		}

		protected Tpoint LoadPunto(int index)
		{
			Transform jointTransformOfPoint = GetJointTransformOfPoint(index);
			Transform targetBodyTransformOfPoint = GetTargetBodyTransformOfPoint(index);
			if (jointTransformOfPoint == null)
			{
				throw new ArgumentNullException("JointTransform", "JointTransform null reference.");
			}
			if (targetBodyTransformOfPoint == null)
			{
				throw new ArgumentNullException("TargetTransform", "TargetTransform null reference.");
			}
			Transform charBoneTargetTransformOfPoint = GetCharBoneTargetTransformOfPoint(index);
			Tpoint val = InstanciarPoint(jointTransformOfPoint, targetBodyTransformOfPoint);
			val.scalerBone = charBoneTargetTransformOfPoint;
			return val;
		}

		protected void StartPoints()
		{
			for (int i = 0; i < puntos.Count; i++)
			{
				puntos[i].ManualStart();
			}
			for (int j = 0; j < puntos.Count; j++)
			{
				Tpoint point = puntos[j];
				AfterStartPoint(point);
			}
			OnPuntosStarted();
			this.pointsStared?.Invoke(this);
			this.pointsStared = null;
		}

		protected virtual void OnPuntosLoaded()
		{
		}

		protected virtual void OnPuntosStarted()
		{
		}

		protected virtual void OnJointsFixed()
		{
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar Chain",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			CorrectChainTransform(correctScale: true);
			FixPoints();
			ReSubscribeToGlobalUpdater();
		}
	}
}
