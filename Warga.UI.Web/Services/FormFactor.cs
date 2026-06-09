using Warga.UI.Shared.Services;

namespace Warga.UI.Web.Services
{
    public class FormFactor : IFormFactor
    {
        public string GetFormFactor()
        {
            return "Web";
        }

        public string GetPlatform()
        {
            return Environment.OSVersion.ToString();
        }

        public bool IsAndroid()
        {
            return false;
        }
    }
}
