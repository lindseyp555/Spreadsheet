using FormulaEvaluator;

if (!(Evaluator.Evaluate("5+5", null) == 10)) Console.WriteLine("Test 1 failed");
else Console.WriteLine("Test 1 passed");
if (!(Evaluator.Evaluate("5*5", null) == 25)) Console.WriteLine("Test 2 failed");
else Console.WriteLine("Test 2 passed");
if (!(Evaluator.Evaluate("5/5", null) == 1)) Console.WriteLine("Test 3 failed");
else Console.WriteLine("Test 3 passed");
