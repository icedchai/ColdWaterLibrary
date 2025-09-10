namespace ColdWaterLibrary.Features.Roles
{
    using ColdWaterLibrary.Features.Extensions;
    using LabApi.Features.Wrappers;
    using MEC;
    using PlayerRoles.FirstPersonControl;
    using PlayerRoles;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using UnityEngine;
    using LabApi.Events.Arguments.PlayerEvents;
    using InventorySystem.Items.Usables;
    using PlayerHandlers = LabApi.Events.Handlers.PlayerEvents;

    /// <summary>
    /// Manages CWL roles.
    /// </summary>
    public class ColdWaterRoleManager
    {
        public static ColdWaterRoleManager Singleton { get; private set; } = new ColdWaterRoleManager();

        public ColdWaterRoleManager()
        {
            RegisterEvents();
        }

        public Dictionary<int, ColdWaterRole> RegisteredRoles { get; private set; } = new Dictionary<int, ColdWaterRole>();

        public Dictionary<Player, ColdWaterRole> Roles { get; internal set; } = new Dictionary<Player, ColdWaterRole>();

        public static Vector3 GetRandomSpawnLocation(RoleTypeId roleType)
        {
            if (PlayerRoleLoader.TryGetRoleTemplate(roleType, out PlayerRoleBase result) && result is IFpcRole fpcRole &&
                fpcRole.SpawnpointHandler != null &&
                fpcRole.SpawnpointHandler.TryGetSpawnpoint(out Vector3 position, out float horizontalRotation))
            {
                return position;
            }

            return new Vector3(0, 0, 0);
        }

        public void AddRole(Player player, ColdWaterRole cwRole)
        {
            player.DisplayName = cwRole.PlayerName.Replace("%nick%", player.Nickname);
            player.SetRole(cwRole.RoleType);
            player.Position = GetRandomSpawnLocation(cwRole.SpawnRole);
            player.ClearInventory();
            foreach (ItemType type in cwRole.Items)
            {
                Item item = player.AddItem(type);
            }

            foreach (var kvp in cwRole.Ammo)
            {
                player.AddAmmo(kvp.Key, kvp.Value);
            }
            Roles.Remove(player);
            Roles.Add(player, cwRole);
        }

        public void RegisterRole(ColdWaterRole coldWaterRole)
        {
            while (RegisteredRoles.ContainsKey(coldWaterRole.Id))
            {
                coldWaterRole.Id++;
            }
            RegisteredRoles.Add(coldWaterRole.Id, coldWaterRole);
        }

        private void RegisterEvents()
        {
            PlayerHandlers.ChangingRole += OnChangingRole;
        }

        private void UnregisterEvents()
        {
            PlayerHandlers.ChangingRole -= OnChangingRole;
        }

        private void OnChangingRole(PlayerChangingRoleEventArgs e)
        {
            Roles.Remove(e.Player);
        }
    }
}
