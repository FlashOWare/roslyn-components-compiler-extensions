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
	internal const string Roslyn = nameof(Roslyn);
}
