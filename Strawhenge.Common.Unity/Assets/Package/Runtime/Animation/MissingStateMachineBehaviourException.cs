using System;

namespace Strawhenge.Common.Unity.Animation
{
    public class MissingStateMachineBehaviourException : Exception
    {
        public MissingStateMachineBehaviourException(Type stateMachineBehaviourType)
            : base(message: $"Missing '{stateMachineBehaviourType.FullName}' from animator.")
        {
            StateMachineBehaviourType = stateMachineBehaviourType;
        }

        public Type StateMachineBehaviourType { get; }
    }
}