using System.Collections.Generic;

namespace Assets.TValle.BeachGirl
{
	public class PartesDePuppet<T> where T : IPuppetParte
	{
		public List<T> list = new List<T>();

		public T cadera;

		public T spine1;

		public T spine2;

		public T head;

		public T brazoL;

		public T brazoR;

		public T anteBrazoL;

		public T anteBrazoR;

		public T manoL;

		public T manoR;

		public T piernaL;

		public T piernaR;

		public T canillaL;

		public T canillaR;

		public T pieL;

		public T pieR;

		public T neck;

		public T hombroL;

		public T hombroR;
	}
}
