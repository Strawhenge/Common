using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Strawhenge.Common.Unity.Editor.Wizards.NestedFieldMigration;
using UnityEngine;

namespace Strawhenge.Common.Unity.Tests.Editor
{
    public class NestedFieldMigrationTests
    {
        static readonly FieldInfo SettingsField = typeof(MigrationTestScriptableObject)
            .GetField("_settings", BindingFlags.Instance | BindingFlags.NonPublic);

        MigrationTestScriptableObject _asset;
        MigrationTestReferencedScriptableObject _referenced;

        [SetUp]
        public void SetUp()
        {
            _referenced = ScriptableObject.CreateInstance<MigrationTestReferencedScriptableObject>();
            _asset = ScriptableObject.CreateInstance<MigrationTestScriptableObject>();
            _asset.SetFields(
                speed: 2.5f,
                values: new[] { 1, 2, 3 },
                reference: _referenced,
                inner: new MigrationTestInnerFields(4),
                assetOnly: 9f);

            Assert.That(SettingsField, Is.Not.Null, "Setup failed: no _settings field.");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_asset);
            Object.DestroyImmediate(_referenced);
        }

        [Test]
        public void Migrate_should_copy_the_fields_with_matching_names()
        {
            NestedFieldMigration.Migrate(_asset, SettingsField);

            Assert.AreEqual(2.5f, _asset.Settings.Speed);
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, _asset.Settings.Values);
            Assert.AreEqual(4, _asset.Settings.Inner.Count);
        }

        [Test]
        public void Migrate_should_keep_object_references()
        {
            NestedFieldMigration.Migrate(_asset, SettingsField);

            Assert.AreSame(_referenced, _asset.Settings.Reference);
        }

        [Test]
        public void Migrate_should_leave_nested_fields_without_a_match()
        {
            NestedFieldMigration.Migrate(_asset, SettingsField);

            Assert.AreEqual(MigrationTestNestedFields.NestedOnlyDefault, _asset.Settings.NestedOnly);
        }

        [Test]
        public void Migrate_should_leave_the_assets_own_fields()
        {
            NestedFieldMigration.Migrate(_asset, SettingsField);

            Assert.AreEqual(2.5f, _asset.Speed);
            Assert.AreEqual(9f, _asset.AssetOnly);
        }

        [Test]
        public void Migrate_should_create_a_null_nested_object()
        {
            _asset.ClearSettings();

            NestedFieldMigration.Migrate(_asset, SettingsField);

            Assert.That(_asset.Settings, Is.Not.Null);
            Assert.AreEqual(2.5f, _asset.Settings.Speed);
        }

        [Test]
        public void Plan_should_list_the_copied_and_unmatched_fields()
        {
            var plan = NestedFieldMigration.Plan(typeof(MigrationTestScriptableObject), SettingsField);

            CollectionAssert.AreEqual(new[] { "_speed", "_values", "_reference", "_inner" }, plan.CopiedFields);
            CollectionAssert.AreEqual(new[] { "_nestedOnly" }, plan.UnmatchedFields);
        }

        [Test]
        public void GetNestedFields_should_be_serialized_fields_of_serializable_classes()
        {
            var names = NestedFieldMigration.GetNestedFields(typeof(MigrationTestScriptableObject))
                .Select(field => field.Name);

            CollectionAssert.AreEqual(new[] { "_inner", "_settings" }, names);
        }
    }
}