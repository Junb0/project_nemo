// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("nU08/LoStf0IOUjA0A0PqCo3GS/YaunK2OXu4cJuoG4f5enp6e3o633zsK0XRiyeXoE7vciPY0hC2Pb6eoyW/4LIfii+sKYVfBHZyXYYbBUC2dMquh3nIE+CNVvEMH4el4wsnyLaNmEgSykNeEgwFUbB93pjrt0ICUQJx8GJs0Diy41zabLTPTWZkU5q6efo2Grp4upq6enobW2R5l4MlhKtxYboieRx+9UX1tMoF8utlyRQNUSSTmHOoxXPawMFq2/6DjYE5NiJtwOTwQ2sE+woy2EAcP9OwsNlkQCH0/ygEQUOpL2IxKVZEv1E+P7J/5PfYEOSYzjNYVdvp9FxhJ890S11Olo9BwtzNldAScFEiclWz4ra6m04cOPI4wynF+rr6ejp");
        private static int[] order = new int[] { 9,9,13,12,11,10,7,9,8,10,12,13,13,13,14 };
        private static int key = 232;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
