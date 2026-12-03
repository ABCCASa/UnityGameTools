using System.Collections.Generic;
using UnityEngine;
using System;

namespace GameTools.DesignPatterns.CommandSystem
{
    public class CommandStack
    {
        private readonly List<CommandBase> commands = new();
        private int pointer;
        public int Count => commands.Count;
        private int _maxCommands;

        public int maxCommands
        {
            get => _maxCommands;
            set
            {
                _maxCommands = Mathf.Max(value, -1);
                OnMaxCommandsChange();
            }
        }

        public CommandStack(int maxCommands)
        {
            this.maxCommands = maxCommands;
        }

        /// <summary> 优先移除已经执行的command，其次再移除可以redo的command</summary>
        private void OnMaxCommandsChange()
        {
            if (maxCommands <= -1 || maxCommands >= commands.Count) return;
            int removeCount = commands.Count - maxCommands;
            int undoCount = pointer;
            int removeUndoCount = Mathf.Min(undoCount, removeCount);

            // 优先移除已经执行的command
          
            commands.RemoveRange(0, removeUndoCount);
            pointer -= removeUndoCount;
            removeCount -= removeUndoCount;

            //其次再移除可以redo的command
            if (removeCount > 0)
            {
                commands.RemoveRange(commands.Count - removeCount, removeCount);
            }
        }

        
        /// <summary> 添加并执行命令 </summary>
        /// <param name="command"></param>
        public void Add(CommandBase command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
           
            // 如果可存储的command 数量为0
            if (maxCommands == 0) return;
            
            // 移除pointer后的redo的内容
            ClearUnexecuteCommands();
            
            //把command 加到最后
            commands.Add(command);
            
            // 如果超出了则从头开始移除
            if (maxCommands >= 0 && commands.Count > maxCommands)
            {
                int removeCount = commands.Count - maxCommands;
                commands.RemoveRange(0, removeCount);
            }

            //pointer 移动到最后，目前所有command都是完成执行的状态
            pointer = commands.Count; 
            
            command.Execute();
        }


        public void ClearUnexecuteCommands()
        {
            if (pointer != commands.Count)
            {
                commands.RemoveRange(pointer, commands.Count - pointer); 
            }
        }

        public bool CanUndo()
        {
            return pointer > 0;
        }

        public bool Undo()
        {
            if (!CanUndo()) return false;
            pointer--;
            commands[pointer].Undo();
            return true;
        }

        public bool CanRedo()
        {
            return pointer < commands.Count;
        }

        public bool Redo()
        {
            if (!CanRedo()) return false;
            pointer++;
            commands[pointer-1].Execute();
            return true;
        }

        public void Clear()
        {
            pointer = 0;
            commands.Clear();
        }
    }
}