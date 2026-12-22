using NUnit.Framework;
using Strawhenge.Common.Unity.Animation;
using Strawhenge.Common.Unity.Editor.Helpers;
using UnityEditor.Animations;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Tests.Editor
{
    public class AnimatorConditionsTests
    {
        static readonly AnimatorParameter Id = new("Test Id");
        static readonly AnimatorParameter Flag = new("Test Flag");

        AnimatorController _controller;
        AnimatorStateTransition _transition;

        [SetUp]
        public void SetUp()
        {
            _controller = TestControllers.Empty();
            var root = _controller.layers[0].stateMachine;
            _transition = root.AddAnyStateTransition(root.AddState("State"));
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_controller);

        [Test]
        public void Has_should_match_parameter_and_mode()
        {
            _transition.AddCondition(AnimatorConditionMode.If, 0, Flag.Name);

            Assert.IsTrue(AnimatorConditions.Has(_transition, Flag, AnimatorConditionMode.If));
            Assert.IsFalse(AnimatorConditions.Has(_transition, Flag, AnimatorConditionMode.IfNot));
            Assert.IsFalse(AnimatorConditions.Has(_transition, Id, AnimatorConditionMode.If));
        }

        [Test]
        public void TryGetId_should_return_the_value_the_id_must_equal()
        {
            _transition.AddCondition(AnimatorConditionMode.If, 0, Flag.Name);
            _transition.AddCondition(AnimatorConditionMode.Equals, 7, Id.Name);

            Assert.IsTrue(AnimatorConditions.TryGetId(_transition, Id, out var id));
            Assert.AreEqual(7, id);
        }

        [Test]
        public void TryGetId_should_ignore_other_modes()
        {
            _transition.AddCondition(AnimatorConditionMode.NotEqual, 7, Id.Name);

            Assert.IsFalse(AnimatorConditions.TryGetId(_transition, Id, out _));
        }
    }
}