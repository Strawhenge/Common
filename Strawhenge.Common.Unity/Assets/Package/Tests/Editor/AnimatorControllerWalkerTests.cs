using NUnit.Framework;
using Strawhenge.Common.Unity.Editor.Helpers;
using System.Linq;
using UnityEditor.Animations;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    public class AnimatorControllerWalkerTests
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
        public void StateMachines_should_include_the_root_and_nested_sub_state_machines()
        {
            var outer = _root.AddStateMachine("Outer");
            var inner = outer.AddStateMachine("Inner");
            var sibling = _root.AddStateMachine("Sibling");

            CollectionAssert.AreEquivalent(
                new[] { _root, outer, inner, sibling },
                AnimatorControllerWalker.StateMachines(_root));
        }

        [Test]
        public void States_should_include_states_in_nested_sub_state_machines()
        {
            var top = _root.AddState("Top");
            var nested = _root.AddStateMachine("Outer").AddStateMachine("Inner").AddState("Nested");

            CollectionAssert.AreEquivalent(new[] { top, nested }, AnimatorControllerWalker.States(_root));
        }

        [Test]
        public void Transitions_should_include_each_kind_of_transition()
        {
            var first = _root.AddState("First");
            var second = _root.AddState("Second");
            var subStateMachine = _root.AddStateMachine("Sub");
            subStateMachine.AddState("Inside");

            var fromState = first.AddTransition(second);
            var fromAnyState = _root.AddAnyStateTransition(first);
            var fromEntry = _root.AddEntryTransition(first);
            var fromStateMachine = _root.AddStateMachineTransition(subStateMachine, first);

            CollectionAssert.AreEquivalent(
                new AnimatorTransitionBase[] { fromState, fromAnyState, fromEntry, fromStateMachine },
                AnimatorControllerWalker.Transitions(_controller));
        }

        [Test]
        public void Transitions_should_include_nested_sub_state_machines()
        {
            var nested = _root.AddStateMachine("Outer").AddStateMachine("Inner");
            var from = nested.AddState("From");
            var to = nested.AddState("To");

            var fromState = from.AddTransition(to);
            var fromAnyState = nested.AddAnyStateTransition(to);

            CollectionAssert.AreEquivalent(
                new AnimatorTransitionBase[] { fromState, fromAnyState },
                AnimatorControllerWalker.Transitions(_controller));
        }

        [Test]
        public void Transitions_should_include_every_layer_and_skip_synced_layers()
        {
            _controller.AddLayer("Upper Body");
            TestControllers.AddSyncedLayer(_controller);
            var upper = _controller.layers[1].stateMachine;

            var inBase = _root.AddAnyStateTransition(_root.AddState("Base"));
            var inUpper = upper.AddAnyStateTransition(upper.AddState("Upper"));

            CollectionAssert.AreEquivalent(
                new AnimatorTransitionBase[] { inBase, inUpper },
                AnimatorControllerWalker.Transitions(_controller));
        }

        [Test]
        public void WalkTransitions_should_say_where_each_transition_starts()
        {
            _controller.AddLayer("Upper Body");
            var upper = _controller.layers[1].stateMachine;
            var state = upper.AddState("State");
            var subStateMachine = upper.AddStateMachine("Sub");

            state.AddTransition(subStateMachine);
            upper.AddAnyStateTransition(state);
            upper.AddEntryTransition(state);
            upper.AddStateMachineTransition(subStateMachine, state);

            var walked = AnimatorControllerWalker.WalkTransitions(_controller).ToArray();

            Assert.AreEqual(4, walked.Length, "Setup failed: expected 4 transitions.");
            Assert.That(walked.All(x => x.LayerIndex == 1 && x.Owner == upper));

            var fromState = walked.Single(x => x.Source == TransitionSource.State);
            Assert.AreEqual(state, fromState.SourceState);

            var fromStateMachine = walked.Single(x => x.Source == TransitionSource.StateMachine);
            Assert.AreEqual(subStateMachine, fromStateMachine.SourceObject);

            Assert.IsNull(walked.Single(x => x.Source == TransitionSource.AnyState).SourceObject);
            Assert.IsNull(walked.Single(x => x.Source == TransitionSource.Entry).SourceObject);
        }

        [Test]
        public void FindParent_should_find_the_state_machine_holding_a_nested_sub_state_machine()
        {
            var outer = _root.AddStateMachine("Outer");
            var inner = outer.AddStateMachine("Inner");

            Assert.AreEqual(_root, AnimatorControllerWalker.FindParent(_root, outer));
            Assert.AreEqual(outer, AnimatorControllerWalker.FindParent(_root, inner));
        }

        [Test]
        public void FindParent_should_return_null_for_a_state_machine_not_in_the_root()
        {
            _controller.AddLayer("Upper Body");
            var elsewhere = _controller.layers[1].stateMachine.AddStateMachine("Elsewhere");

            Assert.IsNull(AnimatorControllerWalker.FindParent(_root, elsewhere));
        }
    }
}