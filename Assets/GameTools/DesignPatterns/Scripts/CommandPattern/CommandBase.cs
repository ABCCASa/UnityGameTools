using System;
using UnityEngine;

namespace GameTools.DesignPatterns.CommandSystem
{
    public abstract class CommandBase
    {
        public readonly string commandName;

        protected CommandBase()
        {
            commandName = GetType().Name;
        }

        protected CommandBase(string commandName)
        {
            this.commandName = commandName;
        }
      
        internal void Execute()
        {
            OnExecute();
        }

        internal void Undo()
        {
            OnUndo();
        }
     
        protected abstract void OnExecute();
        protected abstract void OnUndo();
    }
}