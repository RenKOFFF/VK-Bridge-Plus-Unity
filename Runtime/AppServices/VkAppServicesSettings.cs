using UnityEngine;

namespace Renkoff.VKBridgeUnity.AppServices
{
    [CreateAssetMenu(
        fileName = "VkAppServicesSettings",
        menuName = "VK Bridge/App Services Settings")]
    public sealed class VkAppServicesSettings : ScriptableObject
    {
        [SerializeField] private VkAppServicesOptions options = new VkAppServicesOptions();

        public VkAppServicesOptions Options
        {
            get
            {
                if (options == null)
                    options = new VkAppServicesOptions();

                return options;
            }
        }
    }
}
