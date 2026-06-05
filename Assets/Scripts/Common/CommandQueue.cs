using System.Collections.Generic;

public abstract class Command
{
    abstract public bool IsExcuted { get; }
    abstract public bool IsCompleted { get; }

    abstract public void Execute();
    abstract public void Undo();
}

public class BatchCommand : Command
{
    List<Command> commands = new();

    public override bool IsExcuted
    {
        get
        {
            foreach (var command in commands)
            {
                if (!command.IsExcuted)
                {
                    return false;
                }
            }
            return true;
        }
    }

    public override bool IsCompleted
    {
        get
        {
            foreach (var command in commands)
            {
                if (!command.IsCompleted)
                {
                    return false;
                }
            }

            return true;
        }
    }

    public BatchCommand() { }

    public BatchCommand(IEnumerable<Command> commands)
    {
        this.commands.AddRange(commands);
    }

    public void AddCommand(Command command)
    {
        commands.Add(command);
    }

    override public void Execute()
    {
        foreach (var command in commands)
        {
            command.Execute();
        }
    }

    override public void Undo()
    {
        for (int i = commands.Count - 1; i >= 0; i--)
        {
            commands[i].Undo();
        }
    }
}

public class CommandQueue
{
    uint historyLimit;

    Queue<Command> commandQueue = new();
    LinkedList<Command> commandHistory = new();
    LinkedListNode<Command> undoTarget;

    public CommandQueue(uint historyLimit = 20)
    {
        this.historyLimit = historyLimit;
    }

    public bool HasCommand()
    {
        return commandQueue.Count > 0;
    }

    public Command Peek()
    {
        return commandQueue.Peek();
    }

    public void ExecutePeek()
    {
        Command command = commandQueue.Peek();
        command.Execute();
    }

    public void Dequeue()
    {
        Command command = commandQueue.Dequeue();

        if (historyLimit > 0)
        {
            commandHistory.AddLast(command);
            if (commandHistory.Count > historyLimit)
            {
                commandHistory.RemoveFirst();
            }
        }

        undoTarget = commandHistory.Last;
    }

    public void Enqueue(Command command)
    {
        if (undoTarget != commandHistory.Last)
        {
            var node = undoTarget?.Next;
            while (node != null)
            {
                var next = node.Next;
                commandHistory.Remove(node);
                node = next;
            }
        }

        commandQueue.Enqueue(command);
    }

    public void Undo()
    {
        if (undoTarget == null)
        {
            return;
        }

        undoTarget.Value.Undo();
        undoTarget = undoTarget.Previous;
    }

    public void Redo()
    {
        if (undoTarget == null || undoTarget.Next == null)
        {
            return;
        }

        undoTarget.Next.Value.Execute();
        undoTarget = undoTarget.Next;
    }

    public void Clear()
    {
        commandQueue.Clear();
        commandHistory.Clear();
        undoTarget = null;
    }
}