using NUnit.Framework;
using Strawhenge.Common.Unity.Editor.Helpers;
using UnityEditor.Animations;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    public class GetLayersContainingTests
    {
        AnimatorController _controller;
        AnimatorStateMachine _root;

        [SetUp]
        public void SetUp()
        {
            _controller = TestControllers.Empty();
            _root = _controller.layers[0].stateMachine;
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_controller);

        [Test]
        public void Should_find_behaviour_on_a_sub_state_machine()
        {
            _root.AddStateMachine("Sub").AddStateMachineBehaviour<TestStateMachineBehaviour>();

            AssertFindsBaseLayer();
        }

        [Test]
        public void Should_find_behaviour_on_a_nested_sub_state_machine()
        {
            _root.AddStateMachine("Outer").AddStateMachine("Inner").AddStateMachineBehaviour<TestStateMachineBehaviour>();

            AssertFindsBaseLayer();
        }

        [Test]
        public void Should_find_behaviour_on_the_root_state_machine()
        {
            _root.AddStateMachineBehaviour<TestStateMachineBehaviour>();

            AssertFindsBaseLayer();
        }

        [Test]
        public void Should_find_behaviour_on_a_state()
        {
            _root.AddStateMachine("Sub").AddState("State").AddStateMachineBehaviour<TestStateMachineBehaviour>();

            AssertFindsBaseLayer();
        }

        [Test]
        public void Should_not_find_layer_with_only_other_behaviours()
        {
            _root.AddStateMachine("Sub").AddStateMachineBehaviour<OtherTestStateMachineBehaviour>();
            _root.AddState("State").AddStateMachineBehaviour<OtherTestStateMachineBehaviour>();

            CollectionAssert.IsEmpty(_controller.GetLayersContaining<TestStateMachineBehaviour>());
        }

        [Test]
        public void Should_find_only_layers_with_the_behaviour_and_skip_synced_layers()
        {
            _controller.AddLayer("Without");
            _controller.AddLayer("With");
            TestControllers.AddSyncedLayer(_controller);
            _controller.layers[2].stateMachine.AddStateMachine("Sub")
                .AddStateMachineBehaviour<TestStateMachineBehaviour>();

            var layers = _controller.GetLayersContaining<TestStateMachineBehaviour>();

            Assert.AreEqual(1, layers.Count);
            Assert.AreEqual("With", layers[0].name);
        }

        void AssertFindsBaseLayer()
        {
            var layers = _controller.GetLayersContaining<TestStateMachineBehaviour>();

            Assert.AreEqual(1, layers.Count);
            Assert.AreEqual(_root, layers[0].stateMachine);
        }
    }
}