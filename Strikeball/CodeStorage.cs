using CredentialManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strikeball
{
    internal class CodeStorage
    {
        private const string TargetName = "AssetStoreAccessJWT";

        public static void Save(string token)
        {
            Credential credential = new()
            {
                Target = "AssetStoreAccessJWT",
                Username = "token_holder",
                Password = token,
                Type = CredentialType.Generic,
                PersistanceType = PersistanceType.LocalComputer
            };

            credential.Save();
        }

        public static string? Load()
        {
            Credential credential = new() { Target = TargetName };

            if (!credential.Load())
                return null;

            string? token = credential.Password;

            

            return token;
        }

        public static void Clear()
        {
            Credential credential = new() { Target = "AssetStoreAccessJWT" };
            credential.Delete();
        }


    }
}