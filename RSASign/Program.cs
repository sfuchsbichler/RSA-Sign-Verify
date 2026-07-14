using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RSASign
{
    internal class Program
    {
        public static byte[] RSASign(byte[] plaintext, string destKey)
        {
            byte[] signedData;
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(destKey);
            signedData = rsa.SignData(plaintext, new SHA256CryptoServiceProvider());
            return signedData;
        }

        static void Main(string[] args)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            string pubkey = rsa.ToXmlString(false);
            Console.WriteLine("pubKey: {0}", pubkey);

            string privkey = rsa.ToXmlString(true);
            Console.WriteLine("privKey: {0}", privkey);


            byte[] cipherText = Encoding.Unicode.GetBytes("Das ist ein Test!");

            string text = Encoding.Unicode.GetString(cipherText);
            Console.Write(text);

            byte[] signature = RSASign(cipherText, privkey);
            Console.WriteLine("Signature (Base64): {0}\n", Convert.ToBase64String(signature));
            Console.WriteLine("signieren erfolgreich");


            string keypath = @"pubkey.txt";

            using (StreamWriter sw = File.CreateText(keypath))
            {
                sw.WriteLine(pubkey);
            }

            string path = @"signature.txt";
            using (StreamWriter sw = File.CreateText(path))
            {
                sw.WriteLine(Convert.ToBase64String(signature));
            }


            Console.ReadKey();
        }
    }
}
