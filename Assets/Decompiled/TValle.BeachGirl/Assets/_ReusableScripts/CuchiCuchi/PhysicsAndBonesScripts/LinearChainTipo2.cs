using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using Assets._ReusableScripts.PhysicsScripts.JointAdmins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public abstract class LinearChainTipo2<Tpoint, Tconfig> : AplicableBehaviour, ILinearChain, IJointSuavisableV2, IFixableSuavisableJointAdmin, IFixableJointAdmin where Tpoint : RecalculableJoint<Tconfig> where Tconfig : RecalculableJointBase.JointConfiguracion
	{
		public delegate void SettingConfigToPointHandler(Tpoint point, int index, ref Tconfig config, LinearChainTipo2<Tpoint, Tconfig> sender);

		[Header("IJointEstirable")]
		[SerializeField]
		private DriversDeJointModificable m_allPointsDriversDeJointModificable;

		[SerializeField]
		private ModificadorDeDriversDeJoint m_allPointsDriversDeJointMod;

		[Header("LinearChainTipo2")]
		[ReadOnlyUI]
		[SerializeField]
		private EstadoDeCadena m_estado;

		public Tconfig puntosConfig;

		private ScaleChangedBroadcaster m_ScaleChangedBroadcaster;

		private Tpoint m_rootPunto;

		private Dictionary<int, Tpoint> m_puntosExcluyendoRoot = new Dictionary<int, Tpoint>();

		[NonSerialized]
		private List<Tpoint> m_puntosExcluyendoRootList = new List<Tpoint>();

		private Vector3 m_localForward;

		private bool m_wasDisabled;

		public sealed override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforeFixedUpdates3;

		DriversDeJointModificable IJointSuavisableV2.suavisable => m_allPointsDriversDeJointModificable;

		public EstadoDeCadena estado
		{
			get
			{
				return m_estado;
			}
			set
			{
				m_estado = value;
			}
		}

		public abstract int cantidadDePuntos { get; }

		public abstract Transform puntoBaseTransform { get; }

		public Tpoint last => this[cantidadDePuntos - 1];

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

		public Tpoint rootPunto => m_rootPunto;

		public Tpoint this[int index]
		{
			get
			{
				if (index == -1)
				{
					return m_rootPunto;
				}
				if (m_puntosExcluyendoRoot.ContainsKey(index))
				{
					return m_puntosExcluyendoRoot[index];
				}
				return null;
			}
		}

		public Vector3 localForward => m_localForward;

		public IReadOnlyList<Tpoint> puntosExcluyendoRootList => m_puntosExcluyendoRootList;

		IReadOnlyList<RecalculableJointBase> ILinearChain.puntosExcluyendoRootList => m_puntosExcluyendoRootList;

		public event SettingConfigToPointHandler onSettingConfigToPoint;

		public event Action<LinearChainTipo2<Tpoint, Tconfig>> pointsStared;

		public event Action<LinearChainTipo2<Tpoint, Tconfig>> jointsFixing;

		public event Action<LinearChainTipo2<Tpoint, Tconfig>> jointsFixed;

		public event Action<LinearChainTipo2<Tpoint, Tconfig>> scaleChanged;

		void IFixableJointAdmin.Fix()
		{
			if (!base.isDestroyed)
			{
				m_rootPunto.suavizaciones?.Fix();
				for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
				{
					m_puntosExcluyendoRootList[i].suavizaciones?.Fix();
				}
			}
		}

		void IFixableSuavisableJointAdmin.FixSuavizacion()
		{
			if (!base.isDestroyed)
			{
				m_rootPunto.suavizaciones?.FixSuavizacion();
				for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
				{
					m_puntosExcluyendoRootList[i].suavizaciones?.FixSuavizacion();
				}
			}
		}

		private void OnStartJointEstirable()
		{
			m_allPointsDriversDeJointModificable = new DriversDeJointModificable(this);
			m_allPointsDriversDeJointMod = new ModificadorDeDriversDeJoint("AllLinearChainTipo2PointsDriversDeJointMod");
			m_rootPunto.suavizaciones?.suavisable.TryAddModificador(m_allPointsDriversDeJointMod);
			for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
			{
				m_puntosExcluyendoRootList[i].suavizaciones?.suavisable.TryAddModificador(m_allPointsDriversDeJointMod);
			}
		}

		private void UpdateJointEstirable()
		{
			ModificadorDeDriversDeJoint.Data valor = ModificadorDeDriversDeJoint.Data.TodoAValor(1f);
			if (m_allPointsDriversDeJointModificable.Count > 0)
			{
				m_allPointsDriversDeJointModificable.ModificarValor(ref valor);
			}
			if (!valor.IgualA(m_allPointsDriversDeJointMod))
			{
				m_allPointsDriversDeJointMod.Override(ref valor);
				((IFixableSuavisableJointAdmin)this).FixSuavizacion();
			}
		}

		private void OnDestroyJointEstirable()
		{
			m_rootPunto?.suavizaciones?.suavisable?.RemoverModificador(m_allPointsDriversDeJointMod.id);
			for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
			{
				(m_puntosExcluyendoRootList[i]?.suavizaciones)?.suavisable?.RemoverModificador(m_allPointsDriversDeJointMod.id);
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_wasDisabled = true;
		}

		protected sealed override void AfterStartUnityEvent()
		{
			base.AfterStartUnityEvent();
			OnStartJointEstirable();
		}

		public sealed override void OnUpdateEvent1()
		{
			if (m_wasDisabled)
			{
				FixPointsEnOrdenAsc();
				m_wasDisabled = false;
			}
			UpdateJointEstirable();
		}

		public Tpoint ObtenerPuntoDeConnectedBody(Rigidbody rb)
		{
			if (m_rootPunto?.joint.connectedBody == rb)
			{
				return m_rootPunto;
			}
			for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
			{
				Tpoint val = m_puntosExcluyendoRootList[i];
				if (val.joint.connectedBody == rb)
				{
					return val;
				}
			}
			return null;
		}

		public void EjecutarEnOrdenAsc(Action<Tpoint> accion)
		{
			if (m_rootPunto != null)
			{
				accion(m_rootPunto);
			}
			for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
			{
				Tpoint obj = m_puntosExcluyendoRootList[i];
				accion(obj);
			}
		}

		public virtual Tpoint FindByNamePoint(string name)
		{
			if (m_rootPunto != null && m_rootPunto.targetBodyTransform.name == name)
			{
				return m_rootPunto;
			}
			for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
			{
				Tpoint val = m_puntosExcluyendoRootList[i];
				if (val.targetBodyTransform.name == name)
				{
					return val;
				}
			}
			return null;
		}

		public void FixPointsEnOrdenAsc()
		{
			FixingPointsEnOrdenAsc();
			this.jointsFixing?.Invoke(this);
			m_localForward = Vector3.Cross(puntosConfig.jointAxisAdmin.localRightAxis.normalized, puntosConfig.jointAxisAdmin.localUpAxis.normalized).normalized;
			m_rootPunto?.FixAdmins();
			for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
			{
				m_puntosExcluyendoRootList[i].FixAdmins();
			}
			this.jointsFixed?.Invoke(this);
		}

		protected virtual void FixingPointsEnOrdenAsc()
		{
		}

		public Dictionary<int, Tpoint> ObtenerPuntos()
		{
			Dictionary<int, Tpoint> dictionary = new Dictionary<int, Tpoint>(m_puntosExcluyendoRoot.Count + 1);
			if (m_rootPunto != null)
			{
				dictionary.Add(-1, m_rootPunto);
			}
			foreach (KeyValuePair<int, Tpoint> item in m_puntosExcluyendoRoot)
			{
				dictionary.Add(item.Key, item.Value);
			}
			return dictionary;
		}

		public void CorrectChainTransform(bool correctScale)
		{
			if (!(base.transform == puntoBaseTransform))
			{
				if (base.transform.parent.lossyScale != Vector3.one)
				{
					throw new InvalidOperationException("la escala de la linear chain debe ser vector one.");
				}
				base.transform.position = puntoBaseTransform.position;
				base.transform.rotation = puntoBaseTransform.rotation;
				if (correctScale)
				{
					base.transform.localScale = puntoBaseTransform.lossyScale;
				}
			}
		}

		public void CorrectChainTransformScale()
		{
			base.transform.localScale = puntoBaseTransform.lossyScale;
		}

		protected void LoadRootScaleChager()
		{
			m_ScaleChangedBroadcaster = this.GetComponentNotNull<ScaleChangedBroadcaster>();
			m_ScaleChangedBroadcaster.AddTarget(puntoBaseTransform);
			m_ScaleChangedBroadcaster.updateEvent = GlobalUpdater.UpdateType.fixedUpdate3;
			m_ScaleChangedBroadcaster.ScaleChanged += onRootScaleChanged;
		}

		protected void StartRootScaleChager()
		{
			if ((bool)m_ScaleChangedBroadcaster && !m_ScaleChangedBroadcaster.isStared)
			{
				m_ScaleChangedBroadcaster.ManualStart();
			}
		}

		protected void onRootScaleChanged(object target)
		{
			OnRootScaleChanged(target);
			this.scaleChanged?.Invoke(this);
		}

		protected virtual void OnRootScaleChanged(object target)
		{
		}

		protected virtual void LoadPuntos()
		{
			Transform targetBodyTransformOfRootPoint = GetTargetBodyTransformOfRootPoint();
			if (targetBodyTransformOfRootPoint != null)
			{
				m_rootPunto = GetPoint(-1, puntoBaseTransform, targetBodyTransformOfRootPoint);
				m_rootPunto.SetManualStart();
				m_rootPunto.scalerBone = puntoBaseTransform;
				CustomizarPuntoRoot(m_rootPunto);
			}
			for (int i = 0; i < cantidadDePuntos; i++)
			{
				Tpoint val = LoadPunto(i);
				CustomizarPunto(val, i);
				m_puntosExcluyendoRoot.Add(i, val);
				m_puntosExcluyendoRootList.Add(val);
				val.SetManualStart();
			}
			this.onSettingConfigToPoint = null;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			OnDestroyJointEstirable();
			if (!quitting && m_ScaleChangedBroadcaster != null)
			{
				m_ScaleChangedBroadcaster.ScaleChanged -= onRootScaleChanged;
			}
		}

		protected void StartPoints()
		{
			m_rootPunto?.ManualStart();
			for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
			{
				m_puntosExcluyendoRootList[i].ManualStart();
			}
			if (m_rootPunto != null)
			{
				AfterStartPoint(m_rootPunto);
			}
			for (int j = 0; j < m_puntosExcluyendoRootList.Count; j++)
			{
				Tpoint point = m_puntosExcluyendoRootList[j];
				AfterStartPoint(point);
			}
			this.pointsStared?.Invoke(this);
			this.pointsStared = null;
		}

		public void ObtenerModificadores(string id, List<ModificadorDeDriversDeJoint> resultado, bool incluirRoot)
		{
			if (incluirRoot && m_rootPunto != null)
			{
				resultado.Add(m_rootPunto.suavizaciones.suavisable.AddModificador(id));
			}
			for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
			{
				Tpoint val = m_puntosExcluyendoRootList[i];
				resultado.Add(val.suavizaciones.suavisable.AddModificador(id));
			}
		}

		protected virtual void AfterStartPoint(Tpoint point)
		{
		}

		protected virtual Tpoint LoadPunto(int index)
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
			Tpoint point = GetPoint(index, jointTransformOfPoint, targetBodyTransformOfPoint);
			point.scalerBone = charBoneTargetTransformOfPoint;
			return point;
		}

		protected virtual Tpoint GetPoint(int index, Transform jointTransform, Transform targetTransform)
		{
			Tpoint val = jointTransform.gameObject.AddComponent<Tpoint>();
			Tconfig config = puntosConfig;
			this.onSettingConfigToPoint?.Invoke(val, index, ref config, this);
			val.configuracion = config;
			val.jointTransform = jointTransform;
			val.targetBodyTransform = targetTransform;
			return val;
		}

		protected abstract Transform GetTargetBodyTransformOfRootPoint();

		protected abstract Transform GetJointTransformOfPoint(int index);

		protected abstract Transform GetTargetBodyTransformOfPoint(int index);

		protected abstract Transform GetCharBoneTargetTransformOfPoint(int index);

		protected virtual void CustomizarPunto(Tpoint punto, int index)
		{
		}

		protected virtual void CustomizarPuntoRoot(Tpoint punto)
		{
		}

		void ILinearChain.FixEnOrdenAsc()
		{
			FixPointsEnOrdenAsc();
		}

		public void KillForces()
		{
			m_rootPunto?.KillForces();
			for (int i = 0; i < m_puntosExcluyendoRootList.Count; i++)
			{
				m_puntosExcluyendoRootList[i].KillForces();
			}
		}
	}
}
