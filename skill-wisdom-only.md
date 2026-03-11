# Nullable Reference Migration — Practical Wisdom

Hard-won guidance for NRT migration that goes beyond the standard documentation. These are patterns learned from real-world migrations of large codebases.

## Cardinal Rules

🛑 **Zero runtime behavior changes.** NRT migration is strictly a metadata and annotation exercise. The generated IL must not change. The only acceptable changes are `?`, `!`, nullable attributes, and `#nullable` directives. Do not add null checks, do not add `?.`, do not remove existing `ArgumentNullException` guards. If you find a bug, add a `// TODO` comment — don't fix it in the annotation commit.

❌ **Do not sprinkle `!` to silence warnings.** Each `!` is a claim that the value is never null. If that claim is wrong, you've hidden a `NullReferenceException`.

❌ **Never use `return null!`.** If a method returns null, the return type must be `T?`. Writing `return null!` lies to every caller. Same applies to `default!` and any cast hiding null behind a non-nullable signature.

❌ **Do not use `?.` as a quick fix.** Replacing `obj.Method()` with `obj?.Method()` silently changes runtime behavior — the call is skipped instead of throwing.

## Decision Flowchart (for each warning)

1. **Is null a valid value here by design?**
   - Yes → add `?` to the declaration
   - No → go to step 2
2. **Can you prove the value is never null at this point?**
   - Yes, via a code path the compiler can't see → add `!` with a comment explaining why
   - No → the type should be nullable (go back to step 1)

## Anti-Patterns and Better Alternatives

**Anti-pattern: `field!` at every use site.**
If a field is always set after construction (by a framework, `Init()` method, or builder), use `= null!` on the field declaration instead. A field accessed 50 times should have one `= null!`, not fifty `field!`. Pair with `[MemberNotNull(nameof(field))]` on the initializing method.

**Anti-pattern: `!` at every call site of an internal method.**
If you're adding `!` everywhere a method is called, consider making that method's parameter nullable instead.

**Anti-pattern: Repeating `!` after guarded branches.**
Use `Debug.Assert(x != null)` to inform the compiler about invariants — it eliminates subsequent `!` operators in that scope. Use `[MemberNotNull]` or `[NotNullWhen]` on helper methods to give the compiler real flow information instead of `!` at every call site.

**Anti-pattern: Warnings driving annotations.**
Decide intended nullability first based on design, then annotate. Adding `?` everywhere to make warnings disappear forces callers into unnecessary null checks. Adding `!` everywhere hides bugs.

## Patterns That Eliminate `!` Spray

- `[MemberNotNull(nameof(field))]` on a method that initializes a field → eliminates `field!` at all call sites after that method
- `[NotNullWhen(true)]` on a bool-returning method → eliminates `param!` in the true-branch at all call sites
- `Debug.Assert(x != null)` → compiler treats `x` as non-null in subsequent code
- Making a constructor parameter nullable when null is genuinely passed → eliminates `null!` at construction sites

## Commit Strategy

Commit at each logical boundary:
1. After enabling `<Nullable>enable</Nullable>`
2. After fixing dereference warnings
3. After annotating declarations
4. After applying nullable attributes
5. After cleanup — add `<WarningsAsErrors>nullable</WarningsAsErrors>` to prevent regressions
