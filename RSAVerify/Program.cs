using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RSAVerify
{
    internal class Program
    {
        public static bool RSAVerify(byte[] ciphertext, byte[] signature, string srcKey)
        {
            bool verifyedData;
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(srcKey);
            verifyedData = rsa.VerifyData(ciphertext, new SHA256CryptoServiceProvider(), signature);
            return verifyedData;
        }

        static void Main(string[] args)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            string pubkey = "";

            string keypath = @"../../../RSASign/bin/Debug/pubkey.txt";
            using (StreamReader sr = File.OpenText(keypath))
            {
                string s = "";
                while ((s = sr.ReadLine()) != null)
                {
                    pubkey += s;
                }
            }
            Console.WriteLine("pubKey: {0}", pubkey);


            byte[] cipherText = Encoding.Unicode.GetBytes("Das ist ein Test!");
            byte[] signature = null;
            string path = @"../../../RSASign/bin/Debug/signature.txt";
            using (StreamReader sr = File.OpenText(path))
            {
                string s = "";
                while ((s = sr.ReadLine()) != null)
                {
                    signature = Convert.FromBase64String(s);
                }
            }

            bool isVerified = RSAVerify(cipherText, signature, pubkey);
            Console.WriteLine("Signature valid: {0}", isVerified);

            Console.ReadKey();

        }
    }
}
