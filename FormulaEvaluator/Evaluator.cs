using System.Text.RegularExpressions;

namespace FormulaEvaluator
{
    /// <summary>
    /// A class for evaluating infix expressions.
    /// </summary>
    public static class Evaluator
    {
        /// <summary>
        /// Takes in a string infix expression and evaluates it.
        /// </summary>
        /// <returns> The value of the given infix expression. </returns>
        public static int Evaluate(string expression)
        {
            Stack<string> valStack = new Stack<string>();
            Stack<string> operatorStack = new Stack<string>();
            string[] substrings = Regex.Split(expression, "(\\()|(\\))|(-)|(\\+)|(\\*)|(/)");
            foreach (string substring in substrings) // I referred to w3schools.com to learn how to make this loop
            {
                if (substring.GetType().Equals(typeof(int))) // I referred to learn.microsoft.com to learn how to compare types
                {
                    //call a method designed to handle the integer cases
                }
            }
            return 0;
        }

    }

}