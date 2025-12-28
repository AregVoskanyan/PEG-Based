namespace PEG_Based
{
    public class Interpreter
    {
        public int Run(Node root)
        {
            return root.Evaluate();
        }
    }
}
