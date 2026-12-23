using Microsoft.CodeAnalysis.Diagnostics;

namespace FlashOWare.Analyzers.CSharp.Roslyn.Common;

/// <summary>
/// Categories for <see cref="DiagnosticAnalyzer"/>.
/// </summary>
/// <remarks>
/// Should be a legal <b>C#</b> <see cref="SyntaxKind.IdentifierName"/> that is <i>case-insensitive</i>.
/// </remarks>
internal static class Categories
{
	/// <summary>
	/// A <see cref="Diagnostic"/> in the <see cref="Roslyn"/>-<see cref="Diagnostic.Category"/> is an <see cref="DiagnosticSeverity.Info"/>-Rule suggesting that the compiler applies a feature impacting the semantics of the syntax.
	/// </summary>
	internal const string Roslyn = nameof(Roslyn);
}
