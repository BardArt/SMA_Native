using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEngine;

namespace Assets
{
	public static class Zipiry
	{
		public static byte[] Zip(string str)
		{
			try
			{
				using MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(str));
				using MemoryStream memoryStream2 = new MemoryStream();
				using (GZipStream destination = new GZipStream(memoryStream2, CompressionMode.Compress))
				{
					memoryStream.CopyTo(destination);
				}
				return memoryStream2.ToArray();
			}
			catch (Exception exception)
			{
				Debug.LogWarning("Error ahead: Zip data");
				Debug.LogException(exception);
				return null;
			}
		}

		public static string Unzip(byte[] bytes)
		{
			try
			{
				using MemoryStream stream = new MemoryStream(bytes);
				using MemoryStream memoryStream = new MemoryStream();
				using (GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress))
				{
					gZipStream.CopyTo(memoryStream);
				}
				return Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			catch (Exception exception)
			{
				Debug.LogWarning("Error ahead: Unzip data");
				Debug.LogException(exception);
				return null;
			}
		}
	}
}
