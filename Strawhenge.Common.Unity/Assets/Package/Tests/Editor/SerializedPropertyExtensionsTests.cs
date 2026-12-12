using NUnit.Framework;
using Strawhenge.Common.Unity.Editor.Helpers;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    public class SerializedPropertyExtensionsTests
    {
        TestNestingScriptableObject _target;
        SerializedObject _serializedObject;

        [SetUp]
        public void SetUp()
        {
            _target = ScriptableObject.CreateInstance<TestNestingScriptableObject>();
            _serializedObject = new SerializedObject(_target);
        }

        [TearDown]
        public void TearDown()
        {
            _serializedObject.Dispose();
            Object.DestroyImmediate(_target);
        }

        [Test]
        public void GetVisibleChildren_should_return_the_visible_direct_children_in_order()
        {
            var nested = _serializedObject.FindProperty("_nested");

            var names = nested.GetVisibleChildren().Select(child => child.name);

            CollectionAssert.AreEqual(new[] { "_first", "_inner", "_values" }, names);
        }

        [Test]
        public void GetVisibleChildren_should_return_copies_that_can_be_kept()
        {
            var nested = _serializedObject.FindProperty("_nested");

            var paths = nested.GetVisibleChildren().ToArray().Select(child => child.propertyPath);

            CollectionAssert.AreEqual(new[] { "_nested._first", "_nested._inner", "_nested._values" }, paths);
        }

        [Test]
        public void GetVisibleChildren_should_return_nothing_for_a_property_without_children()
        {
            var after = _serializedObject.FindProperty("_after");

            CollectionAssert.IsEmpty(after.GetVisibleChildren());
        }
    }
}