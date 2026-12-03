using NUnit.Framework;
using Strawhenge.Common.Unity.Editor.Helpers;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    public class GetLayersContainingTests
    {
        readonly List<Object> _behaviours = new();
        AnimatorController _controller;
        AnimatorStateMachine _root;

        [SetUp]
        public void SetUp()
        {
            _controller = TestControllers.Empty();
            _root = _controller.layers[0].stateMachine;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_controller);

            foreach (var behaviour in _behaviours)
                Object.DestroyImmediate(behaviour);

            _behaviours.Clear();
        }

        [Test]
        public void Should_find_behaviour_on_a_sub_state_machine()
        {
            Add<TestStateMachineBehaviour>(_root.AddStateMachine("Sub"));

            AssertFindsBaseLayer();
        }

        [Test]
        public void Should_find_behaviour_on_a_nested_sub_state_machine()
        {
            Add<TestStateMachineBehaviour>(_root.AddStateMachine("Outer").AddStateMachine("Inner"));

            AssertFindsBaseLayer();
        }

        [Test]
        public void Should_find_behaviour_on_the_root_state_machine()
        {
            Add<TestStateMachineBehaviour>(_root);

            AssertFindsBaseLayer();
        }

        [Test]
        public void Should_find_behaviour_on_a_state()
        {
            Add<TestStateMachineBehaviour>(_root.AddStateMachine("Sub").AddState("State"));

            AssertFindsBaseLayer();
        }

        [Test]
        public void Should_not_find_layer_with_only_other_behaviours()
        {
            Add<OtherTestStateMachineBehaviour>(_root.AddStateMachine("Sub"));
            Add<OtherTestStateMachineBehaviour>(_root.AddState("State"));

            CollectionAssert.IsEmpty(_controller.GetLayersContaining<TestStateMachineBehaviour>());
        }

        [Test]
        public void Should_find_only_layers_with_the_behaviour_and_skip_synced_layers()
        {
            _controller.AddLayer("Without");
            _controller.AddLayer("With");
            TestControllers.AddSyncedLayer(_controller);
            Add<TestStateMachineBehaviour>(_controller.layers[2].stateMachine.AddStateMachine("Sub"));

            var layers = _controller.GetLayersContaining<TestStateMachineBehaviour>();

            Assert.AreEqual(1, layers.Count);
            Assert.AreEqual("With", layers[0].name);
        }

        // Set through behaviours rather than AddStateMachineBehaviour, which needs a MonoScript for the class and
        // doesn't always find one for a test assembly's.
        void Add<T>(AnimatorStateMachine stateMachine) where T : StateMachineBehaviour =>
            stateMachine.behaviours = With<T>(stateMachine.behaviours);

        void Add<T>(AnimatorState state) where T : StateMachineBehaviour =>
            state.behaviours = With<T>(state.behaviours);

        StateMachineBehaviour[] With<T>(StateMachineBehaviour[] behaviours) where T : StateMachineBehaviour
        {
            var behaviour = ScriptableObject.CreateInstance<T>();
            _behaviours.Add(behaviour);

            var result = new StateMachineBehaviour[behaviours.Length + 1];
            behaviours.CopyTo(result, 0);
            result[behaviours.Length] = behaviour;
            return result;
        }

        void AssertFindsBaseLayer()
        {
            var layers = _controller.GetLayersContaining<TestStateMachineBehaviour>();

            Assert.AreEqual(1, layers.Count);
            Assert.AreEqual(_root, layers[0].stateMachine);
        }
    }
}