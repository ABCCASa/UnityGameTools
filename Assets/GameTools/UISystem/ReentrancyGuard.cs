using System;
using UnityEngine;
namespace GameTools.UISystem
{
    internal class ReentrancyGuard
    {
        private static string defaultErrorMessage = "Reentrant call detected.";
        public bool isExclusive = false;
        public int isShare = 0;
       
        public IDisposable Enter(bool exclusive, string errorMessage = null)
        {
            if (isExclusive || (exclusive && isShare != 0))
            {
                if (errorMessage == null) errorMessage = defaultErrorMessage;
                throw new InvalidOperationException(errorMessage);
            }

            if (exclusive) isExclusive = true;
            else  isShare += 1;
            return new Scope(this, exclusive);
        }


        private sealed class Scope : IDisposable
        {
            private readonly ReentrancyGuard owner;
            private readonly bool isExclusive;
            internal Scope(ReentrancyGuard owner, bool exclusive)
            {
                this.owner = owner;
                isExclusive = exclusive;
            }

            public void Dispose()
            {
                if (isExclusive) owner.isExclusive = false;
                else owner.isShare -= 1;


            }
        }
    }
}