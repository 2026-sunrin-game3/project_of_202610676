using System;

public class BTAction : BTNode
{
    readonly Func<NodeState> action;

    public BTAction(Func<NodeState> action)
    {
        this.action = action;
    }

    public override NodeState Evaluate()
    {
        return action();
    }
}
