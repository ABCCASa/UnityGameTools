using System;

namespace GameTools.DesignPatterns.CommandSystem
{
    public sealed class Command : CommandBase
    {
        private readonly Action onExecute, onUndo;

        public Command(string commandName, Action onExecute, Action onUndo) : base(commandName)
        {
            this.onExecute = onExecute;
            this.onUndo = onUndo;
        }
        protected override void OnExecute() => onExecute?.Invoke();
        protected override void OnUndo() =>onUndo?.Invoke();

    }
}