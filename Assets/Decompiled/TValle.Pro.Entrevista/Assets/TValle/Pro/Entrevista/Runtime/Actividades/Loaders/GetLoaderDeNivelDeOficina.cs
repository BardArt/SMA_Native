using System;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders
{
	public static class GetLoaderDeNivelDeOficina
	{
		public static Type Empty(int officeLVL)
		{
			return officeLVL switch
			{
				0 => typeof(EntrevistaComenzarATrabajar_OfficeLvl0_Loader), 
				1 => typeof(EntrevistaComenzarATrabajar_OfficeLvl1_Loader), 
				2 => typeof(EntrevistaComenzarATrabajar_OfficeLvl2_Loader), 
				3 => typeof(EntrevistaComenzarATrabajar_OfficeLvl3_Loader), 
				4 => typeof(EntrevistaComenzarATrabajar_OfficeLvl4_Loader), 
				_ => throw new ArgumentOutOfRangeException(officeLVL.ToString()), 
			};
		}

		public static Type Interviewing(int officeLVL)
		{
			return officeLVL switch
			{
				0 => typeof(EntrevistaScoreFemaleFromPool_OfficeLvl0_Loader), 
				1 => typeof(EntrevistaScoreFemaleFromPool_OfficeLvl1_Loader), 
				2 => typeof(EntrevistaScoreFemaleFromPool_OfficeLvl2_Loader), 
				3 => typeof(EntrevistaScoreFemaleFromPool_OfficeLvl3_Loader), 
				4 => typeof(EntrevistaScoreFemaleFromPool_OfficeLvl4_Loader), 
				_ => throw new ArgumentOutOfRangeException(officeLVL.ToString()), 
			};
		}

		public static Type Meeting(int officeLVL)
		{
			return officeLVL switch
			{
				0 => typeof(MeetingHiredFemaleModel_OfficeLvl0_Loader), 
				1 => typeof(MeetingHiredFemaleModel_OfficeLvl1_Loader), 
				2 => typeof(MeetingHiredFemaleModel_OfficeLvl2_Loader), 
				3 => typeof(MeetingHiredFemaleModel_OfficeLvl3_Loader), 
				4 => typeof(MeetingHiredFemaleModel_OfficeLvl4_Loader), 
				_ => throw new ArgumentOutOfRangeException(officeLVL.ToString()), 
			};
		}

		public static Type Designer(int officeLVL)
		{
			if (officeLVL == 1)
			{
				return typeof(DesignerFemaleModel_OfficeLvl1_Loader);
			}
			throw new ArgumentOutOfRangeException(officeLVL.ToString());
		}
	}
}
