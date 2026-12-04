using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using UnityEngine;

namespace Assets.TValle.IU.Runtime.Drawing
{
	public class GenericUserPanel : GenericUserPanelBase
	{
		public override Transform target => base.transform;

		protected override void Binded()
		{
			target.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = 5;
			});
		}

		protected override void Binding()
		{
		}

		protected override void Cleared()
		{
		}

		protected override void Clearing()
		{
		}
	}
}
