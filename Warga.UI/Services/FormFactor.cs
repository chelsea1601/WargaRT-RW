using Warga.UI.Shared.Services;

namespace Warga.UI.Services
{
    public class FormFactor : IFormFactor
    {
        public string GetFormFactor()
        {
            return DeviceInfo.Idiom.ToString();
        }

        public string GetPlatform()
        {
            return DeviceInfo.Platform.ToString() + " - " + DeviceInfo.VersionString;
        }

        public bool IsAndroid()
        {
            return DeviceInfo.Platform.ToString().ToLower().Contains("android");
        }
    }
}
