# Learning Progress

## Current stage
C# fundamentals and introductory object-oriented programming — loops, arrays, methods, scope, and instance encapsulation practiced. **Next: references versus independent instances, then static versus instance members.**

## Validated evidence
- Traversed arrays with `for`, including index skips, sum and counter.
- Found the maximum element; tests returned 45 and -7, with a guard for empty arrays.
- Investigated compiler errors CS0029 and CS0165 and runtime `IndexOutOfRangeException`.
- Explained O(n) traversal and O(1) auxiliary space.
- Debugged in a conventional .NET 11 Console project in VS Code: read Locals, advanced with F10, used F5 to jump between loop iterations and F11 to enter a called method.
- Traced an incorrect discount calculation, verified the intermediate value 400 and corrected it to 40 for 20% of 200.
- In the multi-order discount exercise, located the logic that overwrote percentage discounts for rates >= 50 and confirmed the cause using the debugger. The student reported the exercise ready; full final output for all four orders was not provided.

- Implemented a countdown using `while (countdown != 0)` with `countdown--`, printing 10 through 1 and `Decolando!`; runtime output confirmed on 2026-11-20.

- Exercises 07–09: used `break` in a stock reserve scenario, `continue` to filter even orders, and reviewed `for` with array indices. The `for` condition and index/value distinction needed graduated hints; the later sales report was corrected successfully.
- Exercises 10–13: declared and called methods; practiced parameters, `void`, `decimal` and `bool` returns, direct boolean expressions, and `return`. Exercise 10 and 13 terminal output confirmed; 11 code reviewed, and 12 calculation output confirmed.
- Exercise 14: correctly implemented a static field and local/parameter scope; terminal output 7 and explanation of two successive calls validated.
- Exercise 15 (2026-11-30 local session): `Encapsulation/Encapsulation/Program.cs` was pushed in commit `7c9f074`. Defined class `Product` with private instance field `stock = 10` and public instance methods `ChangeStock(int amount)` and `ShowStock(string name)`. Created three independent objects and observed 10→5 (flip-flops), 10→30 (pants), and 10→1 (underwear), matching terminal output. The code does not yet validate negative inventory. Reference aliasing and `static` versus instance data not yet tested.

## Areas to reinforce
- Syntax recall, especially conditions, indexes, delimiters and type initialization.
- Predicting loop conditions versus body executions.
- Independent breakpoint selection, tracing between methods, and systematic regression testing.

## Debugger environment
- Windows, VS Code, C# Dev Kit, .NET 11.
- Single-file `.cs` debugging initially stalled after pausing on a breakpoint; the cause was not established.
- A conventional `DebugPractice` Console project enabled successful step-through debugging.
- Earlier .NET 10 build produced NU1903 warning for `Microsoft.DotNet.ILCompiler` 10.0.10; review package updates separately.

## Next task
In the next session, use a small runnable example to contrast **two independent `new Product()` instances** with **two variables referencing the same instance**. Then explore **`static` versus instance fields**. Keep work incremental, and avoid reassigning exercise numbers prematurely.

## Atlas API
Not started.

## Last updated
2026-11-30 (local session; GitHub commit timestamp 2026-12-01 UTC).
