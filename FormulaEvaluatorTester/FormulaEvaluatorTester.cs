using FormulaEvaluator;

if (!(Evaluator.Evaluate("5+5", null) == 10)) Console.WriteLine("Test 1 failed");
else Console.WriteLine("Test 1 passed");

if (!(Evaluator.Evaluate("5*5", null) == 25)) Console.WriteLine("Test 2 failed");
else Console.WriteLine("Test 2 passed");

if (!(Evaluator.Evaluate("5/5", null) == 1)) Console.WriteLine("Test 3 failed");
else Console.WriteLine("Test 3 passed");

if (!(Evaluator.Evaluate("x", (x) => 3) == 3)) Console.WriteLine("Test 4 failed");
else Console.WriteLine("Test 4 passed");

if (!(Evaluator.Evaluate("5", null) == 5)) Console.WriteLine("Test 5 failed");
else Console.WriteLine("Test 5 passed");

if (!(Evaluator.Evaluate("stella+5", (x) => 4) == 9)) Console.WriteLine("Test 6 failed");
else Console.WriteLine("Test 6 passed");

if (!(Evaluator.Evaluate("5+15/3", null) == 10)) Console.WriteLine("Test 7 failed");
else Console.WriteLine("Test 7 passed");

if (!(Evaluator.Evaluate("5+stella/3", (x) => 15) == 10)) Console.WriteLine("Test 8 failed");
else Console.WriteLine("Test 8 passed");

if (!(Evaluator.Evaluate("(((1)))", null) == 1)) Console.WriteLine("Test 9 failed");
else Console.WriteLine("Test 9 passed");

if (!(Evaluator.Evaluate("5-5", null) == 0)) Console.WriteLine("Test 10 failed");
else Console.WriteLine("Test 10 passed");
