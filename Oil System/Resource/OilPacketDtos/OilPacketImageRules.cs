namespace Oil_System.Resource.OilPacketDtos
{
    public static class OilPacketImageRules
    {
        public const int MaxImageBytes = 2 * 1024 * 1024;

        public static byte[]? Decode(string base64)
        {
            var data = base64.Contains(',') ? base64[(base64.IndexOf(',') + 1)..] : base64;
            try
            {
                return Convert.FromBase64String(data);
            }
            catch (FormatException)
            {
                return null;
            }
        }

        public static bool IsValid(string? base64)
        {
            if (string.IsNullOrEmpty(base64))
            {
                return true;
            }

            var bytes = Decode(base64);
            return bytes != null && bytes.Length <= MaxImageBytes;
        }
    }
}
