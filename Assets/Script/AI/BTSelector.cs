using System.Collections.Generic;

public class BTSelector : BTNode
{
    readonly List<BTNode> children;

    public BTSelector(params BTNode[] nodes)
    {
        children = new List<BTNode>(nodes);
    }

    public override NodeState Evaluate()
    {
        foreach (var child in children)
        {
            NodeState state = child.Evaluate();
            if (state != NodeState.Failure)
            {
                return state;
            }
        }
        return NodeState.Failure;
    }
}
