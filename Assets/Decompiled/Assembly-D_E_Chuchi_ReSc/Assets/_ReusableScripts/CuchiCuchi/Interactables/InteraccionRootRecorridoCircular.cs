using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables
{
	public class InteraccionRootRecorridoCircular : PuntosGuiasRecorridoCircular
	{
		public Transform targetTransform;

		public event Action transformUpdated;

		public override void UpdateTargetTransform()
		{
			if (targetTransform != null)
			{
				targetTransform.SetPositionAndRotation(base.currentProyectedPoint, Quaternion.LookRotation(base.currentTangent, base.currentCrossTangent));
				this.transformUpdated?.Invoke();
			}
		}

		protected override void OnDrawGizmosSelected()
		{
			base.OnDrawGizmosSelected();
			Gizmos.color = Color.red;
			if (targetTransform != null)
			{
				Gizmos.DrawSphere(targetTransform.position, 0.005f);
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Init TEST"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			if (!base.isStared)
			{
				Init(config, (Transform[])null);
			}
			else
			{
				ReInitCurvas();
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Start TEST"
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			StartRecorrido();
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Stop TEST"
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			StopRecorrido();
		}
	}
}
