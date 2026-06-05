using System.Collections.Generic;

public class IDGenerator
{
    private ulong currentID = 0;
    private Queue<ulong> freeQueue = new Queue<ulong>();

    public ulong GenerateID()
    {
        if (freeQueue.Count > 0)
        {
            return freeQueue.Dequeue();
        }

        return ++currentID;
    }
}