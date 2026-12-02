using System;
using UnityEngine;
namespace GameTools.UISystem
{
    internal class ReentrancyGuard
    {
        private static string defaultErrorMessage = "Reentrant call detected.";
        public bool entered { get; private set; }
        public void CheckNotEntered(string errorMessage =  null)
        {
            if (!entered) return;
            if (errorMessage == null) errorMessage = defaultErrorMessage;
            throw new InvalidOperationException(errorMessage);
        }

        public IDisposable Enter(string errorMessage = null)
        {
            CheckNotEntered(errorMessage);
            entered = true;
            return new Scope(this);
        }

        private void Exit()
        {
            entered = false;
        }

        private sealed class Scope : IDisposable
        {
            private readonly ReentrancyGuard _owner;

            internal Scope(ReentrancyGuard owner)
            {
                _owner = owner;
            }

            public void Dispose()
            {
                _owner.Exit();
            }
        }
    }
}