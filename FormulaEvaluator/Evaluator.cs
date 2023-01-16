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
            Stack<int> valStack = new Stack<int>();
            Stack<string> operatorStack = new Stack<string>();
            string[] substrings = Regex.Split(expression, "(\\()|(\\))|(-)|(\\+)|(\\*)|(/)");
            foreach (string substring in substrings) // I referred to w3schools.com to learn how to make this loop
            {
                if (Int32.TryParse(substring, out int i)) // I referred to learn.microsoft.com to learn how to compare types and parse and tryparse methods
                {
                    Evaluate(i, valStack, operatorStack);
                }

                if (substring.Equals("*") || substring.Equals("/") || substring.Equals("("))
                {
                    operatorStack.Push(substring);
                }
            }
            return 0;
        }

        /// <summary>
        /// Handles the case where the next item in the expression is an integer.
        /// </summary>
        /// <param name="currentNum">The integer in the infix expression we are looking at.</param>
        /// <param name="valStack">The stack holding the values in the infix expression.</param>
        /// <param name="operatorStack">The stack holding the operators in the infix expression.</param>
        /// <returns>none</returns>
        private static void Evaluate(int currentNum, Stack<int> valStack, Stack<string> operatorStack)
        {
            if (operatorStack.Peek().Equals("/") || operatorStack.Peek().Equals("*")) /// works I'm pretty sure, but find a neater way if time
            {
                string nextOperator = operatorStack.Pop();
                int prevVal = valStack.Pop();
                if (operatorStack.Peek().Equals("/"))
                {
                    valStack.Push(prevVal / currentNum);
                }
                else
                {
                    valStack.Push(prevVal * currentNum);
                }
            }

            else
            {
                valStack.Push(currentNum);
            }
        }

    }

}