using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;

namespace Assets.Scripts._4.CORE.Security
{
    public static class SecuritySystems
    {
        /// <summary>
        /// Tạo mã MD5 cho file
        public static string GenMD5File(string filePath)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = System.IO.File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    var hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                }
            }
        }

        /// <summary>
        /// Tạo mã md5 cho class
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string CreateMD5(object input)
        {
            using (MD5 md5 = MD5.Create())
            {
                BinaryFormatter bf = new BinaryFormatter();
                using (MemoryStream ms = new MemoryStream())
                {
                    bf.Serialize(ms, input);
                    byte[] hashBytes = md5.ComputeHash(ms.ToArray());

                    return BitConverter.ToString(hashBytes).Replace("-", "");
                }
            }
        }
    }
}