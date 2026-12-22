namespace CredentialCleaner.Analyzers.Tests;

public sealed class CodeRuleTests
{
    private const string LiteralRule = "CC0001";
    private const string MethodLengthRule = "CC0002";
    private const string TypeLengthRule = "CC0003";
    private const string SuppressionRule = "CC0004";

    private const char LineFeed = '\n';

    private static readonly string FiveLineMethod = string.Join(
        LineFeed,
        "class C",
        "{",
        "    [System.Obsolete]",
        "    void M()",
        "    {",
        "        M();",
        "        M();",
        "    }",
        "}");

    private static readonly LineLimits Generous = new(100, 100);
    private static readonly LineLimits ExactFit = new(5, 9);
    private static readonly LineLimits MethodTooShort = new(4, 9);
    private static readonly LineLimits TypeTooShort = new(5, 8);

    [Theory]
    [InlineData("class C { int M() { return 0; } }")]
    [InlineData("class C { int M() => 1; }")]
    [InlineData("class C { int P => 1; }")]
    [InlineData("class C { int P { get { return 1; } } }")]
    [InlineData("class C { string M() => \"\"; }")]
    [InlineData("class C { char M() => 'a'; }")]
    [InlineData("class C { string M(int a) => $\"Wert {a}\"; }")]
    [InlineData("class C { string M(int a) => $\"{a:N}\"; }")]
    [InlineData("class C { bool M(int a) => a is 0; }")]
    [InlineData("class C { void M() { const int a = 1; } }")]
    [InlineData("class C { System.Func<int> f = () => 1; }")]
    [InlineData("class B { protected B(int a) { } } class C : B { C() : base(1) { } }")]
    [InlineData("class B(int a) { int P => a; } class C() : B(1);")]
    public async Task Literal_in_method_is_reported(string source) =>
        Assert.Equal([LiteralRule], await AnalyzerRunner.FindViolationsAsync(source, Generous));

    [Theory]
    [InlineData("class C { const int A = 1; }")]
    [InlineData("class C { static readonly string A = \"a\"; }")]
    [InlineData("class C { public int A { get; init; } = 12; }")]
    [InlineData("class C { [System.Obsolete(\"a\")] void M() { } }")]
    [InlineData("class C { object M() => null; bool N() { return true; } bool O() => false; }")]
    [InlineData("class C { string M() => nameof(C); }")]
    [InlineData("class C { string M(int a, int b) => $\"{a}{b}\"; }")]
    [InlineData("enum E { A = 1 }")]
    public async Task Value_outside_of_methods_and_keywords_are_allowed(string source) =>
        Assert.Empty(await AnalyzerRunner.FindViolationsAsync(source, Generous));

    [Fact]
    public async Task Code_at_the_line_limit_is_allowed() =>
        Assert.Empty(await AnalyzerRunner.FindViolationsAsync(FiveLineMethod, ExactFit));

    [Fact]
    public async Task Method_over_the_line_limit_is_reported() =>
        Assert.Equal([MethodLengthRule], await AnalyzerRunner.FindViolationsAsync(FiveLineMethod, MethodTooShort));

    [Fact]
    public async Task Type_over_the_line_limit_is_reported() =>
        Assert.Equal([TypeLengthRule], await AnalyzerRunner.FindViolationsAsync(FiveLineMethod, TypeTooShort));

    [Theory]
    [InlineData("#pragma warning disable CS0168\nclass C;")]
    [InlineData("[System.Diagnostics.CodeAnalysis.SuppressMessage(\"a\", \"b\")] class C;")]
    [InlineData("#pragma warning disable CC0004\nclass C;")]
    public async Task Suppression_is_reported(string source) =>
        Assert.Equal([SuppressionRule], await AnalyzerRunner.FindViolationsAsync(source, Generous));
}
