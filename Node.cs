namespace PEG_Based
{
    public abstract class Node
    {
        public abstract int Evaluate();
    }

    public class NumberNode : Node
    {
        public int Value { get; }
        public NumberNode(int value) => Value = value;
        public override int Evaluate() => Value;
    }

    public class BinaryOpNode : Node
    {
        public string Op { get; }
        public Node Left { get; }
        public Node Right { get; }

        public BinaryOpNode(string op, Node left, Node right)
        {
            Op = op;
            Left = left;
            Right = right;
        }

        public override int Evaluate()
        {
            return Op switch
            {
                "+" => Left.Evaluate() + Right.Evaluate(),
                "-" => Left.Evaluate() - Right.Evaluate(),
                "*" => Left.Evaluate() * Right.Evaluate(),
                "/" => Left.Evaluate() / Right.Evaluate(),
                _ => 0
            };
        }
    }
}
