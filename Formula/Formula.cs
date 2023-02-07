// Skeleton written by Joe Zachary for CS 3500, September 2013
// Read the entire skeleton carefully and completely before you
// do anything else!
// Version 1.1 (9/22/13 11:45 a.m.)
// Change log:
//  (Version 1.1) Repaired mistake in GetTokens
//  (Version 1.1) Changed specification of second constructor to
//                clarify description of how validation works
// (Daniel Kopta) 
// Version 1.2 (9/10/17) 
// Change log:
//  (Version 1.2) Changed the definition of equality with regards
//                to numeric tokens
//Full implementation by Lindsey Peterson, January 2023
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq.Expressions;

namespace SpreadsheetUtilities
{
    /// <summary>
    /// Represents formulas written in standard infix notation using standard precedence
    /// rules.  The allowed symbols are non-negative numbers written using double-precision
    /// floating-point syntax (without unary preceeding '-' or '+'); 
    /// variables that consist of a letter or underscore followed by 
    /// zero or more letters, underscores, or digits; parentheses; and the four operator
    /// symbols +, -, *, and /.  
    /// 
    /// Spaces are significant only insofar that they delimit tokens.  For example, "xy" is
    /// a single variable, "x y" consists of two variables "x" and y; "x23" is a single variable;
    /// and "x 23" consists of a variable "x" and a number "23".
    /// 
    /// Associated with every formula are two delegates:  a normalizer and a validator.The
    /// normalizer is used to convert variables into a canonical form, and the validator is used
    /// to add extra restrictions on the validity of a variable (beyond the standard requirement
    /// that it consist of a letter or underscore followed by zero or more letters, underscores,
    /// or digits.)  Their use is described in detail in the constructor and method comments.
    /// </summary>
    public class Formula
    {
        private readonly string formula;
        private readonly List<string> formulaTokens;
        private readonly List<string> variables;
        private readonly Func<string, string> normalize;
        private readonly Func<string, bool> isValid;

        /// <summary>
        /// Creates a Formula from a string that consists of an infix expression written as
        /// described in the class comment.  If the expression is syntactically invalid,
        /// throws a FormulaFormatException with an explanatory Message.
        /// 
        /// The associated normalizer is the identity function, and the associated validator
        /// maps every string to true.  
        /// </summary>
        public Formula(String formula) :
            this(formula, s => s, s => true)
        {
        }

        /// <summary>
        /// Creates a Formula from a string that consists of an infix expression written as
        /// described in the class comment.  If the expression is syntactically incorrect,
        /// throws a FormulaFormatException with an explanatory Message.
        /// 
        /// The associated normalizer and validator are the second and third parameters,
        /// respectively.  
        /// 
        /// If the formula contains a variable v such that normalize(v) is not a legal variable, 
        /// throws a FormulaFormatException with an explanatory message. 
        /// 
        /// If the formula contains a variable v such that isValid(normalize(v)) is false,
        /// throws a FormulaFormatException with an explanatory message.
        /// 
        /// Suppose that N is a method that converts all the letters in a string to upper case, and
        /// that V is a method that returns true only if a string consists of one letter followed
        /// by one digit.  Then:
        /// 
        /// new Formula("x2+y3", N, V) should succeed
        /// new Formula("x+y3", N, V) should throw an exception, since V(N("x")) is false
        /// new Formula("2x+y3", N, V) should throw an exception, since "2x+y3" is syntactically incorrect.
        /// </summary>
        public Formula(String formula, Func<string, string> normalize, Func<string, bool> isValid)
        {
            this.normalize = normalize;
            this.isValid = isValid;
            formulaTokens = GetTokens(formula).ToList<string>();
            CheckValidFormula(formula);
            variables = new List<string>();
            ///build up a "normalized" version of the formula to store in the field
            StringBuilder sb = new();
            foreach(string token in formulaTokens)
            {
                if (IsOperator(token) || token == "(" || token == ")")
                {
                    sb.Append(token);
                }
                if (IsVariable(normalize(token)))
                {
                    sb.Append(normalize(token));
                    variables.Add(normalize(token));
                }
                if (Double.TryParse(token, out double doubVal))
                {
                    sb.Append(doubVal);
                }
            }
            this.formula = sb.ToString();
        }

