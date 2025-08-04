using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace C1.Tools.ComponentOneControlPanel.Operations
{
    /// <summary>
    /// Class for cryptographic operations
    /// </summary>
    internal class CryptOps
    {
        /// <summary>
        /// Encrypts an string and returns the encrypted string
        /// </summary>
        /// <param name="doc"></param>
        /// <returns></returns>
        internal static string Encrypt(string plaintext)
        {
            TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();
            MD5CryptoServiceProvider hashMd5 = new MD5CryptoServiceProvider();

            des.Key = hashMd5.ComputeHash(ASCIIEncoding.ASCII.GetBytes("Fg02h9j7bf417sGk8as1659B"));
            des.Mode = CipherMode.ECB;

            ICryptoTransform desEncrypt = des.CreateEncryptor();
            var buffer = ASCIIEncoding.ASCII.GetBytes(plaintext);
            string tripleDes = Convert.ToBase64String(
                desEncrypt.TransformFinalBlock(buffer, 0, buffer.Length)
            );
            return tripleDes;
        }

        /// <summary>
        /// Decrypts an encrypted string
        /// </summary>
        /// <param name="base64Text"></param>
        /// <returns></returns>
        internal static string Decrypt(string base64Text, int tries = 0)
        {
            string decTripleDes = String.Empty;
            try
            {
                TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();
                MD5CryptoServiceProvider hashMd5 = new MD5CryptoServiceProvider();
                des.Key = hashMd5.ComputeHash(
                    UTF8Encoding.UTF8.GetBytes("Fg02h9j7bf417sGk8as1659B")
                );
                des.Mode = CipherMode.ECB;
                ICryptoTransform desDecrypt = des.CreateDecryptor();
                if (tries != 0)
                {
                    var _byteOrderMarkUtf8 = Encoding.UTF8.GetString(Encoding.UTF8.GetPreamble());
                    if (base64Text.StartsWith(_byteOrderMarkUtf8))
                        base64Text = base64Text.Remove(0, _byteOrderMarkUtf8.Length);
                }

                var buffer = Convert.FromBase64String(base64Text);
                decTripleDes = UTF8Encoding.UTF8.GetString(
                    desDecrypt.TransformFinalBlock(buffer, 0, buffer.Length)
                );
            }
            catch
            {
                return Decrypt(base64Text, 1);
            }

            return decTripleDes;
        }
    }
}
