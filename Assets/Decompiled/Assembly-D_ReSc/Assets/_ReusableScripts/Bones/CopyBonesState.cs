using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.Bones
{
	public sealed class CopyBonesState : AplicableBehaviour
	{
		public bool ignoreSelf;

		public bool copyPosition = true;

		public bool copyRotation = true;

		public bool copyScale = true;

		public Transform sourceRoot;

		public Transform targetRoot;

		public void Copy()
		{
			Copy(sourceRoot, targetRoot, esRoot: true, isDirectChildOfRoot: false);
		}

		private void Copy(Transform source, Transform target, bool esRoot, bool isDirectChildOfRoot)
		{
			if ((!ignoreSelf || !(target == targetRoot)) && source.name == target.name)
			{
				if (copyPosition)
				{
					if (esRoot || (isDirectChildOfRoot && ignoreSelf))
					{
						target.position = source.position;
					}
					else
					{
						target.localPosition = source.localPosition;
					}
				}
				if (copyRotation)
				{
					if (esRoot || (isDirectChildOfRoot && ignoreSelf))
					{
						target.rotation = source.rotation;
					}
					else
					{
						target.localRotation = source.localRotation;
					}
				}
				if (copyScale)
				{
					if (esRoot || (isDirectChildOfRoot && ignoreSelf))
					{
						target.localScale = source.lossyScale;
					}
					else
					{
						target.localScale = source.localScale;
					}
				}
			}
			foreach (Transform item in source)
			{
				Transform transform2 = target.Find(item.name);
				if (!(transform2 == null))
				{
					Copy(item, transform2, esRoot: false, target == targetRoot);
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Copiar"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			TValleEditorTools.SaveUndo(base.transform.GetComponentsInChildren<Transform>(includeInactive: true).Cast<Object>().ToArray(), "Deshacer copia de estado de bones");
			Copy();
		}
	}
}
