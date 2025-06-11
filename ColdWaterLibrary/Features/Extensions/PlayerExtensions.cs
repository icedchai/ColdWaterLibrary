namespace ColdWaterLibrary.Features.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using ColdWaterLibrary.Features.Enums;
    using ColdWaterLibrary.Integration;
    using ColdWaterLibrary.Features;
    using Exiled.API.Features;
    using Exiled.API.Features.Roles;
    using Exiled.CustomRoles.API;
    using Exiled.CustomRoles.API.Features;
    using Exiled.Events.EventArgs.Player;
    using Exiled.Loader;
    using PlayerRoles;
    using RemoteAdmin.Communication;
    using LabPlayer = LabApi.Features.Wrappers.Player;
    using ColdWaterLibrary.Features.Wrappers;
    using ColdWaterLibrary.Features.Roles;

    /// <summary>
    /// <see cref="Player"/> extensions for ColdWaterLib.
    /// </summary>
    public static class PlayerExtensions
    {
        public static OverallRoleType GetOverallRoleType(this Player player)
        { 
            if (ColdWaterRoleManager.Singleton.Roles.TryGetValue(player, out ColdWaterRole cwRole))
            {
                return new OverallRoleType(TypeSystem.ColdWater, cwRole.Id);
            }

            if (UncomplicatedIntegration.IsUcrLoaded)
            {
                MethodInfo summonedCustomRoleGet = UncomplicatedIntegration.SummonedCustomRoleType.GetMethod("Get", new Type[] { typeof(LabPlayer) });
                object ucrSumRole;
                if (summonedCustomRoleGet is null)
                {
                    summonedCustomRoleGet = UncomplicatedIntegration.SummonedCustomRoleType.GetMethod("Get", new Type[] { typeof(Player) });
                    ucrSumRole = summonedCustomRoleGet.Invoke(null, new object[] { player });
                }
                else
                {
                    LabPlayer labPlayer = LabPlayer.Get(player.ReferenceHub);
                    ucrSumRole = summonedCustomRoleGet.Invoke(null, new object[] { labPlayer });
                }

                if (ucrSumRole is not null)
                {
                    PropertyInfo ucrRoleProp = ucrSumRole.GetType().GetProperty("Role");
                    object ucrSumRoleRole = ucrRoleProp.GetValue(ucrSumRole);
                    PropertyInfo ucrRoleIdProp = ucrSumRoleRole.GetType().GetProperty("Id");
                    object ucrRoleId = ucrRoleIdProp.GetValue(ucrSumRoleRole);
                    if (ucrSumRole is not null)
                    {
                        return new OverallRoleType { RoleType = TypeSystem.Uncomplicated, RoleId = (int)ucrRoleId };
                    }
                }
            }

            // Put Exiled CustomRoles here
            if (!player.GetCustomRoles().IsEmpty())
            {
                return new OverallRoleType { RoleType = TypeSystem.ExiledCustom, RoleId = (int)player.GetCustomRoles()[0].Id };
            }

            return new OverallRoleType { RoleType = TypeSystem.BaseGame, RoleId = (int)player.Role.Type };
        }

        public static bool HasOverallRoleType(this Player player, OverallRoleType roleType)
        {
            object ucrSumRole = null;
            if (!UncomplicatedIntegration.IsUcrLoaded)
            {
                if (roleType.RoleType == TypeSystem.Uncomplicated)
                {
                    return false;
                }
            }

            switch (roleType.RoleType)
            {
                case TypeSystem.Uncomplicated:
                    MethodInfo summonedCustomRoleGet = UncomplicatedIntegration.SummonedCustomRoleType.GetMethod("Get", new Type[] { typeof(LabPlayer) });
                    if (summonedCustomRoleGet is null)
                    {
                        summonedCustomRoleGet = UncomplicatedIntegration.SummonedCustomRoleType.GetMethod("Get", new Type[] { typeof(Player) });
                        ucrSumRole = summonedCustomRoleGet.Invoke(null, new object[] { player });
                    }
                    else
                    {
                        LabPlayer labPlayer = LabPlayer.Get(player.ReferenceHub);
                        ucrSumRole = summonedCustomRoleGet.Invoke(null, new object[] { labPlayer });
                    }
                    PropertyInfo ucrRoleProp = ucrSumRole.GetType().GetProperty("Role");
                    object ucrSumRoleRole = ucrRoleProp.GetValue(ucrSumRole);
                    PropertyInfo ucrRoleIdProp = ucrSumRoleRole.GetType().GetProperty("Id");
                    object ucrRoleId = ucrRoleIdProp.GetValue(ucrSumRoleRole);

                    return (int)ucrRoleId == roleType.RoleId;
                case TypeSystem.ExiledCustom:
                    if (player.GetCustomRoles().IsEmpty())
                    {
                        return false;
                    }

                    CustomRole.TryGet((uint)roleType.RoleId, out CustomRole cr);
                    return cr is not null && player.GetCustomRoles().Contains(cr);
                case TypeSystem.BaseGame:
                    if (!Enum.TryParse($"{roleType.RoleId}", out RoleTypeId roleid) || !player.GetCustomRoles().IsEmpty() || ucrSumRole is not null)
                    {
                        return false;
                    }

                    return player.Role.Type == roleid;
                case TypeSystem.ColdWater:
                    if (ColdWaterRoleManager.Singleton.Roles.TryGetValue(player, out ColdWaterRole cwRole))
                    {
                        return cwRole.Id == roleType.RoleId;
                    }
                    else
                    {
                        return false;
                    }
                default: return false;
            }
        }

        public static bool HasOverallRoleType(this Player player, IEnumerable<OverallRoleType> roleType)
        {
            foreach (OverallRoleType role in roleType)
            {
                if (player.HasOverallRoleType(role))
                {
                    return true;
                }
            }

            return false;
        }

        public static void SetOverallRoleType(this Player player, OverallRoleType roleType)
        {
            switch (roleType.RoleType)
            {
                case TypeSystem.BaseGame:
                    if (!Enum.TryParse(roleType.RoleId.ToString(), out RoleTypeId baserole))
                    {
                        Log.Error($"At PlayerExtensions.SetOverallRole: BaseGame Role of ID {roleType.RoleId} does not exist!");
                        return;
                    }

                    player.Role.Set(baserole);
                    break;
                case TypeSystem.Uncomplicated:
                    if (!UncomplicatedIntegration.IsUcrLoaded)
                    {
                        return;
                    }

                    MethodInfo setCustomRole = UncomplicatedIntegration.UcrPlayerExtensionType.GetMethod("SetCustomRole", new Type[] { typeof(LabPlayer), typeof(int) });
                    if (setCustomRole is null)
                    {
                        setCustomRole = UncomplicatedIntegration.UcrPlayerExtensionType.GetMethod("SetCustomRole", new Type[] { typeof(Player), typeof(int) });
                        setCustomRole.Invoke(null, new object[] { player, roleType.RoleId });
                    }
                    else
                    {
                        LabPlayer labPlayer = LabPlayer.Get(player.ReferenceHub);
                        setCustomRole.Invoke(null, new object[] { labPlayer, roleType.RoleId });
                    }
                    // player.SetCustomRole(roleType.RoleId);
                    break;
                case TypeSystem.ExiledCustom:
                    CustomRole crRole;
                    CustomRole.TryGet((uint)roleType.RoleId, out crRole);
                    if (crRole is null)
                    {
                        Log.Error($"At PlayerExtensions.SetOverallRole: Custom Role of ID {roleType.RoleId} does not exist!");
                        return;
                    }

                    crRole.AddRole(player);
                    break;
                case TypeSystem.ColdWater:
                    ColdWaterRole cwRole;
                    if (ColdWaterRoleManager.Singleton.RegisteredRoles.TryGetValue(roleType.RoleId, out cwRole))
                    {
                        ColdWaterRoleManager.Singleton.Roles.Remove(player);
                        ColdWaterRoleManager.Singleton.Roles.Add(player, cwRole);
                    }
                    break;
            }
        }
    }
}
