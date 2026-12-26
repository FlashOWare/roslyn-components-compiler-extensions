using Microsoft.CodeAnalysis.Diagnostics;

namespace FlashOWare.Analyzers.CSharp.Roslyn;

/// <summary>
/// A <see cref="DiagnosticAnalyzer"/> that reports a <see cref="Diagnostic"/> for <b>intercepted</b> <see cref="SyntaxKind.InvocationExpression"/> of <see cref="SymbolKind.Method"/>.
/// </summary>
/// <remarks>
/// <b>Interceptors</b> is a <see cref="LanguageNames.CSharp"/>-Compiler-only feature that removed its preview status with <i>.NET SDK 9.0.200</i> and <i>Roslyn 4.13</i>.
/// </remarks>
/// <seealso href="https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-version-history#interceptors">Features of C# language version 12.0</seealso>
/// <seealso href="https://github.com/dotnet/csharplang/issues/7009">Interceptors feature proposal</seealso>
/// <seealso href="https://github.com/dotnet/roslyn/blob/main/docs/features/interceptors.md">Interceptors feature specification</seealso>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InterceptorMethodDiagnosticAnalyzer : DiagnosticAnalyzer
{
	private static readonly DiagnosticDescriptor s_rule = new(
		DiagnosticIds.Analyzers.FLASHOWARE0001,
		"Intercepted method invocation",
		"Invoked method '{0}' is intercepted by method '{1}'",
		Categories.Roslyn,
		DiagnosticSeverity.Info,
		true,
		"An interceptor is a method that substitutes a call to an interceptable method with a call to itself at compile time, typically created via a source generator.",
		"https://github.com/FlashOWare/roslyn-components-compiler-extensions-documentation/blob/main/FlashOWare.Analyzers/Analyzers/Roslyn/FLASHOWARE0001.md",
		Array.Empty<string>()
	);

	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(s_rule);

	public override void Initialize(AnalysisContext context)
	{
		context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
		context.EnableConcurrentExecution();

		context.RegisterSyntaxNodeAction(OnSyntaxNode, ImmutableArray.Create(SyntaxKind.InvocationExpression));
	}

	private static void OnSyntaxNode(SyntaxNodeAnalysisContext context)
	{
		var node = (InvocationExpressionSyntax)context.Node;

		IMethodSymbol? interceptor = context.SemanticModel.GetInterceptorMethod(node, context.CancellationToken);

		if (interceptor is null)
		{
			return;
		}

		SymbolInfo info = context.SemanticModel.GetSymbolInfo(node, context.CancellationToken);

		if (info.Symbol is not IMethodSymbol interceptable)
		{
			return;
		}

		if (interceptable.GetConstructedReducedFrom() is { } reducedFrom)
		{
			interceptable = reducedFrom;
		}

		Location location = node.Expression.GetLocation();
		string interceptableMethod = interceptable.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
		string interceptorMethod = interceptor.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);

		var diagnostic = Diagnostic.Create(s_rule, location, [interceptableMethod, interceptorMethod]);
		context.ReportDiagnostic(diagnostic);
	}
}
