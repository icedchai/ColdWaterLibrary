namespace ColdWaterLibrary.Features.Roles
{
    using ColdWaterLibrary.Features.Extensions;
    using Exiled.API.Enums;
    using Exiled.API.Extensions;
    using Exiled.API.Features;
    using Exiled.API.Features.Items;
    using Exiled.Events.EventArgs.Player;
    using MEC;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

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

        public void AddRole(Player player, ColdWaterRole cwRole)
        {
            player.CustomName = cwRole.PlayerName;
            player.Role.Set(cwRole.RoleType);
            player.Position = cwRole.SpawnRole.GetRandomSpawnLocation().Position;
            player.ClearInventory();
            foreach (ItemType type in cwRole.Items)
            {
                Item item = player.AddItem(type);
                if (item is Firearm firearm)
                {
                }
            }

            foreach (KeyValuePair<AmmoType, ushort> kvp in cwRole.Ammo)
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
            Exiled.Events.Handlers.Player.ChangingRole += OnChangingRole;
        }

        private void UnregisterEvents()
        {
            Exiled.Events.Handlers.Player.ChangingRole -= OnChangingRole;
        }

        private void OnChangingRole(ChangingRoleEventArgs e)
        {
            Roles.Remove(e.Player);
        }
    }
}
