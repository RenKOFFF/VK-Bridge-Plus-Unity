using System.IO;
using UnityEditor;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace Renkoff.VKBridgeUnity.Editor
{
    public static class VkBridgeUnityWebGLTemplateInstaller
    {
        private const string SourceRelativePath = "WebGLTemplates~/VKBridgeUnity";
        private const string TargetPath = "Assets/WebGLTemplates/VKBridgeUnity";

        [MenuItem("Tools/VK Bridge + Unity/Install WebGL Template")]
        public static void Install()
        {
            var packageInfo = PackageInfo.FindForAssembly(typeof(VkBridge).Assembly);
            if (packageInfo == null)
            {
                Debug.LogError("VK Bridge + Unity package was not found.");
                return;
            }

            var sourcePath = Path.Combine(packageInfo.assetPath, SourceRelativePath);
            if (!Directory.Exists(sourcePath))
            {
                Debug.LogError($"WebGL template was not found: {sourcePath}");
                return;
            }

            if (Directory.Exists(TargetPath))
            {
                var overwrite = EditorUtility.DisplayDialog(
                    "VK Bridge + Unity",
                    "WebGL template already exists. Overwrite it?",
                    "Overwrite",
                    "Cancel");

                if (!overwrite)
                    return;

                FileUtil.DeleteFileOrDirectory(TargetPath);
                FileUtil.DeleteFileOrDirectory($"{TargetPath}.meta");
            }

            Directory.CreateDirectory("Assets/WebGLTemplates");
            FileUtil.CopyFileOrDirectory(sourcePath, TargetPath);
            AssetDatabase.Refresh();

            Debug.Log($"VK Bridge + Unity WebGL template installed: {TargetPath}");
        }
    }
}