        /// <summary>
        /// Evaluates this Formula, using the lookup delegate to determine the values of
        /// variables.  When a variable symbol v needs to be determined, it should be looked up
        /// via lookup(normalize(v)). (Here, normalize is the normalizer that was passed to
        /// the constructor.)
        /// 
        /// For example, if L("x") is 2, L("X") is 4, and N is a method that converts all the letters
        /// in a string to upper case:
        /// 
        /// new Formula("x+7", N, s => true).Evaluate(L) is 11
        /// new Formula("x+7").Evaluate(L) is 9
        /// 
        /// Given a variable symbol as its parameter, lookup returns the variable's value
        /// (if it has one) or throws an ArgumentException (otherwise).
        /// 
        /// If no undefined variables or divisions by zero are encountered when evaluating
        /// this Formula, the value is returned.  Otherwise, a FormulaError is returned.
        /// The Reason property of the FormulaError should have a meaningful explanation.
        ///
        /// This method should never throw an exception.
        /// </summary>
        public object Evaluate(Func<string, double> lookup)
        {
            Stack<double> valStack = new Stack<double>();
            Stack<string> operatorStack = new Stack<string>();
            IEnumerable<string> tokens = GetTokens(formula);
            foreach (string substring in tokens) /// I referred to w3schools.com to learn how to make this loop
            {
                if (double.TryParse(substring, out double doub)) /// I referred to learn.microsoft.com to learn how to compare types and parse and tryparse methods
                {
                    try
                    {
                        EvaluateDouble(doub, valStack, operatorStack);
                        continue;
                    }
                    catch
                    {
                        return new FormulaError("cannot divide by 0");
                    } 
                }

                if (IsVariable(normalize(substring))) ///found on learn.microsoft.com
                {
                    double variableVal = 0;
                    try 
                    {
                        variableVal = lookup(normalize(substring));
                    }
                    catch /// if the delegate cannot find a value for the variable, throw exception
                    {
                        return new FormulaError("value of the variable was not found");
                    }
                    try
                    {
                        EvaluateDouble(variableVal, valStack, operatorStack);
                    }
                    catch
                    {
                        return new FormulaError("cannot divide by 0");
                    }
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
                    try
                    {
                        EvaluateRightPar(valStack, operatorStack);
                        continue;
                    }
                    catch
                    {
                        return new FormulaError("cannot divide by 0");
                    }
                }
            }
            ///Now we have gone through all the tokens, so if there is one more operation left, perform it
            if (operatorStack.TryPeek(out string finalOperator))
            {
                AddOrSubtract(valStack, operatorStack);
            }
            return valStack.Pop();
        }

