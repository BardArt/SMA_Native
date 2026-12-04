using System;
using Assets.Scripts.MeshCalcules;
using Kalagaan;
using UnityEngine;

namespace Assets.Productos.Juegos.Scripts.BeachGirl.MeshCalcules.VertExmotions
{
	[RequireComponent(typeof(IUnmaganedWorkingMesh))]
	[RequireComponent(typeof(VertExmotionBase))]
	public class FromVertExmotionMeshInstanceToWorkingMesh : CustomMonobehaviour
	{
		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			IUnmaganedWorkingMesh component = GetComponent<IUnmaganedWorkingMesh>();
			VertExmotionBase component2 = GetComponent<VertExmotionBase>();
			if (component.isInitiated)
			{
				throw new InvalidOperationException();
			}
			if (!component2.m_meshCopy)
			{
				throw new NotSupportedException();
			}
			component.SetWorkingMesh(component2.m_mesh);
		}
	}
}
