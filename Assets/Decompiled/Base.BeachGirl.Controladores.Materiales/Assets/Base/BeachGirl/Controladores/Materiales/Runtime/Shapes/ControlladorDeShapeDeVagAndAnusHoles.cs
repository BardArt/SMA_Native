using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.BeachGirl.Controladores.Shapes.Runtime;
using Assets.Base.Controllers;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Mapas;

namespace Assets.Base.BeachGirl.Controladores.Materiales.Runtime.Shapes
{
	public class ControlladorDeShapeDeVagAndAnusHoles : ControlladorDeShapeDeBody
	{
		private string[] m_nombresDeVag;

		private string[] m_nombresDeAnus;

		public IReadOnlyList<string> nombresDeVag => m_nombresDeVag;

		public IReadOnlyList<string> nombresDeAnus => m_nombresDeAnus;

		[Obsolete("", true)]
		protected override void GetTargetShapeKeys(List<string> resultado)
		{
			IMapaDeFemaleVagHoleBlendShapes<string> instance;
			IMapaDeFemaleVAnusHoleBlendShapes<string> mapaDeFemaleVAnusHoleBlendShapes = (IMapaDeFemaleVAnusHoleBlendShapes<string>)(instance = MapaSingleton<MapaDeFemaleBlendShapes>.instance);
			resultado.Add(instance.BODY_VagHole_Contraste_p);
			resultado.Add(instance.BODY_VagHole_Contraste_n);
			resultado.Add(instance.BODY_VagHole_Irregularidad_a);
			resultado.Add(instance.BODY_VagHole_Irregularidad_b);
			resultado.Add(instance.BODY_VagHole_Irregularidad_c);
			resultado.Add(instance.BODY_VagHole_Abierto);
			resultado.Add(instance.BODY_VagHole_Cerrado);
			resultado.Add(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Irregularidad_a);
			resultado.Add(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Irregularidad_b);
			resultado.Add(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Irregularidad_c);
			resultado.Add(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Arrugas);
			resultado.Add(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Irregularidad_d);
			resultado.Add(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Profundidad);
		}

		protected override void InstantiateShapeKeys(List<IShapeKey> resultado)
		{
			IMapaDeFemaleVagHoleBlendShapes<string> instance;
			IMapaDeFemaleVAnusHoleBlendShapes<string> mapaDeFemaleVAnusHoleBlendShapes = (IMapaDeFemaleVAnusHoleBlendShapes<string>)(instance = MapaSingleton<MapaDeFemaleBlendShapes>.instance);
			List<IShapeKey> list = new List<IShapeKey>();
			list.Add(new ShapeKeyPolarizada(instance.BODY_VagHole_Contraste_p, instance.BODY_VagHole_Contraste_n));
			list.Add(new ShapeKey(instance.BODY_VagHole_Irregularidad_a));
			list.Add(new ShapeKey(instance.BODY_VagHole_Irregularidad_b));
			list.Add(new ShapeKey(instance.BODY_VagHole_Irregularidad_c));
			list.Add(new ShapeKey(instance.BODY_VagHole_Abierto));
			list.Add(new ShapeKey(instance.BODY_VagHole_Cerrado));
			List<IShapeKey> list2 = new List<IShapeKey>();
			list2.Add(new ShapeKey(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Irregularidad_a));
			list2.Add(new ShapeKey(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Irregularidad_b));
			list2.Add(new ShapeKey(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Irregularidad_c));
			list2.Add(new ShapeKey(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Arrugas));
			list2.Add(new ShapeKey(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Irregularidad_d));
			list2.Add(new ShapeKey(mapaDeFemaleVAnusHoleBlendShapes.BODY_AnusHole_Profundidad));
			resultado.AddRange(list);
			resultado.AddRange(list2);
			m_nombresDeVag = list.Select((IShapeKey s) => s.nombre).ToArray();
			m_nombresDeAnus = list2.Select((IShapeKey s) => s.nombre).ToArray();
		}

		protected override void OnShapeKeyValoresCreado(ShapeKeyValores valores, IShapeKey shapeKey)
		{
			base.OnShapeKeyValoresCreado(valores, shapeKey);
			valores.range = new ClampRange
			{
				minValue = (shapeKey.polar ? (-100f) : 0f),
				maxValue = 100f
			};
			valores.silenciarAlertaDeRangos = true;
		}
	}
}
