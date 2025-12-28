namespace PEG_Based
{
    public class Parser
    {
        private string _input;
        private int _pos;

        public Parser(string input)
        {
            _input = input.Replace(" ", ""); // remove spaces
            _pos = 0;
        }

        public Node ParseExpression() => ParseAddSub();

        private Node ParseAddSub()
        {
            var node = ParseMulDiv();
            while (_pos < _input.Length)
            {
                char c = _input[_pos];
                if (c == '+' || c == '-')
                {
                    _pos++;
                    var right = ParseMulDiv();
                    node = new BinaryOpNode(c.ToString(), node, right);
                }
                else break;
            }
            return node;
        }

        private Node ParseMulDiv()
        {
            var node = ParseNumber();

            while (_pos < _input.Length)
            {
                char c = _input[_pos];
                if (c == '*' || c == '/')
                {
                    _pos++;
                    var right = ParseNumber();
                    node = new BinaryOpNode(c.ToString(), node, right);
                }
                else break;
            }
            return node;
        }

        private Node ParseNumber()
        {
            int start = _pos;
            while (_pos < _input.Length && char.IsDigit(_input[_pos])) _pos++;
            string numStr = _input[start.._pos];
            return new NumberNode(int.Parse(numStr));
        }
    }
}
