using System.Collections.Generic;
using NUnit.Framework;
using Strawhenge.Common.Unity.Extensions;
using UnityEngine;

namespace Strawhenge.Common.Unity.Tests
{
    public class ListExtensionsTests
    {
        [Test]
        public void RemoveDestroyed_should_remove_destroyed_GameObjects_from_list()
        {
            var myObject = new GameObject("Object to destroy");

            var list = new List<GameObject>
            {
                new(),
                new(),
                myObject,
                new(),
                new()
            };

            Object.DestroyImmediate(myObject);
            list.RemoveDestroyed();

            Assert.AreEqual(4, list.Count);
            CollectionAssert.DoesNotContain(list, myObject);
        }

        [Test]
        public void RemoveDestroyed_should_remove_objects_on_destroyed_GameObjects_from_list()
        {
            var myObject = new GameObject("Object to destroy");
            var myCollider = myObject.AddComponent<SphereCollider>();

            var list = new List<Collider>
            {
                new GameObject().AddComponent<SphereCollider>(),
                new GameObject().AddComponent<SphereCollider>(),
                myCollider,
                new GameObject().AddComponent<SphereCollider>(),
                new GameObject().AddComponent<SphereCollider>()
            };

            Object.DestroyImmediate(myObject);
            list.RemoveDestroyed();

            Assert.AreEqual(4, list.Count);
            CollectionAssert.DoesNotContain(list, myCollider);
        }

        [Test]
        public void RemoveDestroyed_should_remove_consecutive_destroyed_GameObjects_from_list()
        {
            var first = new GameObject("First to keep");
            var last = new GameObject("Last to keep");
            var destroyed = new[]
            {
                new GameObject("Object to destroy 1"),
                new GameObject("Object to destroy 2"),
                new GameObject("Object to destroy 3")
            };

            var list = new List<GameObject> { first };
            list.AddRange(destroyed);
            list.Add(last);

            foreach (var gameObject in destroyed)
                Object.DestroyImmediate(gameObject);

            list.RemoveDestroyed();

            CollectionAssert.AreEqual(new[] { first, last }, list);
        }
    }
}