// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("aunn6Nhq6eLqaunp6Eb83n8qhDbhRIuPedZRHpGD0Pl5ppFsUqTa0QFvZcGZU+PmxNa5Zb6mb/AivYm+ocXsM2TBk8bEx0o9ylZOpmGNrp1T/kt+sNcySCsnFzmzx3VmERseB/b/lQQ/9BcfmtQa/rAOX5Jo4/jLxnj8OyRqUkFlX0MfV0YBMZpQVAzCOcBOiTNyM4Lu+NDWvbDSB+aFufomUYTcowPOlh0e8smvQOzDpj8rOaaNghLYchxky6ovRuF0CZkvOUnBRWehcAyvMe3yNlVd/AGViNdCI9PL7GWGrlaP6USEW5KG97LFfGEj2Grpytjl7uHCbqBuH+Xp6ent6OtzzThbJUBYRjjRRmNuFUHBHWJgPvpUtvJVsgsa/err6ejp");
        private static int[] order = new int[] { 1,7,4,12,11,11,9,9,8,12,13,11,12,13,14 };
        private static int key = 232;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
