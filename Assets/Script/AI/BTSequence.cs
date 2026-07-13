using System.Collections.Generic;

public class BTSequence : BTNode
{
    readonly List<BTNode> children;

    public BTSequence(params BTNode[] nodes)
    {
        children = new List<BTNode>(nodes);
    }

    public override NodeState Evaluate()
    {
        foreach (var child in children)
        {
            NodeState state = child.Evaluate();
            if (state != NodeState.Success)
            {
                return state;
            }
        }
        return NodeState.Success;
    }
}
