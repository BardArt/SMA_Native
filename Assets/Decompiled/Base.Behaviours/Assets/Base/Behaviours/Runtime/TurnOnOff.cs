using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime
{
	public class TurnOnOff : MonoBehaviour, IActivable
	{
		public bool isTurnOn;

		public Material offMat;

		public Material onMat;

		public Renderer renderer;

		public bool singleMaterial;

		public int matIndex;

		private Material m_currentMat;

		private bool? m_isTurnOnLastState;

		public List<Behaviour> extras = new List<Behaviour>();

		bool IActivable.activado
		{
			get
			{
				return isTurnOn;
			}
			set
			{
				isTurnOn = value;
			}
		}

		private void Start()
		{
			if (renderer == null)
			{
				throw new ArgumentNullException("renderer", "renderer null reference.");
			}
			if (onMat == null)
			{
				throw new ArgumentNullException("onMat", "onMat null reference.");
			}
			if (offMat == null)
			{
				throw new ArgumentNullException("offMat", "offMat null reference.");
			}
		}

		private void Update()
		{
			if (!m_isTurnOnLastState.HasValue || m_isTurnOnLastState.Value != isTurnOn)
			{
				m_isTurnOnLastState = isTurnOn;
				Material material = ((!isTurnOn) ? offMat : onMat);
				if (singleMaterial)
				{
					renderer.sharedMaterial = material;
				}
				else
				{
					Material[] sharedMaterials = renderer.sharedMaterials;
					sharedMaterials[matIndex] = material;
					renderer.sharedMaterials = sharedMaterials;
				}
				for (int i = 0; i < extras.Count; i++)
				{
					extras[i].enabled = isTurnOn;
				}
			}
		}
	}
}
