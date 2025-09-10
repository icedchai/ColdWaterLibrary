namespace ColdWaterLibrary.Integration
{
    using LabApi.Loader.Features.Misc;
    using LabApi.Loader.Features.Plugins;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;

    internal static class UncomplicatedIntegration
    {
        private static bool triedLoadingUcr = false;

        /// <summary>
        /// The UncomplicatedCustomRoles assembly.
        /// </summary>
        public static Assembly UcrAssembly { get; internal set; }

        /// <summary>
        /// Gets a value indicating whether UncomplicatedCustomRoles assembly has been loaded.
        /// </summary>
        public static bool IsUcrLoaded
        {
            get
            {
                if (!triedLoadingUcr)
                {
                    ReflectUncomplicated();
                    triedLoadingUcr = true;
                }

                return UcrAssembly is not null;
            }
        }

        /// <summary>
        /// Gets the reflected class UncomplicatedCustomRoles.API.Features.CustomRole.
        /// </summary>
        public static Type CustomRoleType { get; internal set; }

        /// <summary>
        /// Gets the reflected interface UncomplicatedCustomRoles.API.Interfaces.ICustomRole.
        /// </summary>
        public static Type ICustomRoleInterface { get; internal set; }

        /// <summary>
        /// Gets the reflected class UncomplicatedCustomRoles.Extensions.PlayerExtension.
        /// </summary>
        public static Type UcrPlayerExtensionType { get; internal set; }

        /// <summary>
        /// Gets the reflected class UncomplicatedCustomRoles.API.Features.SummonedCustomRole.
        /// </summary>
        public static Type SummonedCustomRoleType { get; internal set; }

        private static void ReflectUncomplicated()
        {
            Plugin ucr = LabApi.Loader.PluginLoader.EnabledPlugins.FirstOrDefault(p => p.Name is "UncomplicatedCustomRoles");
            if (ucr == null || !ucr.TryGetLoadedAssembly(out Assembly assembly))
            {
                return;
            }

            UcrAssembly = assembly;

            if (UcrAssembly is null)
            {
                UcrAssembly = LabApi.Loader.PluginLoader.Plugins.FirstOrDefault(p => p.Key.Name is "UncomplicatedCustomRoles").Value;
            }
            if (UcrAssembly is not null)
            {
                CustomRoleType = UcrAssembly.GetType("UncomplicatedCustomRoles.API.Features.CustomRole");
                ICustomRoleInterface = UcrAssembly.GetType("UncomplicatedCustomRoles.API.Interfaces.ICustomRole");
                UcrPlayerExtensionType = UcrAssembly.GetType("UncomplicatedCustomRoles.Extensions.PlayerExtension");
                SummonedCustomRoleType = UcrAssembly.GetType("UncomplicatedCustomRoles.API.Features.SummonedCustomRole");
            }
        }
    }
}
