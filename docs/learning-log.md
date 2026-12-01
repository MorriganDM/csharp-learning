# Learning Log — C# / .NET

## 2026-11-19 — Initial setup

### Activities
- Established the learning methodology.
- Created the `csharp-learning` GitHub repository.
- Started organizing permanent study documentation.
- Practiced reading a `for` loop involving array bounds.

### Observations
- Identified a potential boundary problem in array iteration.
- Further practice was needed to distinguish valid indices, loop conditions, and runtime exceptions.

### Next session
Continue the array-boundary debugging exercise, then progress according to demonstrated understanding.

## 2026-11-19 — Fundamentals: arrays, loops, conditions, and debugging setup

### Activities and evidence
- Practiced predicting `for` loop iteration counts, indices, and outputs; corrected misunderstandings about loop conditions and increments.
- **Exercise 02 — every other array element:** implemented and ran a loop over `{ 5, 10, 15, 20, 25, 30 }`, printing `5, 15, 25` and a counter of `3`.
- **Exercise 03 — array sum:** implemented an accumulator in a `for` loop over `{ 4, 8, 12, 16, 20 }`; execution returned `Total = 60`.
- **Exercise 04 — maximum element:** implemented a running maximum; execution returned `45` for the original data and `-7` for a negative-only array. Added a length guard; an empty array returned `O array está vazio.`.
- Fixed compiler errors `CS0029` and `CS0165` through small changes and recompilation.
- Observed `IndexOutOfRangeException` when accessing `nums[0]` in an empty array, and distinguished that runtime error from compiler diagnostics.
- Discussed O(1) index access, O(n) traversal, and O(1) auxiliary space for a fixed set of local variables.
- Installed .NET 11 and C# Dev Kit; VS Code debugger stopped at a breakpoint and exposed local values (`i = 0`, `max = 14`).

### Difficulties observed
- Inconsistent syntax recall (`=` vs `==`, array indexing, block delimiters, statement terminators, and variable initialization).
- Initial incorrect predictions of `for` iterations; improved after tracing the actual condition and index changes.
- Needed explanation to distinguish time complexity from auxiliary space complexity, then explained the constant-space accumulator correctly.
- VS Code debugging controls (F10 / Step Over, F5 / Continue) did not advance after the breakpoint. A window reload and attempted controls did not resolve it. No confirmed root cause.

### Next session
- Isolate debugger behavior using a normal `net11.0` console project (`DebugPractice`) rather than a single-file C# app.
- Trace `i`, `max`, branch decisions, and control flow using breakpoints once the debugger advances.
- Continue fundamentals only after the debugging workflow is usable.

### Scope note
The source code exercises were completed by the student locally. This log records the observed terminal outputs and discussion; the repository exercise files were not modified by this documentation update.

## 2026-11-20 — Debugging practice and C# fundamentals checkpoint

### Activities and evidence
- Created/used a conventional `DebugPractice` Console project after file-based debugging controls failed to advance.
- Inspected `i`, `max` and `nums` in Locals; stepped through a `for` and observed a comparison branch, increment and the loop condition.
- Learned to distinguish F5 (start/continue), F10 (step over) and F11 (step into) in a paused debugger.
- Discussed deliberate breakpoint placement based on a hypothesis, tracing ERP API values and interpreting an external API's percentage contract.
- In `DiscountDebug`, reproduced an invalid discount of 400 for 20% of 200, then changed the percentage conversion and confirmed `discount = 40` with the debugger.
- In the multi-order example, identified the condition for discount rates >= 50 and used F5 to reach the fourth order, F11 to enter `CalculateFinalPrice`, and step-through to observe the correctly calculated discount being overwritten.
- Student considered the final debugging challenge complete; the full post-fix output for all four orders was not shown.

### Observed progress and remaining gaps
- More independent tracing and hypothesis verification; understood why the location of the breakpoint matters.
- Further work needed on the call stack, debugging more complex flows and regression tests.
- The session should now move forward rather than assigning another introductory debugging exercise.

### Next session
Start `while`, then `break` and `continue`, one short implementation exercise at a time.

## 2026-11-20 — Exercise 06: `while` countdown (session close)

### Implemented by the student
- Created `countdown.cs` under `exercises/while/` locally.
- Initialized `countdown = 10`; used `while (countdown != 0)`, printed the value, and decremented with `countdown--`.
- After the loop, printed `Decolando!`. The terminal output confirmed 10 down to 1 followed by `Decolando!`.

### Evidence and follow-up
- The loop terminates for the tested positive initial value. Syntax and control flow were validated by execution.
- The condition `!= 0` merits a later edge-case review for negative initial values; `> 0` expresses the intended positive-countdown rule more directly.
- No additional exercise was assigned for this session, as requested.

### Next session
Practice `break` and `continue`, then progressively expand control-flow exercises. Keep debugging as a transversal skill.

## 2026-11-26 to 2026-11-30 — Exercises 07–15, methods and first objects

### Evidence of practice
- **07:** `while`, `if`, `break` — stock reserve at 3 units; code reviewed and saved via GitHub, without confirmed execution.
- **08:** `for`, `continue`, parity filter — needed hints for traditional `for`, `Length`, index versus value, and boundary comparison. Reviewed and saved; no confirmed execution.
- **09:** array sales report — independently wrote correct `for` initialization, boundary operator and increment; fixed `Length`, indexed access and display numbering. Reviewed and saved.
- **10:** `ShowSystemStatus()`, `static void` — executed successfully in `MethodsPractice`.
- **11:** `ShowProduct(string, int)` — arguments and parameters correct; needed reminder to include `static void` in the signature. Reviewed and saved.
- **12:** `CalculateTotal(decimal, int)` — implemented and executed, returning 102; corrected output concatenation. Reviewed and saved.
- **13:** `HasEnoughStock(int, int)` — executed with True/False outputs, simplified unnecessary ternary into direct boolean return.
- **14:** field `static int stock`, local `quantity`, `RemoveStock(int)` — compiled and ran with stock 7. Explained why two calls reduce 10 to 4.
- **15:** object creation and encapsulation — `Product` has private instance field `stock` and public methods `ChangeStock(int)` and `ShowStock(string)`. Independently extended the exercise to three products, and verified outputs: flip-flops 10→5; pants 10→30; underwear 10→1. Pushed source in commit `7c9f074` at `Encapsulation/Encapsulation/Program.cs`.

### Observed difficulties and teaching adjustments
- Confusion with `for` syntax, index boundaries, local access modifiers, and method signatures; recovered through small corrections and actual runs.
- The mentor initially asked about modifying different objects without providing an operation to change state; the student correctly objected. The exercise was extended to include a public state-changing method before reasoning about object independence.
- Keep statements about implementation evidence distinct from confirmed execution; use code observed in the repository when reviewing a push.
- The student develops and commits source locally when on PC; the assistant may edit documentation, but should create source files only when studying via phone or on explicit request.

### Next practice
A small runnable experiment comparing two objects created with separate `new` calls versus two references to the same object, followed by an introduction to `static` versus instance fields. Not yet completed.
