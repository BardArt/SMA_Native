using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Volumenes
{
	[Serializable]
	public class BoxModificable
	{
		private BoxCollider m_collider;

		public ValorFlotante centerX = new ValorFlotante();

		public ValorFlotante centerY = new ValorFlotante();

		public ValorFlotante centerZ = new ValorFlotante();

		public ValorFlotante sizeX = new ValorFlotante();

		public ValorFlotante sizeY = new ValorFlotante();

		public ValorFlotante sizeZ = new ValorFlotante();

		public BoxModificable(BoxCollider collider)
		{
			if (collider == null)
			{
				throw new ArgumentNullException("collider", "collider null reference.");
			}
			m_collider = collider;
			Vector3 size = m_collider.size;
			Vector3 center = m_collider.center;
			sizeX.@base = size.x;
			sizeY.@base = size.y;
			sizeZ.@base = size.z;
			centerX.@base = center.x;
			centerY.@base = center.y;
			centerZ.@base = center.z;
		}

		public void Fix()
		{
			m_collider.size = new Vector3(sizeX.@base, sizeY.@base, sizeZ.@base);
			m_collider.center = new Vector3(centerX.@base, centerY.@base, centerZ.@base);
		}

		public void Actualizar()
		{
			m_collider.size = new Vector3(sizeX.valorMidifcado, sizeY.valorMidifcado, sizeZ.valorMidifcado);
			m_collider.center = new Vector3(centerX.valorMidifcado, centerY.valorMidifcado, centerZ.valorMidifcado);
		}
	}
}
