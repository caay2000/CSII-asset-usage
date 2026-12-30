using System.Collections.Generic;
using AssetUsage.Core;
using Xunit;

namespace AssetUsage.Tests
{
    public class InventorySeedTests
    {
        static PackRef Pack(string id) => new PackRef { Id = id, Source = "pdx", Name = id };

        static Inventory Previous()
        {
            var inventory = new Inventory();
            inventory.Add("BuildingPrefab", "House", Pack("pdx:1"), new[] { "SurfacePrefab:Grass" });
            inventory.SetTriangles("BuildingPrefab:House", new List<int> { 900, 300, 100 });
            return inventory;
        }

        [Fact]
        public void A_known_prefab_in_the_same_pack_is_copied_with_references_and_triangles()
        {
            var built = new Inventory();

            Assert.True(built.AddFrom(Previous(), "BuildingPrefab", "House", Pack("pdx:1")));

            var record = built.Prefabs["BuildingPrefab:House"];
            Assert.Equal(new[] { "pdx:1" }, record.Packs);
            Assert.Equal(new[] { "SurfacePrefab:Grass" }, record.Refs);
            Assert.Equal(new[] { 900, 300, 100 }, record.Triangles);
            Assert.Equal(1, built.Packs["pdx:1"].PrefabCount);
            Assert.Equal(1, built.Packs["pdx:1"].Types["BuildingPrefab"]);
        }

        [Fact]
        public void The_copied_triangles_are_not_shared_with_the_previous_inventory()
        {
            var previous = Previous();
            var built = new Inventory();
            built.AddFrom(previous, "BuildingPrefab", "House", Pack("pdx:1"));

            built.Prefabs["BuildingPrefab:House"].Triangles[0] = 1;

            Assert.Equal(900, previous.Prefabs["BuildingPrefab:House"].Triangles[0]);
        }

        [Fact]
        public void A_new_prefab_or_one_that_moved_to_another_pack_is_not_copied()
        {
            var built = new Inventory();

            Assert.False(built.AddFrom(Previous(), "BuildingPrefab", "Tower", Pack("pdx:1")));
            Assert.False(built.AddFrom(Previous(), "BuildingPrefab", "House", Pack("pdx:2")));
            Assert.False(built.AddFrom(Previous(), "StaticObjectPrefab", "House", Pack("pdx:1")));
            Assert.False(built.AddFrom(null, "BuildingPrefab", "House", Pack("pdx:1")));
            Assert.Empty(built.Prefabs);
            Assert.Empty(built.Packs);
        }

        [Fact]
        public void A_prefab_in_two_packs_counts_each_pack_once()
        {
            var previous = new Inventory();
            previous.Add("BuildingPrefab", "House", Pack("pdx:1"), new[] { "A" });
            previous.Add("BuildingPrefab", "House", Pack("pdx:2"), new[] { "B" });
            var built = new Inventory();

            Assert.True(built.AddFrom(previous, "BuildingPrefab", "House", Pack("pdx:1")));
            Assert.True(built.AddFrom(previous, "BuildingPrefab", "House", Pack("pdx:2")));
            Assert.True(built.AddFrom(previous, "BuildingPrefab", "House", Pack("pdx:1")));

            Assert.Equal(new[] { "pdx:1", "pdx:2" }, built.Prefabs["BuildingPrefab:House"].Packs);
            Assert.Equal(1, built.Packs["pdx:1"].PrefabCount);
            Assert.Equal(1, built.Packs["pdx:2"].PrefabCount);
            Assert.Equal(new[] { "A", "B" }, built.Prefabs["BuildingPrefab:House"].Refs);
        }

        [Fact]
        public void A_record_without_triangles_stays_without_them_and_references_are_not_shared()
        {
            var previous = new Inventory();
            previous.Add("BuildingPrefab", "House", Pack("pdx:1"), new[] { "A" });
            var built = new Inventory();
            built.AddFrom(previous, "BuildingPrefab", "House", Pack("pdx:1"));

            built.Prefabs["BuildingPrefab:House"].Refs.Add("Z");

            Assert.Null(built.Prefabs["BuildingPrefab:House"].Triangles);
            Assert.Equal(new[] { "A" }, previous.Prefabs["BuildingPrefab:House"].Refs);
        }
    }
}
