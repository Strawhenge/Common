using System;
using System.Linq;
using NUnit.Framework;
using Strawhenge.Common.Unity.Animation;
using Strawhenge.Common.Unity.Editor.Helpers;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Tests.Editor
{
    public class EnsureParametersTests
    {
        static readonly AnimatorParameter Speed = new("Speed");
        static readonly AnimatorParameter AnimationSpeed = new("Animation Speed");
        static readonly AnimatorParameter Id = new("Id");
        static readonly AnimatorParameter Active = new("Active");
        static readonly AnimatorParameter Begin = new("Begin");

        static readonly AnimatorParameterDefinition[] Definitions =
        {
            AnimatorParameterDefinition.Float(Speed),
            AnimatorParameterDefinition.Float(AnimationSpeed, defaultValue: 1f),
            AnimatorParameterDefinition.Int(Id, defaultValue: 3),
            AnimatorParameterDefinition.Bool(Active, defaultValue: true),
            AnimatorParameterDefinition.Trigger(Begin)
        };

        AnimatorController _controller;

        [SetUp]
        public void SetUp() => _controller = TestControllers.Empty();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_controller);

        [Test]
        public void Should_add_every_parameter_to_an_empty_controller_with_its_type()
        {
            var result = _controller.EnsureParameters(Definitions);

            foreach (var expected in Definitions)
            {
                var parameter = Find(expected.Name);
                Assert.IsNotNull(parameter, $"'{expected.Name}' wasn't added.");
                Assert.AreEqual(expected.Type, parameter.type, expected.Name);
            }

            CollectionAssert.AreEquivalent(Definitions.Select(x => x.Name), result.Added);
            CollectionAssert.IsEmpty(result.TypeMismatches);
        }

        [Test]
        public void Should_add_parameters_with_their_default_values()
        {
            _controller.EnsureParameters(Definitions);

            Assert.AreEqual(0f, Find(Speed.Name).defaultFloat);
            Assert.AreEqual(1f, Find(AnimationSpeed.Name).defaultFloat);
            Assert.AreEqual(3, Find(Id.Name).defaultInt);
            Assert.IsTrue(Find(Active.Name).defaultBool);
        }

        [Test]
        public void Should_take_a_list_as_well_as_params()
        {
            var result = _controller.EnsureParameters(Definitions.ToList());

            CollectionAssert.AreEquivalent(Definitions.Select(x => x.Name), result.Added);
        }

        [Test]
        public void Should_leave_a_parameter_the_controller_already_has()
        {
            _controller.AddParameter(new AnimatorControllerParameter
            {
                name = Speed.Name,
                type = AnimatorControllerParameterType.Float,
                defaultFloat = 5f
            });

            var result = _controller.EnsureParameters(Definitions);

            Assert.AreEqual(1, _controller.parameters.Count(x => x.name == Speed.Name));
            Assert.AreEqual(5f, Find(Speed.Name).defaultFloat);
            CollectionAssert.DoesNotContain(result.Added, Speed.Name);
        }

        [Test]
        public void Should_report_a_parameter_with_another_type_without_changing_it()
        {
            _controller.AddParameter(Active.Name, AnimatorControllerParameterType.Trigger);

            var result = _controller.EnsureParameters(Definitions);

            var mismatch = result.TypeMismatches.Single();
            Assert.AreEqual(Active.Name, mismatch.Name);
            Assert.AreEqual(AnimatorControllerParameterType.Bool, mismatch.ExpectedType);
            Assert.AreEqual(AnimatorControllerParameterType.Trigger, mismatch.ActualType);
            Assert.AreEqual(AnimatorControllerParameterType.Trigger, Find(Active.Name).type);
            CollectionAssert.DoesNotContain(result.Added, Active.Name);
        }

        AnimatorControllerParameter Find(string name) =>
            Array.Find(_controller.parameters, x => x.name == name);
    }
}