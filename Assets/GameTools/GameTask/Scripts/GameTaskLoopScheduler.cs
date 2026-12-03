using UnityEngine;
using GameTools.PlayerLoopManagement;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.PlayerLoop;
using System.Threading;

namespace GameTools.GameTask
{

    public readonly struct PlayerLoopAwaiter : IAwaiter
    {
        private readonly PlayerLoop loop;
        private readonly CancellationToken ctx;
        internal PlayerLoopAwaiter(PlayerLoop loop, CancellationToken ctx)
        {
            this.loop = loop;
            this.ctx = ctx;
        }
        public PlayerLoopAwaiter GetAwaiter() => this;
        
        public void OnCompleted(Action continuation)
        {
            if (loop==null) throw new InvalidOperationException("Cannot directly create PlayerLoopAwaiter.");
            loop.Register(continuation);
        }
       
        public void UnsafeOnCompleted(Action continuation)
        {
            if (loop==null) throw new InvalidOperationException("Cannot directly create PlayerLoopAwaiter.");
            loop.Register(continuation);
        }
        
        public bool IsCompleted => false;
        public void GetResult()
        {
            if (ctx.IsCancellationRequested) throw new OperationCanceledException();
        }
    }


    internal abstract class PlayerLoop
    {
        internal PlayerLoop() { }
        private Queue<Action> nextQueue = new(128);
        private Queue<Action> currentQueue = new(128);
        protected void BeforeAction()
        {
            (currentQueue, nextQueue) = (nextQueue, currentQueue); // Swap Queues
        }

        protected void AfterAction()
        {
            while (currentQueue.Count > 0)
            {
                var action = currentQueue.Dequeue();
                try { action(); } catch (Exception e) { Debug.LogException(e); }
            }
        }

        internal void Register(Action continuation)
        {
            nextQueue.Enqueue(continuation);
        }

        internal void Clear()
        {
            nextQueue.Clear();
            currentQueue.Clear();
        }
        internal abstract PlayerLoopAwaiter GetWaiter(CancellationToken ctx);
    }
    
    internal class PlayerLoop<TLoop> : PlayerLoop
    {
        private struct Before { }
        private struct After { }
        internal PlayerLoop()
        {
            if (PlayerLoopManager.Exist<Before>() || PlayerLoopManager.Exist<After>())
            {
                throw new InvalidOperationException("player loop 重复添加");
            }
            if (!PlayerLoopManager.InsertAdjacentTo<Before, TLoop>(BeforeAction, false))
            {
                throw new InvalidOperationException($"Failed to insert before {typeof(TLoop).Name}");
            }
            if (!PlayerLoopManager.InsertAdjacentTo<After, TLoop>(AfterAction, true))
            {
                throw new InvalidOperationException($"Failed to insert after {typeof(TLoop).Name}");
            }
        }

        internal override PlayerLoopAwaiter GetWaiter(CancellationToken ctx)
        {
            return new PlayerLoopAwaiter(this, ctx);
        }
    }

    internal static class GameTaskLoopScheduler
    {
        public static PlayerLoop update;
        public static PlayerLoop fixedUpdate;
        public static PlayerLoop lateUpdate;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void Init()
        {
            update = new PlayerLoop<Update.ScriptRunBehaviourUpdate>();
            fixedUpdate = new PlayerLoop<FixedUpdate.ScriptRunBehaviourFixedUpdate>();
            lateUpdate = new PlayerLoop<PreLateUpdate.ScriptRunBehaviourLateUpdate>();
            
            Application.quitting += () =>
            {
                update.Clear();
                fixedUpdate.Clear();
                lateUpdate.Clear();
            };
        }
    }
}