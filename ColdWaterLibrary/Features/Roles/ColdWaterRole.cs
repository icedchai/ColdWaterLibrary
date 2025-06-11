using Exiled.API.Enums;
using PlayerRoles;
using System;
using System.Collections.Generic;

namespace ColdWaterLibrary.Features.Roles
{
    [Serializable]
    public class ColdWaterRole
    {
        public int Id { get; set; } = 0;

        public string PlayerName { get; set; } = "%nick%";

        public string Name { get; set; } = "Rolename";

        public RoleTypeId RoleType { get; set; } = RoleTypeId.ClassD;

        public RoleTypeId SpawnRole { get; set; } = RoleTypeId.NtfCaptain;

        public List<ItemType> Items { get; set; } = new List<ItemType>() { ItemType.Coin };

        public Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort> { { AmmoType.Nato9, 20 } };
    }
}
