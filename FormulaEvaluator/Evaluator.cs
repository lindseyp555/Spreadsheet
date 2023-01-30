using System.Data.SqlTypes;
using System.Text.RegularExpressions;

namespace FormulaEvaluator
{
    /// <summary>
    /// A class designed to compute the value of an infix expression inside a spreadsheet
    /// </summary>
    public static class Evaluator
    {

        public delegate int Lookup(string variableName);

        /// <summary>
        /// A function for evaluating infix math expressions, designed to be used in a spreadsheet.
        /// </summary>
        /// <param name="expression">The infix expression we want to evaluate.</param>
        /// <param name="variableEvaluator">A delegate designed to return the integer value of a variable.</param>
        /// <returns>The value of the infix expression.</returns>
        /// <exception cref="ArgumentException">Thrown anytime a user inputs an invalid expression.</exception>
        public static int Evaluate(string expression, Lookup variableEvaluator)
        {
            Stack<int> valStack = new Stack<int>();
            Stack<string> operatorStack = new Stack<string>();
            string[] substrings = Regex.Split(expression, "(\\()|(\\))|(-)|(\\+)|(\\*)|(/)");
            string pattern = @"[a-zA-Z]+\d+";
            foreach (string substring in substrings) /// I referred to w3schools.com to learn how to make this loop
            {
                substring.Trim(); /// peer told me about this method
                ///this set of if statements determines what type the token is, and does the proper operations for each
                if (substring.Equals(""))
                {
                    continue;
                }
                if (Int32.TryParse(substring, out int integer)) /// I referred to learn.microsoft.com to learn how to compare types and parse and tryparse methods
                {
                    EvaluateInt(integer, valStack, operatorStack);
                    continue;
                }

                if (Regex.IsMatch(substring, pattern)) ///found on learn.microsoft.com
                {
                    int variableVal = 0;
                    try
                    {
                        variableVal = variableEvaluator(substring);
                    }
                    catch /// if the delegate cannot find a value for the variable, throw exception
                    {
                        throw new ArgumentException();
                    }
                    
                    EvaluateInt(variableVal, valStack, operatorStack);
                    continue;
                }

                if (substring.Equals("+") || substring.Equals("-"))
                {
                    if (operatorStack.TryPeek(out string nextOp))
                    {
                        if (nextOp.Equals("+") || nextOp.Equals("-"))
                        {
                            AddOrSubtract(valStack, operatorStack);
                        }
                    }
                    operatorStack.Push(substring);
                    continue;
                }

                if (substring.Equals("*") || substring.Equals("/") || substring.Equals("("))
                {
                    operatorStack.Push(substring);
                    continue;
                }

                if (substring.Equals(")"))
                {
                    EvaluateRightPar(valStack, operatorStack);
                    continue;
                }

                ///the code will only get to this point if the token is a bad token, so throw exception
                throw new ArgumentException();
            }
            ///Now we have gone through all the tokens, so if there is one more operation left, perform it
            if (operatorStack.TryPeek(out string finalOperator))
            {
                AddOrSubtract(valStack, operatorStack);
            }
            if (!(valStack.TryPop(out int result)))
            {
                throw new ArgumentException();
            }
            if (valStack.Count > 0)
            {
                throw new ArgumentException();
            }
            return result;
        }

        /// <summary>
        /// Part of the larger Evaluate algorithm. Handles the case where the next item in the expression is an integer.
        /// </summary>
        /// <param name="currentNum">The integer in the infix expression we are looking at.</param>
        /// <param name="valStack">The stack holding the values in the infix expression.</param>
        /// <param name="operatorStack">The stack holding the operators in the infix expression.</param>
        /// <returns>none</returns>
        private static void EvaluateInt(int currentNum, Stack<int> valStack, Stack<string> operatorStack)
        {
            ///if there is nothing on the operator stack, push the new value onto the stack
            if (!operatorStack.TryPeek(out string currentOp))
            {
                valStack.Push(currentNum);
                return;
            }
            ///if there is multiplication or division on the operator stack, perform the operation. If not, push the new operation.
            if (currentOp == "/" || currentOp == "*")
            {
                MultOrDivide(currentNum, valStack, operatorStack);
            }

            else
            {
                valStack.Push(currentNum);
            }
        }

        /// <summary>
        /// Handles the evaluation case where the current token is a right parenthesis
        /// </summary>
        /// <param name="valStack">The value stack used for the whole computation.</param>
        /// <param name="operatorStack">The operator stack used for the whole computation.</param>
        private static void EvaluateRightPar(Stack<int> valStack, Stack<string> operatorStack)
        {
            try
            {
                ///right parenthesis should be paired with another one, so if not throw exception
                if (!operatorStack.TryPeek(out string currentOp))
                {
                    throw new ArgumentException();
                }
                ///perform the addition or subtraction that is inside the parentheses
                if (currentOp.Equals("+") || currentOp.Equals("-"))
                {
                    AddOrSubtract(valStack, operatorStack);
                }
                ///get rid of left parenthesis, check if we need to multiply or divide with the value that was inside parentheses
                operatorStack.Pop();
                operatorStack.TryPeek(out currentOp);
                if (currentOp == null)
                {
                    return;
                }
                if (currentOp.Equals("*") || currentOp.Equals("/"))
                {
                    MultOrDivide(valStack.Pop(), valStack, operatorStack);
                }
            }
            catch
            {
                throw new ArgumentException();
            }
            
        }

        /// <summary>
        /// Adds or subtracts two numbers at the top of the value stack accordingly.
        /// </summary>
        /// <param name="valStack">The value stack used for the whole computation.</param>
        /// <param name="operatorStack">The operator stack used for the whole computation.</param>
        private static void AddOrSubtract(Stack<int> valStack, Stack<string> operatorStack)
        {
            ///if we don't have two values on the valStack when this method is called, a bad argument was input, so throw exception
            try
            {
                int secondVal = valStack.Pop();
                int firstVal = valStack.Pop();
                if (operatorStack.Peek().Equals("+"))
                {
                    operatorStack.Pop();
                    valStack.Push(firstVal + secondVal);
                }
                else
                {
                    operatorStack.Pop();
                    valStack.Push(firstVal - secondVal);
                }
            }
            catch
            {
                throw new ArgumentException();
            }
            
        }

        /// <summary>
        /// Multiplies or divides two numbers at the top of the value stack accordingly.
        /// </summary>
        /// <param name="valStack">The value stack used for the whole computation.</param>
        /// <param name="operatorStack">The operator stack used for the whole computation.</param>
        private static void MultOrDivide(int currentNum, Stack<int> valStack, Stack<string> operatorStack)
        {
            ///if we cannot pop values off the operator stack or val stack a bad argument was input, so throw exception
            try
            {
                string nextOperator = operatorStack.Pop();
                int prevVal = valStack.Pop();
                if (nextOperator.Equals("/"))
                {
                    valStack.Push(prevVal / currentNum);
                }
                else
                {
                    valStack.Push(prevVal * currentNum);
                }
            }
            catch
            {
                throw new ArgumentException();
            }
            
        }

    }

}