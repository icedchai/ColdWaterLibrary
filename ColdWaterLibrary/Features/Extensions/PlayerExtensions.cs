using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ColdWaterLibrary.Features.Enums;
using ColdWaterLibrary.Integration;
using PlayerRoles;
using LabApi.Features.Wrappers;
using ColdWaterLibrary.Features.Wrappers;
using ColdWaterLibrary.Features.Roles;
using LabApi.Features.Wrappers;
using LabApi.Features.Console;

namespace ColdWaterLibrary.Features.Extensions
{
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
                MethodInfo summonedCustomRoleGet = UncomplicatedIntegration.SummonedCustomRoleType.GetMethod("Get", new Type[] { typeof(Player) });
                object ucrSumRole;
                Player labPlayer = Player.Get(player.ReferenceHub);
                ucrSumRole = summonedCustomRoleGet.Invoke(null, new object[] { labPlayer });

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

            return new OverallRoleType { RoleType = TypeSystem.BaseGame, RoleId = (int)player.Role };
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
                    MethodInfo summonedCustomRoleGet = UncomplicatedIntegration.SummonedCustomRoleType.GetMethod("Get", new Type[] { typeof(Player) });
                    Player labPlayer = Player.Get(player.ReferenceHub);
                    ucrSumRole = summonedCustomRoleGet.Invoke(null, new object[] { labPlayer });
                    PropertyInfo ucrRoleProp = ucrSumRole.GetType().GetProperty("Role");
                    object ucrSumRoleRole = ucrRoleProp.GetValue(ucrSumRole);
                    PropertyInfo ucrRoleIdProp = ucrSumRoleRole.GetType().GetProperty("Id");
                    object ucrRoleId = ucrRoleIdProp.GetValue(ucrSumRoleRole);

                    return (int)ucrRoleId == roleType.RoleId;
                case TypeSystem.BaseGame:
                    if (!Enum.TryParse($"{roleType.RoleId}", out RoleTypeId roleid) || ucrSumRole is not null)
                    {
                        return false;
                    }

                    return player.Role == roleid;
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
                        Logger.Error($"At PlayerExtensions.SetOverallRole: BaseGame Role of ID {roleType.RoleId} does not exist!");
                        return;
                    }

                    player.SetRole(baserole);
                    break;
                case TypeSystem.Uncomplicated:
                    if (!UncomplicatedIntegration.IsUcrLoaded)
                    {
                        return;
                    }

                    MethodInfo setCustomRole = UncomplicatedIntegration.UcrPlayerExtensionType.GetMethod("SetCustomRole", new Type[] { typeof(Player), typeof(int) });
                    
                    Player labPlayer = Player.Get(player.ReferenceHub);
                    setCustomRole.Invoke(null, new object[] { labPlayer, roleType.RoleId });
                    // player.SetCustomRole(roleType.RoleId);
                    break;
                case TypeSystem.ColdWater:
                    ColdWaterRole cwRole;
                    if (ColdWaterRoleManager.Singleton.RegisteredRoles.TryGetValue(roleType.RoleId, out cwRole))
                    {
                        ColdWaterRoleManager.Singleton.AddRole(player, cwRole);
                    }
                    break;
            }
        }
    }
}
