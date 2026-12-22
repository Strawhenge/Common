using NUnit.Framework;
using Strawhenge.Common.Unity.Editor.Helpers;
using System;
using System.Linq;
using Strawhenge.Common.Unity.Animation;
using UnityEditor.Animations;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    public class ParameterIdHelperTests
    {
        static readonly AnimatorParameter Id = new("Test Id");
        static readonly AnimatorParameter OtherId = new("Other Id");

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
        public void UsedIds_should_come_from_each_kind_of_transition()
        {
            var first = _root.AddState("First");
            var second = _root.AddState("Second");
            var subStateMachine = _root.AddStateMachine("Sub");
            subStateMachine.AddState("Inside");

            AddId(first.AddTransition(second), 1);
            AddId(_root.AddAnyStateTransition(first), 2);
            AddId(_root.AddEntryTransition(first), 3);
            AddId(_root.AddStateMachineTransition(subStateMachine, first), 4);

            CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4 }, ParameterIdHelper.UsedIds(_controller, Id));
        }

        [Test]
        public void UsedIds_should_come_from_nested_sub_state_machines()
        {
            var nested = _root.AddStateMachine("Outer").AddStateMachine("Inner");
            var from = nested.AddState("From");
            var to = nested.AddState("To");
            AddId(from.AddTransition(to), 5);
            AddId(nested.AddAnyStateTransition(to), 6);

            CollectionAssert.AreEquivalent(new[] { 5, 6 }, ParameterIdHelper.UsedIds(_controller, Id));
        }

        [Test]
        public void UsedIds_should_come_from_every_layer()
        {
            _controller.AddLayer("Upper Body");
            var upper = _controller.layers[1].stateMachine;
            AddId(_root.AddAnyStateTransition(_root.AddState("Base")), 1);
            AddId(upper.AddAnyStateTransition(upper.AddState("Upper")), 2);

            CollectionAssert.AreEquivalent(new[] { 1, 2 }, ParameterIdHelper.UsedIds(_controller, Id));
        }

        [Test]
        public void UsedIds_should_leave_out_other_parameters()
        {
            var transition = _root.AddAnyStateTransition(_root.AddState("State"));
            transition.AddCondition(AnimatorConditionMode.Equals, 9, OtherId.Name);
            AddId(transition, 1);

            CollectionAssert.AreEquivalent(new[] { 1 }, ParameterIdHelper.UsedIds(_controller, Id));
        }

        [Test]
        public void UsedIds_should_be_empty_for_a_layer_without_states()
        {
            Assert.IsNull(_root.defaultState, "Setup failed: the layer has a state.");

            CollectionAssert.IsEmpty(ParameterIdHelper.UsedIds(_controller, Id));
        }

        [Test]
        public void NextIds_should_be_above_every_used_id()
        {
            CollectionAssert.AreEqual(new[] { 8 }, ParameterIdHelper.NextIds(new[] { 3, 7, 1 }));
        }

        [Test]
        public void NextIds_should_start_from_1_when_none_are_used()
        {
            CollectionAssert.AreEqual(new[] { 1 }, ParameterIdHelper.NextIds(Enumerable.Empty<int>()));
        }

        [Test]
        public void NextIds_for_a_pair_should_be_consecutive()
        {
            CollectionAssert.AreEqual(new[] { 4, 5 }, ParameterIdHelper.NextIds(new[] { 3 }, count: 2));
        }

        [Test]
        public void NextIds_should_need_a_count_of_at_least_1()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => ParameterIdHelper.NextIds(new[] { 3 }, count: 0));
        }

        [Test]
        public void Generate_should_be_above_ids_away_from_the_default_state()
        {
            var defaultState = _root.AddState("Default");
            _root.defaultState = defaultState;
            AddId(defaultState.AddTransition(_root.AddState("From Default")), 2);
            AddId(_root.AddAnyStateTransition(_root.AddState("From Any State")), 5);

            Assert.AreEqual(6, ParameterIdHelper.Generate(_controller, Id));
        }

        [Test]
        public void Generate_should_be_1_for_a_layer_without_a_default_state()
        {
            Assert.IsNull(_root.defaultState, "Setup failed: the layer has a default state.");

            Assert.AreEqual(1, ParameterIdHelper.Generate(_controller, Id));
        }

        [Test]
        public void Generate_should_skip_synced_layers()
        {
            AddId(_root.AddAnyStateTransition(_root.AddState("State")), 3);
            TestControllers.AddSyncedLayer(_controller);

            Assert.AreEqual(4, ParameterIdHelper.Generate(_controller, Id));
        }

        static void AddId(AnimatorTransitionBase transition, int id) =>
            transition.AddCondition(AnimatorConditionMode.Equals, id, Id.Name);
    }
}