        /// <summary>
        /// Part of the larger Evaluate algorithm. Handles the case where the next item in the expression is an integer.
        /// </summary>
        /// <param name="currentNum">The integer in the infix expression we are looking at.</param>
        /// <param name="valStack">The stack holding the values in the infix expression.</param>
        /// <param name="operatorStack">The stack holding the operators in the infix expression.</param>
        /// <returns>none</returns>
        private static void EvaluateDouble(double currentNum, Stack<double> valStack, Stack<string> operatorStack)
        {
            ///if there is nothing on the operator stack, push the new value onto the stack
            if (!operatorStack.TryPeek(out string currentOp))
            {
                valStack.Push(currentNum);
                return;
            }
            ///if there is multiplication or division on the operator stack, perform the operation. If not, push the new value.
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
        private static void EvaluateRightPar(Stack<double> valStack, Stack<string> operatorStack)
        {
            string currentOp = operatorStack.Peek();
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

        /// <summary>
        /// Adds or subtracts two numbers at the top of the value stack accordingly.
        /// </summary>
        /// <param name="valStack">The value stack used for the whole computation.</param>
        /// <param name="operatorStack">The operator stack used for the whole computation.</param>
        private static void AddOrSubtract(Stack<double> valStack, Stack<string> operatorStack)
        {
            double secondVal = valStack.Pop();
            double firstVal = valStack.Pop();
            string op = operatorStack.Pop();
            if (op.Equals("+"))
            {
                valStack.Push(firstVal + secondVal);
            }
            else
            {
                valStack.Push(firstVal - secondVal);
            }
        }

        /// <summary>
        /// Multiplies or divides two numbers at the top of the value stack accordingly.
        /// </summary>
        /// <param name="currentNum">The number not yet added to the value stack</param>
        /// <param name="valStack">The stack holding values to compute the infix expression.</param>
        /// <param name="operatorStack">The stack holding the operators to compute the infix expression.</param>
        private static void MultOrDivide(double currentNum, Stack<double> valStack, Stack<string> operatorStack)
        {
            string nextOperator = operatorStack.Pop();
            double prevVal = valStack.Pop();
            if (nextOperator.Equals("/"))
            {
                if (currentNum == 0) ///info about dividing by zero with doubles from stackoverflow.com
                {
                    throw new Exception();
                }
                else
                {
                    valStack.Push(prevVal / currentNum);
                }
            }
            else
            {
                valStack.Push(prevVal * currentNum);
            }
        }

        /// <summary>
        /// Enumerates the normalized versions of all of the variables that occur in this 
        /// formula.  No normalization may appear more than once in the enumeration, even
        /// if it appears more than once in this Formula.
        /// 
        /// For example, if N is a method that converts all the letters in a string to upper case:
        /// 
        /// new Formula("x+y*z", N, s => true).GetVariables() should enumerate "X", "Y", and "Z"
        /// new Formula("x+X*z", N, s => true).GetVariables() should enumerate "X" and "Z".
        /// new Formula("x+X*z").GetVariables() should enumerate "x", "X", and "z".
        /// </summary>
        public IEnumerable<String> GetVariables()
        {
            return variables;
        }

        /// <summary>
        /// Returns a string containing no spaces which, if passed to the Formula
        /// constructor, will produce a Formula f such that this.Equals(f).  All of the
        /// variables in the string should be normalized.
        /// 
        /// For example, if N is a method that converts all the letters in a string to upper case:
        /// 
        /// new Formula("x + y", N, s => true).ToString() should return "X+Y"
        /// new Formula("x + Y").ToString() should return "x+Y"
        /// </summary>
        public override string ToString()
        {
            return formula;
        }

        /// <summary>
        ///  <change> make object nullable </change>
        ///
        /// If obj is null or obj is not a Formula, returns false.  Otherwise, reports
        /// whether or not this Formula and obj are equal.
        /// 
        /// Two Formulae are considered equal if they consist of the same tokens in the
        /// same order.  To determine token equality, all tokens are compared as strings 
        /// except for numeric tokens and variable tokens.
        /// Numeric tokens are considered equal if they are equal after being "normalized" 
        /// by C#'s standard conversion from string to double, then back to string. This 
        /// eliminates any inconsistencies due to limited floating point precision.
        /// Variable tokens are considered equal if their normalized forms are equal, as 
        /// defined by the provided normalizer.
        /// 
        /// For example, if N is a method that converts all the letters in a string to upper case:
        ///  
        /// new Formula("x1+y2", N, s => true).Equals(new Formula("X1  +  Y2")) is true
        /// new Formula("x1+y2").Equals(new Formula("X1+Y2")) is false
        /// new Formula("x1+y2").Equals(new Formula("y2+x1")) is false
        /// new Formula("2.0 + x7").Equals(new Formula("2.000 + x7")) is true
        /// </summary>
        public override bool Equals(object? obj)
        {
            if (obj == null || !(obj is Formula))
            {
                return false;
            }
            return (formula == obj.ToString());
        }

        /// <summary>
        ///   <change> We are now using Non-Nullable objects.  Thus neither f1 nor f2 can be null!</change>
        /// Reports whether f1 == f2, using the notion of equality from the Equals method.
        /// 
        /// </summary>
        public static bool operator ==(Formula f1, Formula f2)
        {
            return (f1.ToString() == f2.ToString());
        }

        /// <summary>
        ///   <change> We are now using Non-Nullable objects.  Thus neither f1 nor f2 can be null!</change>
        ///   <change> Note: != should almost always be not ==, if you get my meaning </change>
        ///   Reports whether f1 != f2, using the notion of equality from the Equals method.
        /// </summary>
        public static bool operator !=(Formula f1, Formula f2)
        {
            return !(f1 == f2);
        }

        /// <summary>
        /// Returns a hash code for this Formula.  If f1.Equals(f2), then it must be the
        /// case that f1.GetHashCode() == f2.GetHashCode().  Ideally, the probability that two
        /// randomly-generated unequal Formulae have the same hash code should be extremely small.
        /// </summary>
        public override int GetHashCode()
        {
            return formula.GetHashCode();
        }

        /// <summary>
        /// Given an expression, enumerates the tokens that compose it.  Tokens are left paren;
        /// right paren; one of the four operator symbols; a string consisting of a letter or underscore
        /// followed by zero or more letters, digits, or underscores; a double literal;and anything that doesn't
        /// match one of those patterns.  There are no empty tokens, and no token contains white space.
        /// </summary>
        private static IEnumerable<string> GetTokens(String formula)
        {
            // Patterns for individual tokens
            String lpPattern = @"\(";
            String rpPattern = @"\)";
            String opPattern = @"[\+\-*/]";
            String varPattern = @"[a-zA-Z_](?: [a-zA-Z_]|\d)*";
            String doublePattern = @"(?: \d+\.\d* | \d*\.\d+ | \d+ ) (?: [eE][\+-]?\d+)?";
            String spacePattern = @"\s+";
            // Overall pattern
            String pattern = String.Format("({0}) | ({1}) | ({2}) | ({3}) | ({4}) | ({5})", lpPattern, rpPattern, opPattern, varPattern, doublePattern, spacePattern);
            // Enumerate matching tokens that don't consist solely of white space.
            foreach (String s in Regex.Split(formula, pattern, RegexOptions.IgnorePatternWhitespace))
            {
                if (!Regex.IsMatch(s, @"^\s*$", RegexOptions.Singleline))
                {
                    yield return s;
                }
            }
        }

        /// <summary>
        /// verifies if the formula is a valid infix expression within algorithm constraints.
        /// </summary>
        /// <param name="formula"></param>
        private void CheckValidFormula(string formula)
        {
            /// one token rule
            if (formulaTokens.Count() == 0)
            {
                throw new FormulaFormatException("Formula has no tokens");
            }

            ///first token rule
            string firstItem = formulaTokens[0];
            if (firstItem != "(" && !IsVariable(normalize(firstItem)) && !IsNumber(firstItem))
            {
                throw new FormulaFormatException("The first token in formula is not valid");
            }

            /// last token rule
            string lastItem = formulaTokens.Last<string>();
            if (lastItem != ")" && !IsVariable(normalize(lastItem)) && !IsNumber(lastItem))
            {
                throw new FormulaFormatException("The last token in formula is not valid");
            }

            int leftParCount = 0;
            int rightParCount = 0;
            string prevToken = null;
            foreach (string token in formulaTokens)
            {
                /// specific token rule
                if (!(token == "(" || token == ")" || IsOperator(token) || IsVariable(normalize(token)) || IsNumber(token)))
                {
                    throw new FormulaFormatException("Formula contains an invalid token.");
                }

                /// right parentheses rule
                if (token == "(")
                {
                    leftParCount++;
                }

                ///matching parentheses rule
                if (token == ")")
                {
                    rightParCount++;
                    if (rightParCount > leftParCount)
                    {
                        throw new FormulaFormatException("formula contains an extra right parenthesis");
                    }
                }

                ///following rules
                if (prevToken != null)
                {
                    if (prevToken == "(" || IsOperator(prevToken))
                    {
                        if (!((token == "(") || IsVariable(normalize(token)) || IsNumber(token)))
                        {
                            throw new FormulaFormatException("formula has a left parenthesis or an operator " +
                                "followed by something that is not a number or left parenthesis");
                        }
                    }
                    if (prevToken == ")" || IsNumber(prevToken) || IsVariable(normalize(prevToken)))
                    {
                        if (!((token == ")") || IsOperator(token)))
                        {
                            throw new FormulaFormatException("formula has a closing parenthesis or a number " +
                                "followed by something other than a closing parenthesis or an operator");
                        }
                    }
                }
                prevToken = token;
            } 
            if (leftParCount != rightParCount)
            {
                throw new FormulaFormatException("formula has an odd number of parentheses");
            }
        }

        /// <summary>
        /// determines if a string token is either +, -, *, or /
        /// </summary>
        /// <param name="token">the token we are analyzing</param>
        /// <returns>bool, whether or not token is a mathematical operator</returns>
        private static bool IsOperator(string token)
        {
            return (token == "+" || token == "-" || token == "*" || token == "/");
        }

        /// <summary>
        /// allows CheckValidFormula to determine if something is a number without the out parameter in double.TryParse
        /// that is not needed in the method. Also increases readability of the method
        /// </summary>
        /// <param name="token">the token we are checking to see if it is a number</param>
        /// <returns>bool, whether or not the token is a number</returns>
        private static bool IsNumber(string token)
        {
            return double.TryParse(token, out _);
        }

        /// <summary>
        /// A method for determining if a given token is a variable. The regex expression
        /// string is the valid form of a variable name.
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private bool IsVariable(string token)
        {
            return (Regex.IsMatch(token, @"^[a-zA-Z_]+\d+$") && isValid(token));
        }
    }
}