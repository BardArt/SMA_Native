using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime
{
	public abstract class ModificadorDeVolumenPorShapes : CustomUpdatedMonobehaviourBase
	{
		public abstract class ModificacionInfo
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMainSkins), "fieldsEditor")]
			private string m_skin;

			public float volumenChangeOnShapeMax;

			public bool modificarAltura;

			[NonSerialized]
			private ShapeKey m_shape;

			private SkinnedMeshRenderer m_renderer;

			protected ModificadorDeVolumenPorShapes m_holder;

			public abstract string normbreDeShape { get; }

			public virtual bool isValid
			{
				get
				{
					if (m_renderer != null)
					{
						return !string.IsNullOrEmpty(normbreDeShape);
					}
					return false;
				}
			}

			public void Init(Animator anim, ModificadorDeVolumenPorShapes holder)
			{
				if (holder == null)
				{
					throw new ArgumentNullException("holder", "holder null reference.");
				}
				m_holder = holder;
				if (anim == null)
				{
					throw new ArgumentNullException("anim", "anim null reference.");
				}
				Transform transform = anim.transform.FindDeepChild(MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(m_skin));
				if (transform == null)
				{
					throw new NotSupportedException();
				}
				m_renderer = transform.GetComponent<SkinnedMeshRenderer>();
				if (m_renderer == null)
				{
					throw new NotSupportedException();
				}
				m_shape = new ShapeKey(normbreDeShape);
			}

			public void Destroy()
			{
				Destroyed();
			}

			public void Actualizar()
			{
				float valor = m_shape.GetValor(m_renderer);
				float t = MathfExtension.InverseLerpUnclamped(0f, 100f, valor);
				t = Mathf.LerpUnclamped(1f, volumenChangeOnShapeMax, t);
				if (t == 0f)
				{
					t = 1E-05f;
				}
				Updated(t);
			}

			protected abstract void Destroyed();

			protected abstract void Updated(float mod);
		}

		public abstract IReadOnlyList<ModificacionInfo> infos { get; }

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			foreach (ModificacionInfo info in infos)
			{
				info.Destroy();
			}
		}

		public void Actualizar()
		{
			for (int i = 0; i < infos.Count; i++)
			{
				ModificacionInfo modificacionInfo = infos[i];
				if (modificacionInfo.isValid)
				{
					modificacionInfo.Actualizar();
				}
			}
		}
	}
}
