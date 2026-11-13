/*---------------------------------------------------------------------------------------------
 *  Copyright (c) Antigravity IDE Integration. All rights reserved.
 *  Licensed under the MIT License.
 *--------------------------------------------------------------------------------------------*/
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Microsoft.Unity.VisualStudio.Editor
{
    [InitializeOnLoad]
    public static class AntigravityProjectProvisioner
    {
        private const string AutoProvisionPrefKey = "Antigravity_AutoProvisionEnabled";
        private const string PackageName = "com.unity.ide.antigravity";
        private const string Tag = "[Antigravity]";

        public static bool IsAutoProvisionEnabled
        {
            get => EditorPrefs.GetBool(AutoProvisionPrefKey, true);
            set => EditorPrefs.SetBool(AutoProvisionPrefKey, value);
        }

        static AntigravityProjectProvisioner()
        {
            if (!UnityInstallation.IsMainUnityEditorProcess)
                return;

            EditorApplication.delayCall += () =>
            {
                if (IsAutoProvisionEnabled)
                {
                    TryProvisionProject(silent: true, overwrite: false);
                }
            };
        }

        public static string GetProjectRoot()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        }

        public static string GetPackageRootPath()
        {
            // 1. Resolve via PackageManager PackageInfo for current assembly
            var packageInfo = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(AntigravityProjectProvisioner).Assembly);
            if (packageInfo != null && !string.IsNullOrEmpty(packageInfo.resolvedPath) && Directory.Exists(packageInfo.resolvedPath))
            {
                return packageInfo.resolvedPath;
            }

            // 2. Try Packages/com.unity.ide.antigravity
            string packagesPath = Path.GetFullPath(Path.Combine("Packages", PackageName));
            if (Directory.Exists(packagesPath))
                return packagesPath;

            // 3. Search Library/PackageCache/com.unity.ide.antigravity*
            string packageCache = Path.GetFullPath("Library/PackageCache");
            if (Directory.Exists(packageCache))
            {
                var dirs = Directory.GetDirectories(packageCache, PackageName + "*");
                if (dirs.Length > 0)
                    return dirs[0];
            }

            return null;
        }

        public static string GetTemplatesPath()
        {
            string pkgRoot = GetPackageRootPath();
            if (string.IsNullOrEmpty(pkgRoot))
                return null;

            // Look for Templates~/.agent
            string t1 = Path.Combine(pkgRoot, "Templates~", ".agent");
            if (Directory.Exists(t1))
                return t1;

            string t2 = Path.Combine(pkgRoot, "Editor", "Templates~", ".agent");
            if (Directory.Exists(t2))
                return t2;

            return null;
        }

        public static int TryProvisionProject(bool silent, bool overwrite)
        {
            string templatesAgentPath = GetTemplatesPath();
            if (string.IsNullOrEmpty(templatesAgentPath) || !Directory.Exists(templatesAgentPath))
            {
                if (!silent)
                {
                    Debug.LogWarning($"{Tag} Templates folder not found in package. Looked in: {templatesAgentPath ?? "(null)"}");
                }
                return 0;
            }

            string projectRoot = GetProjectRoot();
            string targetAgentPath = Path.Combine(projectRoot, ".agent");

            int filesCopied = CopyDirectory(templatesAgentPath, targetAgentPath, overwrite);

            if (filesCopied > 0)
            {
                Debug.Log($"{Tag} Successfully provisioned {filesCopied} default Rules & Skills into: {targetAgentPath}");
            }
            else if (!silent)
            {
                Debug.Log($"{Tag} All default Rules and Skills in .agent/ are already up to date.");
            }

            return filesCopied;
        }

        private static int CopyDirectory(string sourceDir, string targetDir, bool overwrite)
        {
            if (!Directory.Exists(sourceDir))
                return 0;

            Directory.CreateDirectory(targetDir);
            int copied = 0;

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string fileName = Path.GetFileName(file);
                // Skip unity meta files if any
                if (fileName.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                    continue;

                string destFile = Path.Combine(targetDir, fileName);
                if (overwrite || !File.Exists(destFile))
                {
                    File.Copy(file, destFile, true);
                    copied++;
                }
            }

            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                string dirName = Path.GetFileName(subDir);
                string destSubDir = Path.Combine(targetDir, dirName);
                copied += CopyDirectory(subDir, destSubDir, overwrite);
            }

            return copied;
        }

        [MenuItem("Tools/Antigravity/Install or Update Default Rules & Skills", false, 100)]
        public static void InstallOrUpdateRulesAndSkills()
        {
            int count = TryProvisionProject(silent: false, overwrite: false);
            string targetAgentPath = Path.Combine(GetProjectRoot(), ".agent");
            if (count > 0)
            {
                EditorUtility.DisplayDialog("Antigravity Rules & Skills",
                    $"Successfully installed/updated {count} files in:\n{targetAgentPath}", "OK");
            }
            else
            {
                EditorUtility.DisplayDialog("Antigravity Rules & Skills",
                    $"All default rules and skills are already present in:\n{targetAgentPath}", "OK");
            }
        }

        [MenuItem("Tools/Antigravity/Force Re-install All Rules & Skills (Overwrite)", false, 101)]
        public static void ForceReinstallRulesAndSkills()
        {
            bool proceed = EditorUtility.DisplayDialog(
                "Force Re-install Rules & Skills",
                "This will overwrite all rules and skills in .agent/ with the latest package defaults.\n\nDo you want to continue?",
                "Yes, Overwrite",
                "Cancel");

            if (proceed)
            {
                int count = TryProvisionProject(silent: false, overwrite: true);
                string targetAgentPath = Path.Combine(GetProjectRoot(), ".agent");
                EditorUtility.DisplayDialog("Antigravity Rules & Skills",
                    $"Re-installed {count} rules and skills in:\n{targetAgentPath}", "OK");
            }
        }

        [MenuItem("Tools/Antigravity/Open .agent Folder", false, 102)]
        public static void OpenAgentFolder()
        {
            string agentPath = Path.Combine(GetProjectRoot(), ".agent");
            if (!Directory.Exists(agentPath))
            {
                TryProvisionProject(silent: false, overwrite: false);
            }

            if (Directory.Exists(agentPath))
            {
                EditorUtility.RevealInFinder(agentPath);
            }
        }

        [MenuItem("Tools/Antigravity/Toggle Auto-Provision on Project Open", false, 103)]
        public static void ToggleAutoProvision()
        {
            IsAutoProvisionEnabled = !IsAutoProvisionEnabled;
            Debug.Log($"{Tag} Auto-provision on project open is now: {(IsAutoProvisionEnabled ? "ENABLED" : "DISABLED")}");
        }

        [MenuItem("Tools/Antigravity/Toggle Auto-Provision on Project Open", true)]
        public static bool ValidateToggleAutoProvision()
        {
            Menu.SetChecked("Tools/Antigravity/Toggle Auto-Provision on Project Open", IsAutoProvisionEnabled);
            return true;
        }
    }
}
