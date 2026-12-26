using System.Reflection;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;

using static Microsoft.CodeAnalysis.Testing.DiagnosticResult;

namespace FlashOWare.Analyzers.CSharp.Roslyn.Tests.Testing;

/// <summary>
/// A <see langword="base"/> <see langword="class"/> for <b>MSTest</b> <see cref="TestClassAttribute"/>, testing implementations of <see cref="DiagnosticAnalyzer"/>.
/// </summary>
/// <typeparam name="TDiagnosticAnalyzer">The implementation of <see cref="DiagnosticAnalyzer"/> under test.</typeparam>
public abstract class CSharpDiagnosticAnalyzerFixture<TDiagnosticAnalyzer>
	where TDiagnosticAnalyzer : DiagnosticAnalyzer, new()
{
	protected CSharpDiagnosticAnalyzerFixture()
	{
		TestContext = null!;
	}

	protected CSharpDiagnosticAnalyzerFixture(TestContext context)
	{
		TestContext = context;
	}

	public TestContext TestContext { get; set; }

	protected virtual CSharpDiagnosticAnalyzerTest<TDiagnosticAnalyzer> CreateTest()
	{
		return new CSharpDiagnosticAnalyzerTest<TDiagnosticAnalyzer>()
		{
			CompilerDiagnostics = CompilerDiagnostics.Warnings,
			DisabledDiagnostics =
			{
				"CS1591", // warning CS1591: Missing XML comment for publicly visible type or member 'Type_or_Member'
			},
		};
	}

	protected static DiagnosticResult CreateError(string identifier)
	{
		return CompilerError(identifier);
	}

	protected static DiagnosticResult CreateWarning(string identifier)
	{
		return CompilerWarning(identifier);
	}

	protected static DiagnosticResult CreateDiagnostic(string id, DiagnosticSeverity severity, string message, int markupKey)
	{
		return CSharpAnalyzerVerifier<TDiagnosticAnalyzer, DefaultVerifier>.Diagnostic(id)
			.WithSeverity(severity)
			.WithMessage(message)
			.WithLocation(markupKey);
	}

	[TestMethod]
	public void VerifyType()
	{
		Type type = typeof(TDiagnosticAnalyzer);
		var attribute = type.GetCustomAttribute<DiagnosticAnalyzerAttribute>();

		Assert.IsNotNull(attribute, $"But '{nameof(DiagnosticAnalyzerAttribute)}' not found.");
		Assert.AreSequenceEqual([LanguageNames.CSharp], attribute.Languages, $"Expected language '{LanguageNames.CSharp}' to be supported.");
	}
}
