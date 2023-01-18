using FormulaEvaluator;

if (!(Evaluator.Evaluate("5+5", null) == 10)) Console.WriteLine("Test 1 failed");
if (!(Evaluator.Evaluate("5*5", null) == 25)) Console.WriteLine("Test 2 failed");
if (!(Evaluator.Evaluate("5/5", null) == 1)) Console.WriteLine("Test 3 failed");
