using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DataFileEncryptor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var inputText = File.ReadAllText(Properties.Settings.Default.DecryptedFile, Encoding.UTF8);
            var inputJson=JsonConvert.DeserializeObject(inputText);
            inputText= JsonConvert.SerializeObject(inputJson, Formatting.None);
            var outputText = Encrypt(inputText);
            File.WriteAllText(Properties.Settings.Default.EncryptedFile,outputText,Encoding.UTF8);
            var decrypttedText = Decrypt(outputText);
            WritetoExeJsonFile(GetSha256Hash(outputText));
        }
        static void WritetoExeJsonFile(string controlPanelJsonHash)
        {
            var exeJson = JsonConvert.DeserializeObject<JObject>(File.ReadAllText(Properties.Settings.Default.ExeJsonFile,Encoding.UTF8));
            exeJson["ControlPanelJsonSha"] = controlPanelJsonHash;
            File.WriteAllText(Properties.Settings.Default.ExeJsonFile,JsonConvert.SerializeObject(exeJson,Formatting.Indented),
                Encoding.UTF8);
        }
        internal static string Encrypt(string plaintext)
        {

            TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();
            MD5CryptoServiceProvider hashMd5 = new MD5CryptoServiceProvider();

            des.Key = hashMd5.ComputeHash(UTF8Encoding.UTF8.GetBytes("Fg02h9j7bf417sGk8as1659B"));
            des.Mode = CipherMode.ECB;

            ICryptoTransform desEncrypt = des.CreateEncryptor();
            var buffer = UTF8Encoding.UTF8.GetBytes(plaintext);
            string tripleDes = Convert.ToBase64String(desEncrypt.TransformFinalBlock(buffer, 0, buffer.Length));
            return tripleDes;
        }
        internal static string Decrypt(string base64Text)
        {
            string decTripleDes = String.Empty;
            try
            {
                TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();
                MD5CryptoServiceProvider hashMd5 = new MD5CryptoServiceProvider();
                des.Key = hashMd5.ComputeHash(UTF8Encoding.UTF8.GetBytes("Fg02h9j7bf417sGk8as1659B"));
                des.Mode = CipherMode.ECB;
                ICryptoTransform desDecrypt = des.CreateDecryptor();
                var buffer = Convert.FromBase64String(base64Text);
                decTripleDes = UTF8Encoding.UTF8.GetString(desDecrypt.TransformFinalBlock(buffer, 0, buffer.Length));
            }
            catch { }

            return decTripleDes;
        }
        static string GetSha256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
