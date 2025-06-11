using Exiled.API.Enums;
using PlayerRoles;
using System;
using System.Collections.Generic;

namespace ColdWaterLibrary.Features.Roles
{
    [Serializable]
    public class ColdWaterRole
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public RoleTypeId RoleTypeId { get; set; }

        public RoleTypeId SpawnRole { get; set; }

        public List<ItemType> Items { get; set; }

        public Dictionary<AmmoType, ushort> Ammo { get; set; }
    }
}
