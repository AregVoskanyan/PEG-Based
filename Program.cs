namespace PEG_Based
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an arithmetic expression (e.g., 1+2*3):");
            string input = Console.ReadLine();

            Parser parser = new Parser(input);
            Node root = parser.ParseExpression();

            Interpreter interp = new Interpreter();
            int result = interp.Run(root);

            Console.WriteLine($"Result: {result}");

            //Տվյալ առաջադրանքի շրջանակներում ես իրականացրել եմ PEG - ի վրա հիմնված ռեկուրսիվ իջնող վերլուծիչ

            //Վերլուծիչը հերթականությամբ կարդում է մուտքային տեքստը, օգտագործելով դիրքի ցուցիչ(_pos) և կառուցում է AST (Abstract Syntax Tree)

            //Ստացված ծառը փոխանցվում է iterpretator-ին, որը հաշվարկում է արտահայտության արդյունքը

            //Այսպիսով իրականացվում է պարզ լեզվի ծանիչ և գործարկիչ՝ առանց կենտրոնական թարգմանչի
        }
    }
}
