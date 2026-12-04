using System;
using System.Text;

namespace Assets._ReusableScripts.Memorias.Archivos
{
	public static class SaveLoadJson
	{
		[Obsolete("no quiro guardar a una version vieja", true)]
		public static void Guardar(string archivoNombre, string data)
		{
			string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.save, archivoNombre, ".sav");
			ArchivosEnDisco.DoBackUp(GameFolders.Tipo.save, archivoNombre, ".sav");
			byte[] byteArray = Zipiry.Zip(data);
			ArchivosEnDisco.GuardarADisco(filePath, byteArray);
		}

		[Obsolete("no quiro guardar a una version vieja", true)]
		public static void Guardar1(string archivoNombre, string data)
		{
			string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.saveV1, archivoNombre, ".sav");
			ArchivosEnDisco.DoBackUp(GameFolders.Tipo.saveV1, archivoNombre, ".sav");
			byte[] byteArray = Zipiry.Zip(data);
			ArchivosEnDisco.GuardarADisco(filePath, byteArray);
		}

		public static void Guardar2(string archivoNombre, string data)
		{
			string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.saveV2, archivoNombre, ".sav");
			ArchivosEnDisco.DoBackUp(GameFolders.Tipo.saveV2, archivoNombre, ".sav");
			byte[] byteArray = Zipiry.Zip(data);
			ArchivosEnDisco.GuardarADisco(filePath, byteArray);
		}

		[Obsolete("", true)]
		public static bool ExisteVerisonZeroOUno(string archivoNombre, out int version)
		{
			if (ArchivosEnDisco.Existe(GameFolders.Tipo.saveV1, archivoNombre, ".sav"))
			{
				version = 1;
				return true;
			}
			if (ArchivosEnDisco.Existe(GameFolders.Tipo.save, archivoNombre, ".sav"))
			{
				version = 0;
				return true;
			}
			version = -1;
			return false;
		}

		[Obsolete("", true)]
		public static bool ExisteAnyVerisonZeroOUno(out int version)
		{
			if (ArchivosEnDisco.ExisteAny(GameFolders.Tipo.saveV1, ".sav"))
			{
				version = 1;
				return true;
			}
			if (ArchivosEnDisco.ExisteAny(GameFolders.Tipo.save, ".sav"))
			{
				version = 0;
				return true;
			}
			version = -1;
			return false;
		}

		public static bool ExisteAny_VerisonDos(out int version)
		{
			version = 2;
			return ArchivosEnDisco.ExisteAny(GameFolders.Tipo.saveV2, ".sav");
		}

		public static bool Existe_VerisonDos(string archivoNombre, out int version)
		{
			version = 2;
			return ArchivosEnDisco.Existe(GameFolders.Tipo.saveV2, archivoNombre, ".sav");
		}

		public static bool ExistenCharacters()
		{
			if (!ArchivosEnDisco.ExisteAny(GameFolders.Tipo.charactersV2, ".png"))
			{
				return ArchivosEnDisco.ExisteAny(GameFolders.Tipo.characters, ".png");
			}
			return true;
		}

		public static string CargarDebugInyect(string relativePath)
		{
			byte[] bytes = ArchivosEnDisco.LeerDesdeDisco(ArchivosEnDisco.ObtenerFilePathDEBUG(relativePath));
			return Encoding.UTF8.GetString(bytes);
		}

		[Obsolete("", true)]
		public static string CargarV0(string archivoNombre)
		{
			return Zipiry.Unzip(ArchivosEnDisco.LeerDesdeDisco(ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.save, archivoNombre, ".sav")));
		}

		[Obsolete("", true)]
		public static string CargarV1(string archivoNombre)
		{
			return Zipiry.Unzip(ArchivosEnDisco.LeerDesdeDisco(ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.saveV1, archivoNombre, ".sav")));
		}

		public static string CargarV2(string archivoNombre)
		{
			return Zipiry.Unzip(ArchivosEnDisco.LeerDesdeDisco(ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.saveV2, archivoNombre, ".sav")));
		}

		public static string CargarMasReciente()
		{
			string text = ArchivosEnDisco.MasReciente(GameFolders.latestSave, ".sav");
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			return Zipiry.Unzip(ArchivosEnDisco.LeerDesdeDisco(text));
		}

		public static string CargarMasReciente(GameFolders.Tipo tipo)
		{
			string text = ArchivosEnDisco.MasReciente(tipo, ".sav");
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			return Zipiry.Unzip(ArchivosEnDisco.LeerDesdeDisco(text));
		}
	}
}
